using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace VerwaltungKST1127.Produktionsauswertung
{
    public static class ProductionCockpitDataService
    {
        // =====================================================
        // 01 - EINSTELLUNGEN
        // =====================================================

        private const string ProductionConnectionString =
            @"Data Source=sqlvgt.swarovskioptik.at;Initial Catalog=SOA127_Chargenprotokoll;Integrated Security=True;Encrypt=False";

        private const string RfidConnectionString =
            @"Data Source=sqlvgt.swarovskioptik.at;Initial Catalog=SOA127_Waschtragerl;Integrated Security=True;Encrypt=False";

        private const string LogBasePath = @"P:\TEDuTOZ\MDE";

        private const double SollStunden = 16.0;

        private static readonly Dictionary<string, string>
            AnlageTabellen = new Dictionary<string, string>
        {
            { "A20", "Chargenprotokoll20" },
            { "A25", "Chargenprotokoll25" },
            { "A30", "Chargenprotokoll30" },
            { "A35", "Chargenprotokoll35" },
            { "A40", "Chargenprotokoll40" },
            { "A45", "Chargenprotokoll45" },
            { "A50", "Chargenprotokoll50" },
            { "A60", "Chargenprotokoll60" },
            { "A65", "Chargenprotokoll65" }
        };

        // Moegliche SQL-Spalten fuer den Chargenbeginn.
        // Es werden nur tatsaechlich vorhandene Spalten benutzt.

        private static readonly string[] Zeitspalten =
        {
            "Start",
            "Startzeit",
            "StartUhrzeit",
            "Startzeitpunkt",
            "Erfassungszeit",
            "ErfasstAm",
            "ErstelltAm",
            "Erstellungszeit",
            "Uhrzeit",
            "DatumZeit",
            "Zeitstempel",
            "CreatedAt",
            "CreationDate"
        };


        // =====================================================
        // 02 - HAUPTMETHODE
        // =====================================================

        public static async Task<object> LoadAsync()
        {
            DateTime heute = DateTime.Today;

            var productionTask =
                UebersichtGesternDataService.LoadAsync(heute);

            var rfidTask = LoadRfidAsync(heute);

            var machineTask = Task.Run(() =>
                UebersichtGesternDataService.AnlagenNamen
                    .ToDictionary(
                        name => name,
                        name => LoadMachineState(name, heute)));

            // Vollstaendige Chargeninformationen aller Anlagen.
            var artikelTask = LoadLastArticlesAsync(heute);

            await Task.WhenAll(
                productionTask,
                rfidTask,
                machineTask,
                artikelTask);

            var production = await productionTask;
            var rfid = await rfidTask;
            var machines = await machineTask;
            var artikelDaten = await artikelTask;

            DateTime now = DateTime.Now;


            // =================================================
            // ANLAGENDATEN ZUSAMMENFUEHREN
            // =================================================

            var anlagen = production.Anlagen.Select(a =>
            {
                var state = machines[a.Name];

                // Rezeptinformationen aus Timeline ergaenzen.

                if (string.IsNullOrWhiteSpace(state.Rezept))
                {
                    var letzterBlock = production.Timeline
                        .Where(b =>
                            b.Anlage == a.Name &&
                            b.Typ == "produktiv")
                        .OrderByDescending(b => b.EndeMs)
                        .FirstOrDefault();

                    if (letzterBlock != null &&
                        !string.IsNullOrWhiteSpace(letzterBlock.Info))
                    {
                        string rezept = letzterBlock.Info;

                        int index = rezept.LastIndexOf(" (");

                        if (index >= 0)
                            rezept = rezept.Substring(0, index);

                        state.Rezept = rezept.Trim();
                    }
                }


                // ---------------------------------------------
                // ALLE ARTIKEL DES HEUTIGEN TAGES
                // ---------------------------------------------
                //
                // Keine Begrenzung auf Top 3 mehr.
                // Alle Artikel und zugehoerigen Stueckzahlen
                // werden aus dem bestehenden Datenservice
                // uebernommen.
                // ---------------------------------------------

                var artikelBaum = production.ArtikelBaum
                    .FirstOrDefault(x => x.Name == a.Name);

                var artikelHeuteDetails =
                    artikelBaum != null &&
                    artikelBaum.Children != null

                    ? artikelBaum.Children
                        .OrderByDescending(x => x.Value)
                        .ThenBy(x => x.Name)
                        .Select(x => new ArtikelPosition
                        {
                            Artikel = x.Name,
                            Stk = x.Value
                        })
                        .ToArray()

                    : new ArtikelPosition[0];

                string artikelHeute = string.Join(
                    ", ",
                    artikelHeuteDetails.Select(x => x.Artikel));


                // ---------------------------------------------
                // LETZTE CHARGE UND CHARGENHISTORIE
                // ---------------------------------------------

                LastArticleResult letzterArtikel;

                artikelDaten.TryGetValue(
                    a.Name,
                    out letzterArtikel);

                double auslastung = Math.Round(
                    a.ProduktivStunden / SollStunden * 100.0,
                    1);

                bool zeitabweichung =
                    state.StatusDatum.HasValue &&
                    state.StatusDatum.Value > now.AddMinutes(2);

                return new
                {
                    a.Name,
                    a.Stk,
                    a.Chargen,
                    a.ProduktivStunden,
                    a.FehlerStunden,

                    Auslastung = auslastung,

                    LetzterArtikel = letzterArtikel?.Artikel,

                    LetzterArtikelInfo = letzterArtikel?.Info,

                    // Kompatibilitaet zu aelteren HTML-Versionen.
                    AktuellerArtikel = letzterArtikel?.Artikel,

                    // Alle unterschiedlichen Artikel heute.
                    ArtikelHeute = artikelHeute,

                    ArtikelHeuteDetails = artikelHeuteDetails,

                    ArtikelAnzahlHeute =
                        artikelHeuteDetails.Length,

                    // Vollstaendige Chargenliste.
                    ChargenHeute =
                        letzterArtikel?.Chargen
                        ?? new List<ChargenEintrag>(),

                    StatusCode = state.Code,

                    StatusZeit = state.StatusZeit,

                    LetztesRezept = state.Rezept,

                    LogFehler = state.Fehler,

                    Zeitabweichung = zeitabweichung
                };

            }).ToArray();


            // =================================================
            // RFID-DATEN AUFTEILEN
            // =================================================

            var ucm = rfid
                .Where(x => x.Anlage == "UCM497")
                .ToArray();

            var aceton = rfid
                .Where(x => x.Anlage == "Aceton")
                .ToArray();

            double gesamtAuslastung = anlagen.Length > 0
                ? Math.Round(
                    production.ProduktivStunden /
                    (anlagen.Length * SollStunden) * 100.0,
                    1)
                : 0;


            // =================================================
            // FERTIGES DASHBOARD-DATENMODELL
            // =================================================

            return new
            {
                Datum = now.ToString(
                    "dddd, dd.MM.yyyy",
                    CultureInfo.GetCultureInfo("de-AT")),

                Stand = now.ToString("HH:mm:ss"),

                JetztMs = now.TimeOfDay.TotalMilliseconds,

                GesamtStk = production.GesamtStk,

                Chargen = production.AnzahlChargen,

                ProduktivStunden = production.ProduktivStunden,

                FehlerStunden = production.FehlerStunden,

                SollStunden = SollStunden,

                Auslastung = gesamtAuslastung,

                AnlagenMitProduktionHeute =
                    anlagen.Count(x => x.Stk > 0),

                AnlagenAktuellProduktion =
                    anlagen.Count(x => x.StatusCode == 1),

                StoerungZuletztGemeldet =
                    anlagen.Count(x => x.StatusCode == 8),

                FehlerBestaetigt =
                    anlagen.Count(x => x.StatusCode == 7),

                RfidAnzahl = rfid.Count,

                RfidStk = rfid.Sum(x => x.Stk),

                UcmAnzahl = ucm.Length,

                AcetonAnzahl = aceton.Length,

                LetzterUcm = ucm.FirstOrDefault(),

                LetzterAceton = aceton.FirstOrDefault(),

                LetzteAusfahrten = rfid.Take(30).ToArray(),

                Anlagen = anlagen,

                Timeline = production.Timeline
            };
        }


        // =====================================================
        // 03 - DATENMODELLE
        // =====================================================

        private class MachineState
        {
            public int? Code { get; set; }
            public string StatusZeit { get; set; }
            public DateTime? StatusDatum { get; set; }
            public string Rezept { get; set; }
            public bool Fehler { get; set; }
        }

        private class RfidAusfahrt
        {
            public string Artikel { get; set; }
            public string Auftrag { get; set; }
            public string Anlage { get; set; }
            public string Programm { get; set; }
            public string Ausfahrt { get; set; }
            public string KST { get; set; }
            public int Stk { get; set; }
            public int Sortierzeit { get; set; }
        }

        private class SqlColumnInfo
        {
            public string Name { get; set; }
            public bool IsIdentity { get; set; }
        }

        // Jede Artikelposition wird einzeln gespeichert.
        // Gleiche Artikelnummern in zwei Positionen bleiben
        // in der Chargenhistorie bewusst erhalten.

        private class ArtikelPosition
        {
            public int Position { get; set; }
            public string Artikel { get; set; }
            public string Auftrag { get; set; }
            public int? Stk { get; set; }
        }

        private class ChargenEintrag
        {
            public string Charge { get; set; }

            public DateTime? Erfassungszeit { get; set; }

            public string Start
            {
                get
                {
                    return Erfassungszeit.HasValue
                        ? Erfassungszeit.Value.ToString("HH:mm")
                        : null;
                }
            }

            public List<ArtikelPosition> Positionen { get; set; }
                = new List<ArtikelPosition>();

            // Unterschiedliche Artikel der einzelnen Charge.

            public string Artikel
            {
                get
                {
                    return string.Join(", ",
                        Positionen
                            .Select(x => x.Artikel)
                            .Distinct(
                                StringComparer.OrdinalIgnoreCase));
                }
            }
        }

        private class LastArticleResult
        {
            public string Artikel { get; set; }

            public string Info { get; set; }

            public List<ChargenEintrag> Chargen { get; set; }
                = new List<ChargenEintrag>();
        }


        // =====================================================
        // 04 - MASCHINENSTATUS LESEN
        // =====================================================

        private static MachineState LoadMachineState(
            string anlage,
            DateTime heute)
        {
            var result = new MachineState();

            string path = Path.Combine(
                LogBasePath,
                "Anl_" + anlage.Substring(1),
                "machine_state_ge.txt");

            string dateString = heute.ToString(
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture);

            DateTime letzterStatus = DateTime.MinValue;
            DateTime letztesRezept = DateTime.MinValue;

            try
            {
                if (!File.Exists(path))
                {
                    result.Fehler = true;
                    return result;
                }

                // Ausschliesslich lesender Zugriff.

                using (var fs = new FileStream(
                    path,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite,
                    bufferSize: 1 << 20))

                using (var reader = new StreamReader(
                    fs,
                    Encoding.GetEncoding("windows-1252"),
                    true,
                    bufferSize: 1 << 20))
                {
                    string line;

                    while ((line = reader.ReadLine()) != null)
                    {
                        line = new string(
                            line.Where(c =>
                                !char.IsControl(c) ||
                                c == '\t')
                            .ToArray()).Trim();

                        if (line.Length < 19)
                            continue;

                        if (!string.Equals(
                            line.Substring(0, 10),
                            dateString,
                            StringComparison.Ordinal))
                        {
                            continue;
                        }

                        DateTime zeit;

                        if (!DateTime.TryParseExact(
                            line.Substring(0, 10) + " " +
                            line.Substring(11, 8),
                            "dd.MM.yyyy HH:mm:ss",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out zeit))
                        {
                            continue;
                        }

                        var statusMatch = Regex.Match(
                            line,
                            @"Maschinenstatus\s*=\s*(\d+)",
                            RegexOptions.IgnoreCase);

                        int statusCode;

                        if (statusMatch.Success &&
                            int.TryParse(
                                statusMatch.Groups[1].Value,
                                out statusCode) &&
                            zeit >= letzterStatus)
                        {
                            result.Code = statusCode;

                            result.StatusZeit =
                                zeit.ToString("HH:mm:ss");

                            result.StatusDatum = zeit;

                            letzterStatus = zeit;
                        }

                        var rezeptMatch = Regex.Match(
                            line,
                            @"Rezept\s*=\s*(.+)",
                            RegexOptions.IgnoreCase);

                        if (rezeptMatch.Success &&
                            zeit >= letztesRezept)
                        {
                            string rezept = Regex.Replace(
                                rezeptMatch.Groups[1].Value.Trim(),
                                @"\s*/?\s*Zeitdauer\s*=.*$",
                                "",
                                RegexOptions.IgnoreCase).Trim();

                            if (!string.IsNullOrWhiteSpace(rezept))
                            {
                                result.Rezept = rezept;
                                letztesRezept = zeit;
                            }
                        }
                    }
                }
            }
            catch
            {
                result.Fehler = true;
                result.Code = null;
                result.StatusZeit = null;
                result.StatusDatum = null;
                result.Rezept = null;
            }

            return result;
        }


        // =====================================================
        // 05 - CHARGEN ALLER ANLAGEN LADEN
        // =====================================================

        private static async Task<
            Dictionary<string, LastArticleResult>>
            LoadLastArticlesAsync(DateTime heute)
        {
            var result =
                new Dictionary<string, LastArticleResult>(
                    StringComparer.OrdinalIgnoreCase);

            try
            {
                using (var connection = new SqlConnection(
                    ProductionConnectionString))
                {
                    await connection.OpenAsync();

                    foreach (var anlage in AnlageTabellen)
                    {
                        try
                        {
                            result[anlage.Key] =
                                await LoadLastArticleAsync(
                                    connection,
                                    anlage.Value,
                                    heute);
                        }
                        catch
                        {
                            result[anlage.Key] =
                                new LastArticleResult
                                {
                                    Info = "SQL-Abfrage fehlgeschlagen"
                                };
                        }
                    }
                }
            }
            catch
            {
                foreach (var anlage in AnlageTabellen)
                {
                    if (!result.ContainsKey(anlage.Key))
                    {
                        result[anlage.Key] =
                            new LastArticleResult
                            {
                                Info = "SQL-Verbindung nicht verfuegbar"
                            };
                    }
                }
            }

            return result;
        }


        // =====================================================
        // 06 - VOLLSTAENDIGE CHARGEN EINER ANLAGE LESEN
        // =====================================================

        private static async Task<LastArticleResult>
            LoadLastArticleAsync(
                SqlConnection connection,
                string tabelle,
                DateTime heute)
        {
            var columns = await LoadTableColumnsAsync(
                connection,
                tabelle);

            var result = new LastArticleResult();

            if (columns.Count == 0)
            {
                result.Info = "Tabelle nicht verfuegbar";
                return result;
            }

            var datumColumn = FindColumn(columns, "Datum");

            if (datumColumn == null)
            {
                result.Info = "Datumsspalte fehlt";
                return result;
            }

            // Optionale Chargennummer anhand der vorhandenen
            // SQL-Spalten ermitteln.

            var chargeColumn = FindColumn(
                columns,
                "Charge",
                "Chargennummer",
                "ChargenNr",
                "Chargen-Nr",
                "Chargen-Nr.");

            var identityColumn = columns.FirstOrDefault(
                c => c.IsIdentity);

            var zeitColumns = new List<string>();

            foreach (string kandidat in Zeitspalten)
            {
                var column = FindColumn(columns, kandidat);

                if (column != null)
                    zeitColumns.Add(column.Name);
            }


            // ---------------------------------------------
            // ALLE ARTIKELPOSITIONEN ERMITTELN
            // ---------------------------------------------

            var artikelColumns = new Dictionary<int, string>();
            var stkColumns = new Dictionary<int, string>();
            var auftragColumns = new Dictionary<int, string>();

            for (int i = 1; i <= 3; i++)
            {
                var artikelColumn = FindColumn(
                    columns,
                    "Artikelnummer" + i);

                var stkColumn = FindColumn(
                    columns,
                    "Stk" + i);

                var auftragColumn = FindColumn(
                    columns,
                    "Auftragsnummer" + i,
                    "Auftragnummer" + i,
                    "Auftrag" + i,
                    "AuftragsNr" + i,
                    "AuftragNr" + i);

                if (artikelColumn != null)
                    artikelColumns[i] = artikelColumn.Name;

                if (stkColumn != null)
                    stkColumns[i] = stkColumn.Name;

                if (auftragColumn != null)
                    auftragColumns[i] = auftragColumn.Name;
            }

            if (artikelColumns.Count == 0)
            {
                result.Info = "Artikelspalten fehlen";
                return result;
            }


            // ---------------------------------------------
            // SQL-SPALTEN ZUSAMMENSTELLEN
            // ---------------------------------------------

            var selectColumns = new List<string>
            {
                datumColumn.Name
            };

            selectColumns.AddRange(artikelColumns.Values);
            selectColumns.AddRange(stkColumns.Values);
            selectColumns.AddRange(auftragColumns.Values);
            selectColumns.AddRange(zeitColumns);

            if (identityColumn != null)
                selectColumns.Add(identityColumn.Name);

            if (chargeColumn != null)
                selectColumns.Add(chargeColumn.Name);

            string select = string.Join(", ",
                selectColumns
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Select(QuoteSqlIdentifier));

            string sql =
                "SELECT " + select +
                " FROM " + QuoteSqlIdentifier(tabelle) +
                " WHERE CAST(" +
                QuoteSqlIdentifier(datumColumn.Name) +
                " AS date) = @Tag";

            // Identity dient als Rueckfallebene,
            // falls keine Startzeit vorhanden ist.

            if (identityColumn != null)
            {
                sql += " ORDER BY " +
                    QuoteSqlIdentifier(identityColumn.Name) +
                    " DESC";
            }

            var eintraege = new List<ChargenEintrag>();

            using (var command = new SqlCommand(sql, connection))
            {
                command.CommandTimeout = 30;

                command.Parameters.Add(
                    "@Tag",
                    SqlDbType.Date).Value = heute.Date;

                using (var reader =
                    await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var charge = new ChargenEintrag
                        {
                            Charge = chargeColumn != null
                                ? ReadString(
                                    reader,
                                    chargeColumn.Name)
                                : null,

                            Erfassungszeit = ReadChargeTimestamp(
                                reader,
                                datumColumn.Name,
                                zeitColumns,
                                heute)
                        };


                        // =====================================
                        // WICHTIG:
                        // Jede Position einzeln uebernehmen.
                        // =====================================

                        for (int i = 1; i <= 3; i++)
                        {
                            string artikelColumn;

                            if (!artikelColumns.TryGetValue(
                                i,
                                out artikelColumn))
                            {
                                continue;
                            }

                            string artikel = ReadString(
                                reader,
                                artikelColumn);

                            if (string.IsNullOrWhiteSpace(artikel))
                                continue;

                            if (artikel.Equals(
                                "Probe",
                                StringComparison.OrdinalIgnoreCase))
                            {
                                continue;
                            }

                            int? stk = null;

                            string stkColumn;

                            if (stkColumns.TryGetValue(
                                i,
                                out stkColumn))
                            {
                                int menge;

                                if (int.TryParse(
                                    ReadString(reader, stkColumn),
                                    out menge))
                                {
                                    stk = menge;
                                }
                            }

                            string auftrag = null;

                            string auftragColumn;

                            if (auftragColumns.TryGetValue(
                                i,
                                out auftragColumn))
                            {
                                auftrag = ReadString(
                                    reader,
                                    auftragColumn);
                            }

                            // Kein Distinct auf Positionsebene!
                            // Auch identische Artikelnummern
                            // werden getrennt gespeichert.

                            charge.Positionen.Add(
                                new ArtikelPosition
                                {
                                    Position = i,
                                    Artikel = artikel,
                                    Stk = stk,
                                    Auftrag = auftrag
                                });
                        }

                        // Reine Probenchargen nicht in der
                        // Artikelhistorie darstellen.

                        if (charge.Positionen.Count > 0)
                            eintraege.Add(charge);
                    }
                }
            }


            // =============================================
            // CHARGEN SORTIEREN
            // =============================================

            if (eintraege.Count == 0)
            {
                result.Info =
                    "Heute noch kein Artikel gebucht";

                return result;
            }

            bool alleMitZeit = eintraege.All(
                x => x.Erfassungszeit.HasValue);

            if (alleMitZeit)
            {
                // LINQ OrderBy ist stabil:
                // Bei gleicher Zeit bleibt eine zuvor
                // vorhandene Identity-Sortierung erhalten.

                eintraege = eintraege
                    .OrderByDescending(
                        x => x.Erfassungszeit.Value)
                    .ToList();
            }

            result.Chargen = eintraege;


            // =============================================
            // LETZTE CHARGE ERMITTELN
            // =============================================

            if (alleMitZeit)
            {
                var letzter = eintraege.First();

                bool mehrdeutig = identityColumn == null &&
                    eintraege
                        .Where(x =>
                            x.Erfassungszeit ==
                            letzter.Erfassungszeit)
                        .Select(x => x.Artikel)
                        .Distinct(
                            StringComparer.OrdinalIgnoreCase)
                        .Count() > 1;

                if (mehrdeutig)
                {
                    result.Info =
                        "Mehrere Chargen mit gleicher Startzeit";

                    return result;
                }

                result.Artikel = letzter.Artikel;

                result.Info =
                    "Letzte Artikelbuchung: " +
                    letzter.Start +
                    " | Abschluss nicht verifiziert";
            }
            else if (identityColumn != null)
            {
                result.Artikel = eintraege.First().Artikel;

                result.Info =
                    "Letzte Artikelbuchung anhand Identity";
            }
            else if (eintraege.Count == 1)
            {
                result.Artikel = eintraege[0].Artikel;

                result.Info = "Einzige Artikelbuchung heute";
            }
            else
            {
                result.Info =
                    "Chargenreihenfolge nicht eindeutig";
            }

            return result;
        }


        // =====================================================
        // 07 - SQL-SPALTEN SUCHEN
        // =====================================================

        private static SqlColumnInfo FindColumn(
            List<SqlColumnInfo> columns,
            params string[] names)
        {
            foreach (string name in names)
            {
                var column = columns.FirstOrDefault(c =>
                    string.Equals(
                        c.Name.Trim(),
                        name,
                        StringComparison.OrdinalIgnoreCase));

                if (column != null)
                    return column;
            }

            return null;
        }


        private static async Task<List<SqlColumnInfo>>
            LoadTableColumnsAsync(
                SqlConnection connection,
                string tabelle)
        {
            var result = new List<SqlColumnInfo>();

            const string query = @"
                SELECT c.name, c.is_identity
                FROM sys.columns AS c
                WHERE c.object_id =
                    OBJECT_ID(@TabellenName, 'U')
                ORDER BY c.column_id";

            using (var command = new SqlCommand(
                query, connection))
            {
                command.CommandTimeout = 30;

                command.Parameters.Add(
                    "@TabellenName",
                    SqlDbType.NVarChar,
                    256).Value = tabelle;

                using (var reader =
                    await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        result.Add(new SqlColumnInfo
                        {
                            Name = reader.GetString(0),
                            IsIdentity = reader.GetBoolean(1)
                        });
                    }
                }
            }

            return result;
        }


        // =====================================================
        // 08 - STARTZEIT EINER CHARGE ERMITTELN
        // =====================================================

        private static DateTime? ReadChargeTimestamp(
            IDataRecord reader,
            string datumColumn,
            List<string> zeitColumns,
            DateTime heute)
        {
            foreach (string column in zeitColumns)
            {
                var timestamp = ParseSqlTimestamp(
                    reader[column],
                    heute,
                    true);

                if (timestamp.HasValue)
                    return timestamp;
            }

            var datumZeit = ParseSqlTimestamp(
                reader[datumColumn],
                heute,
                false);

            if (datumZeit.HasValue &&
                datumZeit.Value.TimeOfDay != TimeSpan.Zero)
            {
                return datumZeit;
            }

            return null;
        }


        private static DateTime? ParseSqlTimestamp(
            object value,
            DateTime heute,
            bool zeitspalte)
        {
            if (value == null || value == DBNull.Value)
                return null;

            if (value is DateTime)
            {
                DateTime dt = (DateTime)value;

                if (dt.Date == heute.Date)
                    return dt;

                if (zeitspalte &&
                    (dt.Year == 1900 || dt.Year == 1))
                {
                    return heute.Date.Add(dt.TimeOfDay);
                }

                return null;
            }

            if (value is DateTimeOffset)
            {
                DateTime dt =
                    ((DateTimeOffset)value).LocalDateTime;

                if (dt.Date == heute.Date)
                    return dt;

                return null;
            }

            if (value is TimeSpan)
            {
                TimeSpan time = (TimeSpan)value;

                if (time >= TimeSpan.Zero &&
                    time < TimeSpan.FromDays(1))
                {
                    return heute.Date.Add(time);
                }

                return null;
            }

            string text = Convert.ToString(
                value,
                CultureInfo.InvariantCulture).Trim();

            if (string.IsNullOrWhiteSpace(text))
                return null;

            // Uhrzeit als HHmm, beispielsweise 0946.

            if (zeitspalte &&
                Regex.IsMatch(text, @"^\d{1,4}$"))
            {
                int raw;

                if (int.TryParse(text, out raw))
                {
                    int hours = raw / 100;
                    int minutes = raw % 100;

                    if (hours < 24 && minutes < 60)
                    {
                        return heute.Date
                            .AddHours(hours)
                            .AddMinutes(minutes);
                    }
                }

                return null;
            }

            string[] timeFormats =
            {
                "H:mm",
                "HH:mm",
                "H:mm:ss",
                "HH:mm:ss"
            };

            DateTime parsed;

            if (zeitspalte &&
                DateTime.TryParseExact(
                    text,
                    timeFormats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out parsed))
            {
                return heute.Date.Add(parsed.TimeOfDay);
            }

            if (DateTime.TryParse(
                text,
                CultureInfo.GetCultureInfo("de-AT"),
                DateTimeStyles.None,
                out parsed))
            {
                if (parsed.Date == heute.Date)
                    return parsed;
            }

            return null;
        }


        private static string QuoteSqlIdentifier(string name)
        {
            return "[" + name.Replace("]", "]]") + "]";
        }


        // =====================================================
        // 09 - RFID-DATEN LADEN
        // =====================================================

        private static async Task<List<RfidAusfahrt>>
            LoadRfidAsync(DateTime heute)
        {
            var result = new List<RfidAusfahrt>();

            const string query = @"
                SELECT

                    ISNULL(CAST(DB4 AS NVARCHAR(50)), '') +
                    ISNULL(CAST(DB5 AS NVARCHAR(50)), '')
                        AS Artikelnummer,

                    ISNULL(CAST(DB28 AS NVARCHAR(50)), '') +
                    ISNULL(CAST(DB29 AS NVARCHAR(50)), '') +
                    ISNULL(CAST(DB30 AS NVARCHAR(50)), '')
                        AS Auftragsnummer,

                    DB11, DB14, DB16, DB17,
                    DB22, DB25, DB27

                FROM RFID_Aufzeichnung

                WHERE Datum >= @Von
                    AND Datum < @Bis
                    AND DB27 IN ('FCD1', 'ACET')";

            using (var connection =
                new SqlConnection(RfidConnectionString))

            using (var command =
                new SqlCommand(query, connection))
            {
                command.CommandTimeout = 30;

                command.Parameters.Add(
                    "@Von",
                    SqlDbType.DateTime).Value = heute.Date;

                command.Parameters.Add(
                    "@Bis",
                    SqlDbType.DateTime).Value =
                    heute.Date.AddDays(1);

                await connection.OpenAsync();

                using (var reader =
                    await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        string code = ReadString(
                            reader,
                            "DB27");

                        bool istUcm = code.Equals(
                            "FCD1",
                            StringComparison.OrdinalIgnoreCase);

                        string rawTime = ReadString(
                            reader,
                            istUcm ? "DB11" : "DB16");

                        int minuten;

                        if (!TryParseWashTime(
                            rawTime,
                            out minuten))
                        {
                            continue;
                        }

                        int stk;

                        int.TryParse(
                            ReadString(reader, "DB25"),
                            out stk);

                        result.Add(new RfidAusfahrt
                        {
                            Artikel = ReadString(
                                reader,
                                "Artikelnummer"),

                            Auftrag = ReadString(
                                reader,
                                "Auftragsnummer"),

                            Anlage = istUcm
                                ? "UCM497"
                                : "Aceton",

                            Programm = ReadString(
                                reader,
                                istUcm ? "DB17" : "DB14"),

                            KST = ReadString(reader, "DB22"),

                            Stk = stk,

                            Ausfahrt = string.Format(
                                "{0:00}:{1:00}",
                                minuten / 60,
                                minuten % 60),

                            Sortierzeit = minuten
                        });
                    }
                }
            }

            return result
                .OrderByDescending(x => x.Sortierzeit)
                .ToList();
        }


        // =====================================================
        // 10 - RFID-UHRZEIT KONVERTIEREN
        // =====================================================

        private static bool TryParseWashTime(
            string raw,
            out int minuten)
        {
            minuten = 0;

            if (string.IsNullOrWhiteSpace(raw))
                return false;

            raw = raw.Trim().Replace(":", "");

            int number;

            if (raw.Length > 4 ||
                !int.TryParse(raw, out number) ||
                number < 0)
            {
                return false;
            }

            int hours = number / 100;
            int minutes = number % 100;

            if (hours > 23 || minutes > 59)
                return false;

            minuten = hours * 60 + minutes;

            return true;
        }


        // =====================================================
        // 11 - SQL-TEXTWERTE LESEN
        // =====================================================

        private static string ReadString(
            IDataRecord reader,
            string column)
        {
            object value = reader[column];

            if (value == null || value == DBNull.Value)
                return string.Empty;

            return Convert.ToString(
                value,
                CultureInfo.InvariantCulture).Trim();
        }
    }
}