
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace VerwaltungKST1127.Personal
{
    /// <summary>
    /// Verwaltung der Mitarbeiter der Kostenstelle 1127.
    ///
    /// Funktionen:
    /// - Mitarbeiter aus einer JSON-Datei laden
    /// - Neue Mitarbeiter hinzufügen
    /// - Vorhandene Mitarbeiter bearbeiten und löschen
    /// - Mitarbeiter nach Team und Position sortieren
    /// - Mitarbeiterdaten und Kennzahlen darstellen
    /// - Eine vollständige Personalliste ausdrucken
    /// - QR-Codes für einzelne Mitarbeiter ausdrucken
    ///
    /// Die QR-Code-Funktion benötigt keine externen Bibliotheken.
    /// </summary>
    public partial class Form_Personalliste : Form
    {
        // ============================================================
        // 1. GLOBALE VARIABLEN UND OBJEKTE
        // ============================================================

        // Enthält sämtliche Mitarbeiterobjekte.
        // Diese Liste bildet die Grundlage der Personalverwaltung.
        private readonly List<Mitarbeiter> _mitarbeiterListe =
            new List<Mitarbeiter>();

        // Service zum Laden und Speichern der Mitarbeiterdaten.
        private readonly MitarbeiterService _mitarbeiterService;

        // Höchste bisher vergebene interne Mitarbeiter-ID.
        private int _currentMitarbeiterId = 0;

        // Variablen für den mehrseitigen Personallisten-Ausdruck.
        private int _druckZeile = 0;
        private int _druckSeite = 0;

        // Kontextmenü für die rechte Maustaste in der Personalliste.
        private ContextMenuStrip _qrKontextMenue;

        // Mitarbeiter, für den ein QR-Code gedruckt werden soll.
        // Wird beim Rechtsklick auf die entsprechende Zeile gesetzt.
        private Mitarbeiter _mitarbeiterFuerQrDruck;


        // ============================================================
        // 2. KONSTRUKTOR UND INITIALISIERUNG
        // ============================================================

        /// <summary>
        /// Erstellt das Formular und initialisiert sämtliche Funktionen.
        /// </summary>
        public Form_Personalliste()
        {
            // Vom Windows-Forms-Designer erzeugte Elemente laden.
            InitializeComponent();

            // Speicherort der Mitarbeiter-JSON-Datei bestimmen.
            string filePath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "mitarbeiter.json");

            // MitarbeiterService initialisieren.
            _mitarbeiterService = new MitarbeiterService(filePath);

            // Bereits gespeicherte Mitarbeiter laden.
            _mitarbeiterListe = _mitarbeiterService.LoadMitarbeiter();

            // Höchste interne ID ermitteln.
            // Neue Mitarbeiter erhalten anschließend eine höhere ID.
            if (_mitarbeiterListe.Any())
            {
                _currentMitarbeiterId =
                    _mitarbeiterListe.Max(m => m.Id);
            }

            // Personalliste mit vorhandenen Mitarbeitern befüllen.
            RefreshDataGridView();

            // Ereignis für die farbliche Gestaltung der Teams.
            DgvPersonalliste.CellFormatting +=
                DgvPersonalliste_CellFormatting;

            // Neue Funktion:
            // Rechtsklick auf Mitarbeiter erkennen.
            DgvPersonalliste.CellMouseDown +=
                DgvPersonalliste_CellMouseDown;

            // Kontextmenü für den QR-Code-Druck erstellen.
            InitialisiereQrKontextmenue();

            // Platzhalter für sämtliche Eingabefelder setzen.
            SetPlaceholders();

            // Das dynamisch erstellte Kontextmenü beim Schließen
            // des Formulars ordnungsgemäß freigeben.
            this.Disposed += (sender, e) =>
            {
                if (_qrKontextMenue != null)
                {
                    _qrKontextMenue.Dispose();
                }
            };
        }


        // ============================================================
        // 3. PERSONALLISTE LADEN UND AKTUALISIEREN
        // ============================================================

        /// <summary>
        /// Aktualisiert die Mitarbeiterliste im DataGridView.
        ///
        /// Dabei werden:
        /// - Alter und Betriebszugehörigkeit neu berechnet
        /// - Mitarbeiter nach Team und Position sortiert
        /// - Spaltenüberschriften formatiert
        /// - Zeilennummern vergeben
        /// - Personal-Kennzahlen aktualisiert
        /// </summary>
        private void RefreshDataGridView()
        {
            // Alter und Betriebszugehörigkeit aktualisieren.
            foreach (var mitarbeiter in _mitarbeiterListe)
            {
                mitarbeiter.Alter =
                    BerechneAlter(mitarbeiter.Geburtstag);

                mitarbeiter.JahreUnternehmen =
                    BerechneJahreImUnternehmen(mitarbeiter.Eintritt);
            }

            // Gewünschte Reihenfolge der Mitarbeiterpositionen.
            var positionsReihenfolge = new List<string>
            {
                "Kostenstellenleiter:in",
                "Stv. Kostenstellenleiter:in",
                "Teamleiter:in",
                "Stv. Teamleiter:in",
                "Anlagentechniker:in",
                "Aufleger:in",
                "US-Bediener:in",
                "Werkzeugwart:in",
                "Karenz/Mutterschutz"
            };

            // Mitarbeiter zuerst nach Team und anschließend
            // nach der definierten Positionsreihenfolge sortieren.
            var sortierteListe = _mitarbeiterListe
                .OrderBy(m => m.Team)
                .ThenBy(m =>
                    positionsReihenfolge.IndexOf(m.Position))
                .ToList();

            // BindingSource als Datenquelle erstellen.
            BindingSource bindingSource = new BindingSource
            {
                DataSource = sortierteListe
            };

            // Mitarbeiter im DataGridView anzeigen.
            DgvPersonalliste.DataSource = bindingSource;

            // Datumsspalten formatieren.
            DgvPersonalliste.Columns["Eintritt"]
                .DefaultCellStyle.Format = "dd.MM.yyyy";

            DgvPersonalliste.Columns["Geburtstag"]
                .DefaultCellStyle.Format = "dd.MM.yyyy";

            // Spaltenüberschriften mittig ausrichten.
            DgvPersonalliste.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // Mehrzeilige Spaltenüberschriften aktivieren.
            DgvPersonalliste.ColumnHeadersDefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            DgvPersonalliste.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            DgvPersonalliste.ColumnHeadersHeight = 40;

            // Benutzerfreundliche Spaltenüberschriften.
            DgvPersonalliste.Columns["Personalnummer"].HeaderText =
                "Personal-\nnummer";

            DgvPersonalliste.Columns["JahreUnternehmen"].HeaderText =
                "Jahre im\nUnternehmen";

            DgvPersonalliste.Columns["Telefonnummer"].HeaderText =
                "Telefon-\nnummer";

            DgvPersonalliste.Columns["Wochenstunden"].HeaderText =
                "Wochen-\nstunden";

            DgvPersonalliste.Columns["Lohngruppe"].HeaderText =
                "Lohn-\ngruppe";

            DgvPersonalliste.Columns["DirekterVorgesetzter"].HeaderText =
                "Direkter\nVorgesetzter";

            // Bestehende Spaltenbreiten beibehalten.
            DgvPersonalliste.Columns[0].Width = 50;
            DgvPersonalliste.Columns[1].Width = 90;
            DgvPersonalliste.Columns[4].Width = 150;
            DgvPersonalliste.Columns[8].Width = 110;
            DgvPersonalliste.Columns[10].Width = 80;
            DgvPersonalliste.Columns[13].Width = 110;

            // Fortlaufende Nummerierung der angezeigten Zeilen.
            foreach (DataGridViewRow row in DgvPersonalliste.Rows)
            {
                row.Cells["Nummer"].Value = row.Index + 1;
            }

            // Personalstatistiken aktualisieren.
            BerechneDatenAusDgv();
        }


        // ============================================================
        // 4. PERSONALLISTE DRUCKEN
        // ============================================================

        /// <summary>
        /// Druckt eine reduzierte Personalliste.
        ///
        /// Ausgegeben werden:
        /// Vorname, Nachname, Eintritt, Geburtstag und Wochenstunden.
        ///
        /// Die Liste wird im Querformat gedruckt und bei Bedarf
        /// automatisch auf mehrere Seiten aufgeteilt.
        /// </summary>
        private void BtnPersonallisteDrucken_Click(
            object sender,
            EventArgs e)
        {
            // Prüfen, ob Mitarbeiter vorhanden sind.
            if (DgvPersonalliste.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Die Personalliste ist leer.",
                    "Drucken",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            try
            {
                // Druckdokument erzeugen.
                using (PrintDocument dokument = new PrintDocument())
                {
                    dokument.DocumentName = "Personalliste KST1127";

                    // Querformat für die tabellarische Darstellung.
                    dokument.DefaultPageSettings.Landscape = true;

                    // Seitenränder festlegen.
                    dokument.DefaultPageSettings.Margins =
                        new Margins(40, 40, 40, 40);

                    // Falls verfügbar, A4-Papier verwenden.
                    PaperSize a4 = dokument.PrinterSettings.PaperSizes
                        .Cast<PaperSize>()
                        .FirstOrDefault(p =>
                            p.PaperName.IndexOf(
                                "A4",
                                StringComparison.OrdinalIgnoreCase) >= 0);

                    if (a4 != null)
                    {
                        dokument.DefaultPageSettings.PaperSize = a4;
                    }

                    // Zähler vor jedem neuen Druckauftrag zurücksetzen.
                    dokument.BeginPrint += (s, args) =>
                    {
                        _druckZeile = 0;
                        _druckSeite = 0;
                    };

                    // Druckroutine für jede Seite registrieren.
                    dokument.PrintPage += DruckePersonallisteSeite;

                    // Windows-Druckerauswahl anzeigen.
                    using (PrintDialog dialog = new PrintDialog())
                    {
                        dialog.Document = dokument;
                        dialog.UseEXDialog = true;

                        // Erst nach Bestätigung tatsächlich drucken.
                        if (dialog.ShowDialog(this) == DialogResult.OK)
                        {
                            dokument.Print();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Die Liste konnte nicht gedruckt werden: " +
                    ex.Message,
                    "Druckfehler",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        /// <summary>
        /// Zeichnet eine einzelne Druckseite der Personalliste.
        /// Bei zu vielen Mitarbeitern werden weitere Seiten erzeugt.
        /// </summary>
        private void DruckePersonallisteSeite(
            object sender,
            PrintPageEventArgs e)
        {
            _druckSeite++;

            Rectangle rand = e.MarginBounds;

            float x = rand.Left;
            float y = rand.Top;

            float tabellenBreite = rand.Width;

            float kopfHoehe = 28f;
            float zeilenHoehe = 23f;

            // Felder, die in der Druckliste erscheinen sollen.
            string[] feldnamen =
            {
            "Personalnummer",
            "Vorname",
            "Nachname",
            "Eintritt",
            "Geburtstag",
            "Wochenstunden"
            };

            // Spaltenüberschriften für den Ausdruck.
            string[] titel =
            {
            "Personalnummer",
            "Vorname",
            "Nachname",
            "Eintritt",
            "Geburtstag",
            "Wochenstunden"
            };

            // Relative Breiten der einzelnen Tabellenspalten.
            // Die Summe aller Spaltenbreiten beträgt exakt 100 %.
            // Dadurch wird die verfügbare Druckbreite optimal genutzt.
            float[] breite =
            {
            tabellenBreite * 0.15f,  // Personalnummer: 15 %
            tabellenBreite * 0.19f,  // Vorname:        19 %
            tabellenBreite * 0.23f,  // Nachname:       23 %
            tabellenBreite * 0.14f,  // Eintritt:       14 %
            tabellenBreite * 0.14f,  // Geburtstag:    14 %
            tabellenBreite * 0.15f   // Wochenstunden:  15 %
            };

            using (Font titelSchrift =
                new Font("Segoe UI", 14f, FontStyle.Bold))

            using (Font kopfSchrift =
                new Font("Segoe UI", 9f, FontStyle.Bold))

            using (Font zeilenSchrift =
                new Font("Segoe UI", 9f, FontStyle.Regular))

            using (StringFormat textFormat = new StringFormat())
            {
                // Text innerhalb der Tabellenzellen ausrichten.
                textFormat.LineAlignment = StringAlignment.Center;

                textFormat.Trimming =
                    StringTrimming.EllipsisCharacter;

                textFormat.FormatFlags =
                    StringFormatFlags.NoWrap;

                // Hauptüberschrift drucken.
                e.Graphics.DrawString(
                    "Personalliste KST1127 - US-Reinigen/Vergüten",
                    titelSchrift,
                    Brushes.Black,
                    x,
                    y);

                y += 33f;

                // Datum und Mitarbeiteranzahl ergänzen.
                e.Graphics.DrawString(
                    "Stand: " +
                    DateTime.Today.ToString("dd.MM.yyyy") +
                    "    |    Mitarbeiter gesamt: " +
                    DgvPersonalliste.Rows.Count,
                    zeilenSchrift,
                    Brushes.Black,
                    x,
                    y);

                y += 31f;

                // Tabellenüberschrift auf jeder Seite zeichnen.
                float spalteX = x;

                for (int i = 0; i < feldnamen.Length; i++)
                {
                    RectangleF zelle = new RectangleF(
                        spalteX,
                        y,
                        breite[i],
                        kopfHoehe);

                    e.Graphics.FillRectangle(
                        Brushes.Gainsboro,
                        zelle);

                    e.Graphics.DrawRectangle(
                        Pens.Gray,
                        zelle.X,
                        zelle.Y,
                        zelle.Width,
                        zelle.Height);

                    e.Graphics.DrawString(
                        titel[i],
                        kopfSchrift,
                        Brushes.Black,
                        new RectangleF(
                            zelle.X + 5,
                            zelle.Y,
                            zelle.Width - 10,
                            zelle.Height),
                        textFormat);

                    spalteX += breite[i];
                }

                y += kopfHoehe;

                // Mitarbeiterzeilen zeichnen.
                while (_druckZeile < DgvPersonalliste.Rows.Count &&
                       y + zeilenHoehe <= rand.Bottom - 26)
                {
                    DataGridViewRow datensatz =
                        DgvPersonalliste.Rows[_druckZeile];

                    spalteX = x;

                    for (int i = 0; i < feldnamen.Length; i++)
                    {
                        RectangleF zelle = new RectangleF(
                            spalteX,
                            y,
                            breite[i],
                            zeilenHoehe);

                        // Abwechselnd weiße und hellgraue Zeilen.
                        Color hintergrund =
                            _druckZeile % 2 == 0
                                ? Color.White
                                : Color.FromArgb(242, 244, 247);

                        using (SolidBrush zeilenHintergrund =
                            new SolidBrush(hintergrund))
                        {
                            e.Graphics.FillRectangle(
                                zeilenHintergrund,
                                zelle);
                        }

                        // Zellrahmen zeichnen.
                        e.Graphics.DrawRectangle(
                            Pens.LightGray,
                            zelle.X,
                            zelle.Y,
                            zelle.Width,
                            zelle.Height);

                        // Inhalt aus der entsprechenden Zelle lesen.
                        object wert =
                            datensatz.Cells[feldnamen[i]].FormattedValue;

                        string text =
                            Convert.ToString(wert) ?? "";

                        // Zellinhalt ausgeben.
                        e.Graphics.DrawString(
                            text,
                            zeilenSchrift,
                            Brushes.Black,
                            new RectangleF(
                                zelle.X + 5,
                                zelle.Y,
                                zelle.Width - 10,
                                zelle.Height),
                            textFormat);

                        spalteX += breite[i];
                    }

                    y += zeilenHoehe;

                    // Nächste Mitarbeiterzeile für den Ausdruck.
                    _druckZeile++;
                }

                // Seitenzahl unten ausgeben.
                e.Graphics.DrawString(
                    "Seite " + _druckSeite,
                    zeilenSchrift,
                    Brushes.Gray,
                    x,
                    rand.Bottom - 19f);
            }

            // Falls Mitarbeiter übrig sind, weitere Seite anfordern.
            e.HasMorePages =
                _druckZeile < DgvPersonalliste.Rows.Count;
        }


        // ============================================================
        // 5. NEU: QR-CODE-KONTEXTMENÜ
        // ============================================================

        /// <summary>
        /// Erstellt das Kontextmenü für die Mitarbeiterliste.
        ///
        /// Das Menü wird dynamisch erzeugt.
        /// Es sind daher keine Anpassungen im Designer notwendig.
        /// </summary>
        private void InitialisiereQrKontextmenue()
        {
            // Neues Kontextmenü erstellen.
            _qrKontextMenue = new ContextMenuStrip();

            // Menüpunkt für den QR-Code-Druck.
            ToolStripMenuItem qrDrucken =
                new ToolStripMenuItem("QR-Code drucken");

            // Klick auf den Menüpunkt mit der Druckfunktion verbinden.
            qrDrucken.Click += QrCodeDrucken_Click;

            // Menüpunkt zum Kontextmenü hinzufügen.
            _qrKontextMenue.Items.Add(qrDrucken);
        }


        /// <summary>
        /// Wird bei einem Mausklick auf eine Zelle ausgelöst.
        ///
        /// Bei einem Rechtsklick:
        /// 1. Mitarbeiterzeile bestimmen
        /// 2. Zeile markieren
        /// 3. Mitarbeiter für den QR-Druck speichern
        /// 4. Kontextmenü anzeigen
        ///
        /// Rechtsklicks auf Spaltenüberschriften oder leere Bereiche
        /// werden ignoriert.
        /// </summary>
        private void DgvPersonalliste_CellMouseDown(
            object sender,
            DataGridViewCellMouseEventArgs e)
        {
            // Nur die rechte Maustaste berücksichtigen.
            if (e.Button != MouseButtons.Right)
            {
                return;
            }

            // Keine gültige Mitarbeiterzeile angeklickt.
            if (e.RowIndex < 0)
            {
                return;
            }

            // Die angeklickte Zeile auslesen.
            DataGridViewRow zeile =
                DgvPersonalliste.Rows[e.RowIndex];

            // Zugehöriges Mitarbeiterobjekt ermitteln.
            Mitarbeiter mitarbeiter =
                zeile.DataBoundItem as Mitarbeiter;

            // Falls kein Mitarbeiter vorhanden ist, abbrechen.
            if (mitarbeiter == null)
            {
                return;
            }

            // Mitarbeiter für den späteren Ausdruck merken.
            _mitarbeiterFuerQrDruck = mitarbeiter;

            // Bisherige Zeilenauswahl aufheben.
            DgvPersonalliste.ClearSelection();

            // Die angeklickte Mitarbeiterzeile auswählen.
            zeile.Selected = true;

            // Aktuelle Zelle auf die angeklickte Zeile setzen.
            if (e.ColumnIndex >= 0)
            {
                DgvPersonalliste.CurrentCell =
                    zeile.Cells[e.ColumnIndex];
            }

            // Kontextmenü an der Position des Mauszeigers öffnen.
            if (_qrKontextMenue != null)
            {
                _qrKontextMenue.Show(
                    DgvPersonalliste,
                    DgvPersonalliste.PointToClient(Cursor.Position));
            }
        }


        // ============================================================
        // 6. NEU: QR-CODE-DRUCK STARTEN
        // ============================================================

        /// <summary>
        /// Wird ausgeführt, wenn im Kontextmenü
        /// "QR-Code drucken" ausgewählt wird.
        ///
        /// Der QR-Code enthält ausschließlich die Personalnummer.
        ///
        /// Beispiel:
        /// Mitarbeiter: Max Mustermann
        /// Personalnummer: 101401
        ///
        /// Im QR-Code wird ausschließlich "101401" gespeichert.
        ///
        /// Die Druckausgabe besteht aus:
        /// - Vorname
        /// - QR-Code mit 20 x 20 mm
        /// - Personalnummer
        ///
        /// Vor dem Drucken erscheint die Windows-Druckerauswahl.
        /// </summary>
        private void QrCodeDrucken_Click(
            object sender,
            EventArgs e)
        {
            // Prüfen, ob ein Mitarbeiter ausgewählt wurde.
            if (_mitarbeiterFuerQrDruck == null)
            {
                MessageBox.Show(
                    "Bitte zuerst einen Mitarbeiter auswählen.",
                    "QR-Code drucken",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            // Mitarbeiter lokal referenzieren.
            // Dadurch ist sichergestellt, dass während dieses
            // Druckvorgangs immer derselbe Mitarbeiter verwendet wird.
            Mitarbeiter mitarbeiter = _mitarbeiterFuerQrDruck;

            // Personalnummer in eine Zeichenfolge umwandeln.
            // Es werden keine weiteren Informationen hinzugefügt.
            string personalnummer =
                mitarbeiter.Personalnummer.ToString(
                    CultureInfo.InvariantCulture);

            // Vorname für die Beschriftung auslesen.
            string vorname =
                (mitarbeiter.Vorname ?? "").Trim();

            // Eine gültige Personalnummer muss vorhanden sein.
            if (mitarbeiter.Personalnummer <= 0)
            {
                MessageBox.Show(
                    "Für diesen Mitarbeiter ist keine gültige " +
                    "Personalnummer vorhanden.",
                    "QR-Code drucken",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                // QR-Code-Matrix erzeugen.
                // Die QR-Code-Generierung erfolgt vollständig
                // innerhalb dieser Anwendung.
                //
                // Es ist keine Internetverbindung erforderlich.
                // Es werden keine externen Dienste aufgerufen.
                bool[,] qrMatrix =
                    PersonalQrGenerator.Erzeuge(personalnummer);

                // Windows-Druckdokument erstellen.
                using (PrintDocument dokument = new PrintDocument())
                {
                    // Anzeigename des Druckauftrags.
                    dokument.DocumentName =
                        "QR-Code - " +
                        vorname +
                        " - " +
                        personalnummer;

                    // Hochformat für den QR-Code-Ausdruck.
                    dokument.DefaultPageSettings.Landscape = false;

                    // Kleine Seitenränder für Etikettendrucker.
                    //
                    // Einheit der Margins-Klasse:
                    // 1/100 Zoll
                    //
                    // Wert 5 entspricht ungefähr 1,27 mm.
                    //
                    // Physikalische Druckerränder können größer sein.
                    dokument.DefaultPageSettings.Margins =
                        new Margins(10, 10, 10, 10);

                    // Zeichenkoordinaten beginnen am festgelegten Rand.
                    dokument.OriginAtMargins = true;

                    // Druckroutine für den QR-Code registrieren.
                    dokument.PrintPage += (s, args) =>
                    {
                        DruckeQrCodeSeite(
                            args,
                            qrMatrix,
                            vorname,
                            personalnummer);
                    };

                    // Windows-Druckerauswahl öffnen.
                    using (PrintDialog dialog = new PrintDialog())
                    {
                        dialog.Document = dokument;

                        // Modernen Windows-Druckdialog verwenden.
                        dialog.UseEXDialog = true;

                        // Auswahl eines beliebigen installierten
                        // Druckers ermöglichen.
                        dialog.AllowSelection = false;
                        dialog.AllowSomePages = false;
                        dialog.AllowPrintToFile = true;

                        // Nur drucken, wenn der Benutzer bestätigt.
                        if (dialog.ShowDialog(this) == DialogResult.OK)
                        {
                            // Druckauftrag an den ausgewählten
                            // Drucker übergeben.
                            dokument.Print();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Fehler bei QR-Erzeugung oder Druck anzeigen.
                MessageBox.Show(
                    "Der QR-Code konnte nicht gedruckt werden.\n\n" +
                    ex.Message,
                    "QR-Code-Druckfehler",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        /// <summary>
        /// Zeichnet das QR-Code-Etikett.
        ///
        /// Aufbau:
        ///
        ///          VORNAME
        ///
        ///        [ QR-CODE ]
        ///
        ///       PERSONALNUMMER
        ///
        /// Die gesamte QR-Code-Fläche einschließlich des weißen
        /// Ruherands misst exakt 30 x 30 mm.
        ///
        /// Das Druckformat wird über die physikalische Maßeinheit
        /// Millimeter festgelegt, nicht über Bildschirm-Pixel.
        /// </summary>
        private void DruckeQrCodeSeite(
        PrintPageEventArgs e,
        bool[,] qrMatrix,
        string vorname,
        string personalnummer)
        {
            // Größe eines QR-Codes: 3 x 3 cm
            const float qrGroesseMm = 30f;

            // QR-Version 1 hat 21 x 21 Datenmodule
            const int qrModuleAnzahl = 21;

            // Weiße Ruhezone um den QR-Code
            const int ruhezoneModule = 4;

            // Gesamte Modulanzahl inkl. Ruhezone
            const int moduleGesamt = qrModuleAnzahl + ruhezoneModule * 2;

            // Größe eines einzelnen Moduls
            float modulGroesseMm = qrGroesseMm / moduleGesamt;

            // In Millimetern zeichnen
            e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            e.Graphics.SmoothingMode = SmoothingMode.None;

            // Druckbereich von 1/100 Zoll in mm umrechnen
            float druckBreiteMm = e.MarginBounds.Width * 0.254f;
            float druckHoeheMm = e.MarginBounds.Height * 0.254f;

            // Abstand zwischen beiden QR-Blöcken
            const float abstandZwischenBloeckenMm = 80f;

            // Gesamtbreite beider QR-Codes inkl. Abstand
            float gesamtBreiteMm = (qrGroesseMm * 2f) + abstandZwischenBloeckenMm;

            // Mindesthöhe für Name + QR + Nummer
            const float etikettHoeheMm = 45f;

            // Prüfen, ob genug Platz vorhanden ist
            if (druckBreiteMm < gesamtBreiteMm || druckHoeheMm < etikettHoeheMm)
            {
                e.Cancel = true;

                MessageBox.Show(
                    "Die gewählte Papiergröße ist zu klein.\n\n" +
                    "Benötigte bedruckbare Fläche:\n" +
                    $"Mindestens {gesamtBreiteMm:0} mm Breite und {etikettHoeheMm:0} mm Höhe.\n\n" +
                    "Bitte ein größeres Papier- oder Etikettenformat auswählen.",
                    "Papierformat zu klein",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Beide QR-Blöcke gemeinsam horizontal zentrieren
            float startX = (druckBreiteMm - gesamtBreiteMm) / 2f;

            // Positionen der beiden QR-Codes
            float qr1X = startX;
            float qr2X = startX + qrGroesseMm + abstandZwischenBloeckenMm;

            // Y-Positionen
            float nameY = 2.5f;     // Name etwas tiefer, damit nichts abgeschnitten wird
            float qrY = 9f;         // QR-Code unter dem Namen
            float nummerY = qrY + qrGroesseMm + 1.5f;

            // Textbreite pro Block
            float textBreiteMm = qrGroesseMm + 8f;

            // Text horizontal zum jeweiligen QR-Code zentrieren
            float text1X = qr1X - ((textBreiteMm - qrGroesseMm) / 2f);
            float text2X = qr2X - ((textBreiteMm - qrGroesseMm) / 2f);

            // -----------------------------
            // BLOCK 1
            // -----------------------------

            // Vorname
            ZeichneZentriertenQrText(
                e.Graphics,
                vorname,
                text1X,
                nameY,
                textBreiteMm,
                5f,
                true);

            // Weißer Hintergrund für QR
            e.Graphics.FillRectangle(
                Brushes.White,
                qr1X,
                qrY,
                qrGroesseMm,
                qrGroesseMm);

            // QR-Module zeichnen
            for (int y = 0; y < qrModuleAnzahl; y++)
            {
                for (int x = 0; x < qrModuleAnzahl; x++)
                {
                    if (!qrMatrix[y, x])
                        continue;

                    float modulX = qr1X + (x + ruhezoneModule) * modulGroesseMm;
                    float modulY = qrY + (y + ruhezoneModule) * modulGroesseMm;

                    e.Graphics.FillRectangle(
                        Brushes.Black,
                        modulX,
                        modulY,
                        modulGroesseMm + 0.02f,
                        modulGroesseMm + 0.02f);
                }
            }

            // Personalnummer
            ZeichneZentriertenQrText(
                e.Graphics,
                personalnummer,
                text1X,
                nummerY,
                textBreiteMm,
                5f,
                false);

            // -----------------------------
            // BLOCK 2
            // -----------------------------

            // Vorname
            ZeichneZentriertenQrText(
                e.Graphics,
                vorname,
                text2X,
                nameY,
                textBreiteMm,
                5f,
                true);

            // Weißer Hintergrund für QR
            e.Graphics.FillRectangle(
                Brushes.White,
                qr2X,
                qrY,
                qrGroesseMm,
                qrGroesseMm);

            // QR-Module zeichnen
            for (int y = 0; y < qrModuleAnzahl; y++)
            {
                for (int x = 0; x < qrModuleAnzahl; x++)
                {
                    if (!qrMatrix[y, x])
                        continue;

                    float modulX = qr2X + (x + ruhezoneModule) * modulGroesseMm;
                    float modulY = qrY + (y + ruhezoneModule) * modulGroesseMm;

                    e.Graphics.FillRectangle(
                        Brushes.Black,
                        modulX,
                        modulY,
                        modulGroesseMm + 0.02f,
                        modulGroesseMm + 0.02f);
                }
            }

            // Personalnummer
            ZeichneZentriertenQrText(
                e.Graphics,
                personalnummer,
                text2X,
                nummerY,
                textBreiteMm,
                5f,
                false);

            // Nur eine Seite drucken
            e.HasMorePages = false;
        }


        // ============================================================
        // 8. NEU: TEXT FÜR QR-CODE-ETIKETT FORMATIEREN
        // ============================================================

        /// <summary>
        /// Zeichnet einen zentrierten Text in ein festes Rechteck.
        ///
        /// Bei zu langen Texten wird die Schriftgröße reduziert.
        ///
        /// Parameter:
        /// fett = true  -> Vorname in Fettschrift
        /// fett = false -> Personalnummer in normaler Schrift
        /// </summary>
        private void ZeichneZentriertenQrText(
            Graphics grafik,
            string text,
            float x,
            float y,
            float breite,
            float hoehe,
            bool fett)
        {
            // Leere Texte müssen nicht gezeichnet werden.
            if (string.IsNullOrWhiteSpace(text))
            {
                return;
            }

            // Gewünschter Schriftstil.
            FontStyle schriftStil =
                fett ? FontStyle.Bold : FontStyle.Regular;

            // Standardschriftgröße.
            float schriftGroesse =
                fett ? 8.5f : 8f;

            // Kleinste erlaubte Schriftgröße.
            const float minimaleSchriftGroesse = 5.5f;

            Font schrift = null;

            try
            {
                // Schriftgröße schrittweise reduzieren,
                // bis der Text in die gewünschte Breite passt.
                while (true)
                {
                    if (schrift != null)
                    {
                        schrift.Dispose();
                    }

                    schrift = new Font(
                        "Segoe UI",
                        schriftGroesse,
                        schriftStil);

                    SizeF textGroesse =
                        grafik.MeasureString(text, schrift);

                    // Text passt vollständig in die Breite.
                    if (textGroesse.Width <= breite)
                    {
                        break;
                    }

                    // Mindestschriftgröße erreicht.
                    if (schriftGroesse <= minimaleSchriftGroesse)
                    {
                        break;
                    }

                    schriftGroesse -= 0.5f;
                }

                // Text horizontal und vertikal zentrieren.
                using (StringFormat format = new StringFormat())
                {
                    format.Alignment = StringAlignment.Center;

                    format.LineAlignment =
                        StringAlignment.Center;

                    format.Trimming =
                        StringTrimming.EllipsisCharacter;

                    format.FormatFlags =
                        StringFormatFlags.NoWrap;

                    RectangleF textRechteck = new RectangleF(
                        x,
                        y,
                        breite,
                        hoehe);

                    // Text in Schwarz ausgeben.
                    grafik.DrawString(
                        text,
                        schrift,
                        Brushes.Black,
                        textRechteck,
                        format);
                }
            }
            finally
            {
                // Verwendete Schriftressource freigeben.
                if (schrift != null)
                {
                    schrift.Dispose();
                }
            }
        }


        // ============================================================
        // 9. NEU: EIGENER QR-CODE-GENERATOR
        // ============================================================

        /// <summary>
        /// Erzeugt einen standardkonformen QR-Code ohne NuGet-Pakete.
        ///
        /// Verwendete QR-Code-Eigenschaften:
        ///
        /// Version: 1
        /// Matrix: 21 x 21 Module
        /// Kodierung: Numeric Mode
        /// Fehlerkorrektur: Level H
        /// Maske: 0
        ///
        /// Level H erlaubt die Wiederherstellung von ungefähr
        /// 30 Prozent beschädigter Codewörter.
        ///
        /// QR-Version 1-H kann bis zu 17 numerische Zeichen
        /// speichern. Das ist für die vorhandenen Personalnummern
        /// ausreichend.
        ///
        /// Der Generator implementiert:
        /// - Numerische QR-Datenkodierung
        /// - Reed-Solomon-Fehlerkorrektur
        /// - Finder- und Timing-Muster
        /// - Formatinformationen
        /// - Datenplatzierung
        /// - QR-Maskierung
        ///
        /// Die Ausgabe ist eine boolesche Matrix:
        /// true  = schwarz
        /// false = weiß
        /// </summary>
        private sealed class PersonalQrGenerator
        {
            // QR-Version 1 besitzt immer 21 Module pro Seite.
            private const int Groesse = 21;

            // Version 1 mit Fehlerkorrektur H:
            // 9 Daten-Codewörter und 17 Fehlerkorrektur-Codewörter.
            private const int DatenCodewoerter = 9;
            private const int FehlerCodewoerter = 17;

            // QR-Matrix mit allen schwarzen und weißen Modulen.
            private readonly bool[,] _module =
                new bool[Groesse, Groesse];

            // Kennzeichnet Funktionsmodule.
            //
            // Diese Module dürfen bei der Platzierung der
            // eigentlichen Nutzdaten nicht überschrieben werden.
            private readonly bool[,] _funktionsmodule =
                new bool[Groesse, Groesse];


            /// <summary>
            /// Öffentlicher Einstiegspunkt für die QR-Erzeugung.
            /// Erwartet ausschließlich numerische Zeichen.
            /// </summary>
            public static bool[,] Erzeuge(string nummer)
            {
                if (string.IsNullOrEmpty(nummer))
                {
                    throw new ArgumentException(
                        "Die Personalnummer darf nicht leer sein.");
                }

                // QR-Version 1-H unterstützt maximal 17 Ziffern.
                if (nummer.Length > 17)
                {
                    throw new ArgumentException(
                        "Die Personalnummer ist für QR-Version 1 " +
                        "zu lang. Maximal 17 Ziffern sind möglich.");
                }

                // Prüfen, ob ausschließlich ASCII-Ziffern
                // von 0 bis 9 enthalten sind.
                foreach (char zeichen in nummer)
                {
                    if (zeichen < '0' || zeichen > '9')
                    {
                        throw new ArgumentException(
                            "Die Personalnummer darf ausschließlich " +
                            "Ziffern enthalten.");
                    }
                }

                // Generatorinstanz erstellen.
                PersonalQrGenerator generator =
                    new PersonalQrGenerator();

                // Fest definierte QR-Funktionsmuster einzeichnen.
                generator.ZeichneFunktionsmuster();

                // Personalnummer in QR-Datenbytes umwandeln.
                byte[] daten =
                    KodiereNumerischeDaten(nummer);

                // Reed-Solomon-Fehlerkorrektur berechnen.
                byte[] fehlerkorrektur =
                    BerechneFehlerkorrektur(
                        daten,
                        FehlerCodewoerter);

                // Daten und Fehlerkorrektur zusammenführen.
                byte[] codewoerter =
                    new byte[DatenCodewoerter + FehlerCodewoerter];

                Array.Copy(
                    daten,
                    0,
                    codewoerter,
                    0,
                    daten.Length);

                Array.Copy(
                    fehlerkorrektur,
                    0,
                    codewoerter,
                    DatenCodewoerter,
                    fehlerkorrektur.Length);

                // Datenbits in die QR-Matrix eintragen.
                generator.PlatziereDaten(codewoerter);

                // QR-Maske 0 auf die Datenmodule anwenden.
                generator.WendeMaskeAn();

                // Formatinformationen für Fehlerkorrektur H
                // und Maske 0 einzeichnen.
                generator.ZeichneFormatinformationen();

                // Fertige QR-Matrix zurückgeben.
                return generator._module;
            }


            // --------------------------------------------------------
            // 9.1 NUMERISCHE DATENKODIERUNG
            // --------------------------------------------------------

            /// <summary>
            /// Kodiert eine numerische Zeichenfolge nach QR-Standard.
            ///
            /// Numeric Mode:
            /// - Kennung: 0001
            /// - Zeichenanzahl: 10 Bit bei Version 1
            /// - 3 Ziffern: 10 Bit
            /// - 2 Ziffern: 7 Bit
            /// - 1 Ziffer: 4 Bit
            /// </summary>
            private static byte[] KodiereNumerischeDaten(
                string nummer)
            {
                List<bool> bits = new List<bool>();

                // QR-Moduskennung für numerische Daten.
                FuegeBitsHinzu(bits, 0x1, 4);

                // Anzahl der enthaltenen Ziffern.
                FuegeBitsHinzu(bits, nummer.Length, 10);

                // Personalnummer in Gruppen von maximal
                // drei Ziffern aufteilen.
                for (int i = 0; i < nummer.Length; i += 3)
                {
                    int anzahl =
                        Math.Min(3, nummer.Length - i);

                    string ziffernGruppe =
                        nummer.Substring(i, anzahl);

                    int wert = int.Parse(
                        ziffernGruppe,
                        CultureInfo.InvariantCulture);

                    // Anzahl der benötigten Bits bestimmen.
                    int bitAnzahl;

                    if (anzahl == 3)
                    {
                        bitAnzahl = 10;
                    }
                    else if (anzahl == 2)
                    {
                        bitAnzahl = 7;
                    }
                    else
                    {
                        bitAnzahl = 4;
                    }

                    FuegeBitsHinzu(
                        bits,
                        wert,
                        bitAnzahl);
                }

                // Maximale Datenkapazität in Bits.
                int maximaleBits = DatenCodewoerter * 8;

                if (bits.Count > maximaleBits)
                {
                    throw new InvalidOperationException(
                        "Die QR-Datenkapazität wurde überschritten.");
                }

                // Terminator mit maximal vier Nullbits ergänzen.
                int terminatorBits =
                    Math.Min(4, maximaleBits - bits.Count);

                FuegeBitsHinzu(bits, 0, terminatorBits);

                // Auf vollständige Bytes auffüllen.
                while (bits.Count % 8 != 0)
                {
                    bits.Add(false);
                }

                // Einzelne Bits in Bytes umwandeln.
                List<byte> daten = new List<byte>();

                for (int i = 0; i < bits.Count; i += 8)
                {
                    byte wert = 0;

                    for (int j = 0; j < 8; j++)
                    {
                        wert <<= 1;

                        if (bits[i + j])
                        {
                            wert |= 1;
                        }
                    }

                    daten.Add(wert);
                }

                // QR-Paddingbytes abwechselnd ergänzen.
                //
                // Standardwerte:
                // 0xEC und 0x11.
                bool naechstesEc = true;

                while (daten.Count < DatenCodewoerter)
                {
                    daten.Add(
                        naechstesEc
                            ? (byte)0xEC
                            : (byte)0x11);

                    naechstesEc = !naechstesEc;
                }

                return daten.ToArray();
            }


            /// <summary>
            /// Fügt eine festgelegte Anzahl von Bits hinzu.
            /// Das höchstwertige Bit wird zuerst eingetragen.
            /// </summary>
            private static void FuegeBitsHinzu(
                List<bool> bits,
                int wert,
                int anzahl)
            {
                for (int i = anzahl - 1; i >= 0; i--)
                {
                    bits.Add(
                        ((wert >> i) & 1) != 0);
                }
            }


            // --------------------------------------------------------
            // 9.2 REED-SOLOMON-FEHLERKORREKTUR
            // --------------------------------------------------------

            /// <summary>
            /// Berechnet die Reed-Solomon-Fehlerkorrekturbytes.
            ///
            /// Diese ermöglichen dem QR-Scanner das Lesen
            /// auch bei teilweise beschädigten QR-Codes.
            /// </summary>
            private static byte[] BerechneFehlerkorrektur(
                byte[] daten,
                int anzahlFehlerbytes)
            {
                // Generatorpolynom für Reed-Solomon erstellen.
                byte[] teiler =
                    new byte[anzahlFehlerbytes];

                teiler[anzahlFehlerbytes - 1] = 1;

                byte wurzel = 1;

                for (int i = 0; i < anzahlFehlerbytes; i++)
                {
                    for (int j = 0; j < anzahlFehlerbytes; j++)
                    {
                        teiler[j] =
                            GaloisMultiplizieren(
                                teiler[j],
                                wurzel);

                        if (j + 1 < anzahlFehlerbytes)
                        {
                            teiler[j] ^= teiler[j + 1];
                        }
                    }

                    wurzel =
                        GaloisMultiplizieren(wurzel, 0x02);
                }

                // Polynomdivision für die Fehlerkorrektur.
                byte[] rest =
                    new byte[anzahlFehlerbytes];

                foreach (byte datenByte in daten)
                {
                    byte faktor =
                        (byte)(datenByte ^ rest[0]);

                    // Restregister um eine Position verschieben.
                    for (int i = 0; i < anzahlFehlerbytes - 1; i++)
                    {
                        rest[i] = rest[i + 1];
                    }

                    rest[anzahlFehlerbytes - 1] = 0;

                    // Generatorpolynom berücksichtigen.
                    for (int i = 0; i < anzahlFehlerbytes; i++)
                    {
                        rest[i] ^= GaloisMultiplizieren(
                            teiler[i],
                            faktor);
                    }
                }

                return rest;
            }


            /// <summary>
            /// Multiplikation zweier Zahlen im endlichen
            /// Galois-Feld GF(256).
            ///
            /// Verwendetes irreduzibles Polynom: 0x11D.
            /// Dieses wird bei QR-Reed-Solomon verwendet.
            /// </summary>
            private static byte GaloisMultiplizieren(
                byte x,
                byte y)
            {
                int ergebnis = 0;

                for (int i = 7; i >= 0; i--)
                {
                    // Multiplikation mit x im Galois-Feld.
                    ergebnis =
                        (ergebnis << 1) ^
                        (((ergebnis >> 7) & 1) * 0x11D);

                    // Aktuelles Bit des zweiten Faktors
                    // einarbeiten.
                    ergebnis ^=
                        ((y >> i) & 1) * x;
                }

                return (byte)ergebnis;
            }


            // --------------------------------------------------------
            // 9.3 QR-FUNKTIONSMUSTER
            // --------------------------------------------------------

            /// <summary>
            /// Zeichnet sämtliche Funktionsmuster.
            ///
            /// Dazu gehören:
            /// - Drei Positionsmarkierungen
            /// - Weiße Trennbereiche
            /// - Timing-Muster
            ///
            /// QR-Version 1 besitzt keine zusätzlichen
            /// Alignment-Patterns.
            /// </summary>
            private void ZeichneFunktionsmuster()
            {
                // Positionsmarkierung links oben.
                ZeichnePositionsmuster(3, 3);

                // Positionsmarkierung rechts oben.
                ZeichnePositionsmuster(Groesse - 4, 3);

                // Positionsmarkierung links unten.
                ZeichnePositionsmuster(3, Groesse - 4);

                // Horizontales und vertikales Timing-Muster.
                for (int i = 8; i < Groesse - 8; i++)
                {
                    // Timing-Muster wechseln schwarz und weiß.
                    bool schwarz = i % 2 == 0;

                    SetzeFunktionsmodul(
                        i,
                        6,
                        schwarz);

                    SetzeFunktionsmodul(
                        6,
                        i,
                        schwarz);
                }

                // Formatbereiche bereits reservieren.
                //
                // Ihre endgültigen Schwarz-Weiß-Werte
                // werden später festgelegt.
                ReserviereFormatbereiche();
            }


            /// <summary>
            /// Zeichnet ein QR-Positionsmuster.
            ///
            /// Das Muster ist 7 x 7 Module groß.
            /// Zusätzlich wird eine weiße Trennzone berücksichtigt.
            /// </summary>
            private void ZeichnePositionsmuster(
                int mitteX,
                int mitteY)
            {
                for (int dy = -4; dy <= 4; dy++)
                {
                    for (int dx = -4; dx <= 4; dx++)
                    {
                        int x = mitteX + dx;
                        int y = mitteY + dy;

                        // Außerhalb der Matrix liegende
                        // Koordinaten ignorieren.
                        if (x < 0 || x >= Groesse ||
                            y < 0 || y >= Groesse)
                        {
                            continue;
                        }

                        // Abstand zum Mittelpunkt bestimmen.
                        int abstand =
                            Math.Max(
                                Math.Abs(dx),
                                Math.Abs(dy));

                        // Aufbau:
                        // Abstand 0/1: schwarz
                        // Abstand 2: weiß
                        // Abstand 3: schwarz
                        // Abstand 4: weißer Trennrand
                        bool schwarz =
                            abstand != 2 &&
                            abstand != 4;

                        SetzeFunktionsmodul(
                            x,
                            y,
                            schwarz);
                    }
                }
            }


            /// <summary>
            /// Reserviert alle Positionen der QR-Formatbits.
            ///
            /// Reservierte Module werden später nicht
            /// mit Personalnummer-Daten überschrieben.
            /// </summary>
            private void ReserviereFormatbereiche()
            {
                // Formatbereich rund um das linke obere Muster.
                for (int i = 0; i <= 5; i++)
                {
                    SetzeFunktionsmodul(8, i, false);
                    SetzeFunktionsmodul(i, 8, false);
                }

                SetzeFunktionsmodul(8, 7, false);
                SetzeFunktionsmodul(8, 8, false);
                SetzeFunktionsmodul(7, 8, false);

                // Formatbereich rechts oben.
                for (int i = 0; i < 8; i++)
                {
                    SetzeFunktionsmodul(
                        Groesse - 1 - i,
                        8,
                        false);
                }

                // Formatbereich links unten.
                for (int i = 0; i < 7; i++)
                {
                    SetzeFunktionsmodul(
                        8,
                        Groesse - 1 - i,
                        false);
                }

                // Fest vorgegebenes dunkles Modul.
                SetzeFunktionsmodul(
                    8,
                    Groesse - 8,
                    true);
            }


            /// <summary>
            /// Schreibt ein Funktionsmodul in die Matrix
            /// und markiert seine Position als reserviert.
            /// </summary>
            private void SetzeFunktionsmodul(
                int x,
                int y,
                bool schwarz)
            {
                _module[y, x] = schwarz;
                _funktionsmodule[y, x] = true;
            }


            // --------------------------------------------------------
            // 9.4 DATENMODULE PLATZIEREN
            // --------------------------------------------------------

            /// <summary>
            /// Platziert Daten- und Fehlerkorrekturbits
            /// nach dem vorgeschriebenen QR-Zickzackmuster.
            ///
            /// Die Daten beginnen rechts unten und verlaufen
            /// in Zweierspalten abwechselnd auf- und abwärts.
            ///
            /// Funktionsmodule werden übersprungen.
            /// </summary>
            private void PlatziereDaten(byte[] codewoerter)
            {
                int bitIndex = 0;

                int maximaleBits =
                    codewoerter.Length * 8;

                // Von rechts nach links durch die Matrix gehen.
                for (int rechts = Groesse - 1;
                     rechts >= 1;
                     rechts -= 2)
                {
                    // Die Timing-Spalte 6 darf nicht
                    // für Nutzdaten verwendet werden.
                    if (rechts == 6)
                    {
                        rechts = 5;
                    }

                    // Laufrichtung der jeweiligen Doppelspalte.
                    bool aufwaerts =
                        ((rechts + 1) & 2) == 0;

                    for (int vertikal = 0;
                         vertikal < Groesse;
                         vertikal++)
                    {
                        int y =
                            aufwaerts
                                ? Groesse - 1 - vertikal
                                : vertikal;

                        // Jeweils zwei benachbarte Spalten.
                        for (int spalte = 0;
                             spalte < 2;
                             spalte++)
                        {
                            int x = rechts - spalte;

                            // Reservierte Funktionsmodule überspringen.
                            if (_funktionsmodule[y, x])
                            {
                                continue;
                            }

                            // Das nächste Datenbit auslesen.
                            bool schwarz = false;

                            if (bitIndex < maximaleBits)
                            {
                                int byteIndex = bitIndex / 8;

                                int positionImByte =
                                    7 - (bitIndex % 8);

                                schwarz =
                                    ((codewoerter[byteIndex] >>
                                    positionImByte) & 1) != 0;
                            }

                            // Bit in der QR-Matrix speichern.
                            _module[y, x] = schwarz;

                            bitIndex++;
                        }
                    }
                }

                // Sicherheitsprüfung:
                // Sämtliche Codewort-Bits müssen platziert sein.
                if (bitIndex != maximaleBits)
                {
                    throw new InvalidOperationException(
                        "Die QR-Daten konnten nicht " +
                        "vollständig platziert werden.");
                }
            }


            // --------------------------------------------------------
            // 9.5 QR-MASKE
            // --------------------------------------------------------

            /// <summary>
            /// Wendet QR-Maske 0 an.
            ///
            /// Bedingung der Maske:
            /// (Zeile + Spalte) modulo 2 = 0
            ///
            /// Die Maske verändert ausschließlich Datenmodule.
            /// Funktionsmuster bleiben unverändert.
            ///
            /// Eine feste Maske ist QR-standardkonform.
            /// Eine automatische Maskenoptimierung ist für
            /// die Gültigkeit des Codes nicht erforderlich.
            /// </summary>
            private void WendeMaskeAn()
            {
                for (int y = 0; y < Groesse; y++)
                {
                    for (int x = 0; x < Groesse; x++)
                    {
                        // Funktionsmodule dürfen nicht verändert werden.
                        if (_funktionsmodule[y, x])
                        {
                            continue;
                        }

                        // Maskenbedingung 0.
                        if ((x + y) % 2 == 0)
                        {
                            _module[y, x] =
                                !_module[y, x];
                        }
                    }
                }
            }


            // --------------------------------------------------------
            // 9.6 QR-FORMATINFORMATIONEN
            // --------------------------------------------------------

            /// <summary>
            /// Zeichnet die 15 Formatbits des QR-Codes.
            ///
            /// Die Formatinformationen geben dem Scanner an:
            /// - Fehlerkorrekturstufe H
            /// - Verwendete Datenmaske 0
            ///
            /// Die Bits werden mit BCH-Fehlerkorrektur
            /// berechnet und anschließend an beiden
            /// vorgeschriebenen Stellen eingetragen.
            /// </summary>
            private void ZeichneFormatinformationen()
            {
                // QR-Formatkennwert für Level H:
                // H = binär 10 = dezimal 2.
                const int fehlerkorrekturKennung = 2;

                // Verwendete Maske.
                const int maskenNummer = 0;

                // Fünf ursprüngliche Formatbits.
                int daten =
                    (fehlerkorrekturKennung << 3) |
                    maskenNummer;

                // BCH-Rest berechnen.
                int rest = daten;

                for (int i = 0; i < 10; i++)
                {
                    rest =
                        (rest << 1) ^
                        (((rest >> 9) & 1) * 0x537);
                }

                // Formatbits zusammensetzen und
                // vorgeschriebene XOR-Maske anwenden.
                int formatBits =
                    ((daten << 10) | rest) ^ 0x5412;

                // ----------------------------------------------------
                // Erste Kopie links oben.
                // ----------------------------------------------------

                for (int i = 0; i <= 5; i++)
                {
                    SetzeFunktionsmodul(
                        8,
                        i,
                        LeseBit(formatBits, i));
                }

                SetzeFunktionsmodul(
                    8,
                    7,
                    LeseBit(formatBits, 6));

                SetzeFunktionsmodul(
                    8,
                    8,
                    LeseBit(formatBits, 7));

                SetzeFunktionsmodul(
                    7,
                    8,
                    LeseBit(formatBits, 8));

                for (int i = 9; i < 15; i++)
                {
                    SetzeFunktionsmodul(
                        14 - i,
                        8,
                        LeseBit(formatBits, i));
                }

                // ----------------------------------------------------
                // Zweite Kopie rechts oben und links unten.
                // ----------------------------------------------------

                for (int i = 0; i < 8; i++)
                {
                    SetzeFunktionsmodul(
                        Groesse - 1 - i,
                        8,
                        LeseBit(formatBits, i));
                }

                for (int i = 8; i < 15; i++)
                {
                    SetzeFunktionsmodul(
                        8,
                        Groesse - 15 + i,
                        LeseBit(formatBits, i));
                }

                // Festes dunkles Modul setzen.
                SetzeFunktionsmodul(
                    8,
                    Groesse - 8,
                    true);
            }


            /// <summary>
            /// Liest ein einzelnes Bit aus einer Ganzzahl.
            ///
            /// Bitposition 0 entspricht dem niedrigstwertigen Bit.
            /// </summary>
            private static bool LeseBit(
                int wert,
                int position)
            {
                return ((wert >> position) & 1) != 0;
            }
        }


        // ============================================================
        // 10. ALTER UND BETRIEBSZUGEHÖRIGKEIT BERECHNEN
        // ============================================================

        /// <summary>
        /// Berechnet das Alter eines Mitarbeiters
        /// anhand seines Geburtsdatums.
        /// </summary>
        private int BerechneAlter(DateTime geburtstag)
        {
            var heute = DateTime.Today;

            var alter =
                heute.Year - geburtstag.Year;

            // Geburtstag im laufenden Jahr noch nicht erreicht.
            if (geburtstag > heute.AddYears(-alter))
            {
                alter--;
            }

            return alter;
        }


        /// <summary>
        /// Berechnet die abgeschlossenen Jahre
        /// seit dem Eintritt in das Unternehmen.
        /// </summary>
        private int BerechneJahreImUnternehmen(DateTime eintritt)
        {
            var heute = DateTime.Today;

            var jahreImUnternehmen =
                heute.Year - eintritt.Year;

            // Eintrittsjubiläum im aktuellen Jahr
            // noch nicht erreicht.
            if (eintritt > heute.AddYears(-jahreImUnternehmen))
            {
                jahreImUnternehmen--;
            }

            return jahreImUnternehmen;
        }


        // ============================================================
        // 11. PLATZHALTER FÜR EINGABEFELDER
        // ============================================================

        /// <summary>
        /// Setzt die Platzhaltertexte aller Eingabefelder.
        /// </summary>
        private void SetPlaceholders()
        {
            // TextBox-Platzhalter.
            SetPlaceholder(
                txtboxPersonalnummer,
                "123456789");

            SetPlaceholder(
                txtboxVorname,
                "Günter");

            SetPlaceholder(
                txtboxNachname,
                "Günsterer");

            SetPlaceholder(
                txtboxTelefonnummer,
                "0664 / 9999999");

            SetPlaceholder(
                txtboxWochenstunden,
                "00,0 oder 00.0");

            // ComboBox-Platzhalter.
            AddPlaceholderToComboBox(
                comboBoxPosition,
                "Dropdown verwenden");

            AddPlaceholderToComboBox(
                comboboxTeam,
                "Dropdown verwenden");

            AddPlaceholderToComboBox(
                comboboxDirekterVorgesetzter,
                "Dropdown verwenden");

            AddPlaceholderToComboBox(
                comboboxLohngruppe,
                "Dropdown verwenden");
        }


        /// <summary>
        /// Fügt einer TextBox einen grauen Platzhalter hinzu.
        ///
        /// Bei Fokuserhalt wird der Platzhalter entfernt.
        /// Beim Verlassen eines leeren Feldes erscheint er erneut.
        /// </summary>
        private void SetPlaceholder(
            TextBox textBox,
            string placeholderText)
        {
            // Platzhalter in Grau darstellen.
            textBox.ForeColor = Color.Gray;
            textBox.Text = placeholderText;

            // Benutzer beginnt mit der Eingabe.
            textBox.GotFocus += (sender, e) =>
            {
                if (textBox.Text == placeholderText)
                {
                    textBox.Text = "";

                    textBox.ForeColor =
                        SystemColors.WindowText;
                }
            };

            // Benutzer verlässt das Eingabefeld.
            textBox.LostFocus += (sender, e) =>
            {
                if (string.IsNullOrEmpty(textBox.Text))
                {
                    textBox.Text = placeholderText;

                    textBox.ForeColor = Color.Gray;
                }
            };
        }


        /// <summary>
        /// Fügt einer ComboBox einen Platzhaltertext hinzu.
        ///
        /// Der Platzhalter wird grau dargestellt.
        /// Nach einer gültigen Auswahl erscheint der Text schwarz.
        /// </summary>
        private void AddPlaceholderToComboBox(
            ComboBox comboBox,
            string placeholderText)
        {
            comboBox.ForeColor = Color.Gray;

            comboBox.Text = placeholderText;

            // Platzhalter beim Öffnen entfernen.
            comboBox.GotFocus += (sender, e) =>
            {
                if (comboBox.Text == placeholderText)
                {
                    comboBox.Text = "";

                    comboBox.ForeColor =
                        SystemColors.WindowText;
                }
            };

            // Leeres Feld wieder mit Platzhalter versehen.
            comboBox.LostFocus += (sender, e) =>
            {
                if (string.IsNullOrEmpty(comboBox.Text))
                {
                    comboBox.Text = placeholderText;

                    comboBox.ForeColor = Color.Gray;
                }
            };

            // Farbe nach einer Auswahl zurücksetzen.
            comboBox.SelectedIndexChanged += (sender, e) =>
            {
                if (comboBox.SelectedIndex != -1)
                {
                    comboBox.ForeColor =
                        SystemColors.WindowText;
                }
            };
        }


        // ============================================================
        // 12. EINGABEFELDER ZURÜCKSETZEN
        // ============================================================

        /// <summary>
        /// Entfernt sämtliche Eingaben und stellt den
        /// ursprünglichen Zustand des Eingabebereichs wieder her.
        /// </summary>
        private void ClearInputFields()
        {
            // Textfelder leeren.
            txtboxPersonalnummer.Clear();
            txtboxVorname.Clear();
            txtboxNachname.Clear();

            // Auswahlfelder zurücksetzen.
            comboBoxPosition.SelectedIndex = -1;

            // Datum auf den aktuellen Tag setzen.
            datetimepickerEintritt.Value = DateTime.Now;
            datetimepickerGeburtstag.Value = DateTime.Now;

            comboboxTeam.SelectedIndex = -1;

            comboboxDirekterVorgesetzter.SelectedIndex = -1;

            // Weitere Textfelder zurücksetzen.
            txtboxTelefonnummer.Clear();
            txtboxWochenstunden.Clear();

            comboboxLohngruppe.SelectedIndex = -1;

            // Platzhalter erneut setzen.
            SetPlaceholders();
        }


        // ============================================================
        // 13. NEUEN MITARBEITER HINZUFÜGEN
        // ============================================================

        /// <summary>
        /// Überprüft alle Eingabefelder und erstellt
        /// nach Bestätigung einen neuen Mitarbeiter.
        ///
        /// Der neue Mitarbeiter wird in der JSON-Datei gespeichert.
        /// </summary>
        private void BtnNeuerMitarbeiter_Click(
            object sender,
            EventArgs e)
        {
            // Prüfen, ob alle Pflichtfelder ausgefüllt wurden.
            if (IsFieldEmpty(txtboxPersonalnummer, "123456789") ||
                IsFieldEmpty(txtboxVorname, "Günter") ||
                IsFieldEmpty(txtboxNachname, "Günsterer") ||
                IsFieldEmpty(comboBoxPosition, "Dropdown verwenden") ||
                IsFieldEmpty(comboboxTeam, "Dropdown verwenden") ||
                IsFieldEmpty(
                    comboboxDirekterVorgesetzter,
                    "Dropdown verwenden") ||
                IsFieldEmpty(txtboxTelefonnummer, "0664 / 9999999") ||
                IsFieldEmpty(txtboxWochenstunden, "00,0 oder 00.0") ||
                IsFieldEmpty(comboboxLohngruppe, "Dropdown verwenden"))
            {
                MessageBox.Show(
                    "Bitte füllen Sie alle erforderlichen Felder aus!",
                    "Eingabefehler",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Personalnummer muss eine gültige Ganzzahl sein.
            if (!int.TryParse(
                txtboxPersonalnummer.Text,
                out int personalnummer))
            {
                MessageBox.Show(
                    "Gültige Personalnummer auswählen!",
                    "Eingabefehler",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Wochenstunden müssen als Dezimalzahl vorliegen.
            if (!decimal.TryParse(
                txtboxWochenstunden.Text,
                out decimal wochenstunden))
            {
                MessageBox.Show(
                    "Gültige Wochenstunden eingeben!",
                    "Eingabefehler",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Sicherheitsabfrage vor dem Hinzufügen.
            var result = MessageBox.Show(
                "Mitarbeiter hinzufügen?",
                "Mitarbeiter hinzufügen",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            // Mitarbeiter nur nach Bestätigung anlegen.
            if (result == DialogResult.Yes)
            {
                // Neues Mitarbeiterobjekt mit Eingabedaten erstellen.
                var neuerMitarbeiter = new Mitarbeiter
                {
                    Id = ++_currentMitarbeiterId,

                    Personalnummer = personalnummer,

                    Vorname = txtboxVorname.Text,

                    Nachname = txtboxNachname.Text,

                    Position = comboBoxPosition.Text,

                    Eintritt = datetimepickerEintritt.Value,

                    Geburtstag = datetimepickerGeburtstag.Value,

                    Team = int.Parse(comboboxTeam.Text),

                    DirekterVorgesetzter =
                        comboboxDirekterVorgesetzter.Text,

                    Telefonnummer = txtboxTelefonnummer.Text,

                    Wochenstunden = wochenstunden,

                    Lohngruppe = comboboxLohngruppe.Text
                };

                // Mitarbeiter zur vorhandenen Liste hinzufügen.
                _mitarbeiterListe.Add(neuerMitarbeiter);

                // Neue Liste in der JSON-Datei speichern.
                _mitarbeiterService.SaveMitarbeiter(
                    _mitarbeiterListe);

                // Anzeige aktualisieren.
                RefreshDataGridView();

                // Eingabefelder für nächsten Vorgang zurücksetzen.
                ClearInputFields();
            }
        }


        // ============================================================
        // 14. EINGABEFELDER VALIDIEREN
        // ============================================================

        /// <summary>
        /// Prüft, ob eine TextBox oder ComboBox leer ist
        /// oder lediglich den Platzhaltertext enthält.
        ///
        /// Rückgabewert:
        /// true  = Feld ist leer oder ungültig
        /// false = Feld enthält eine Eingabe
        /// </summary>
        private bool IsFieldEmpty(
            Control control,
            string placeholderText)
        {
            if (control is TextBox textBox)
            {
                return
                    string.IsNullOrWhiteSpace(textBox.Text) ||
                    textBox.Text == placeholderText;
            }
            else if (control is ComboBox comboBox)
            {
                return
                    string.IsNullOrWhiteSpace(comboBox.Text) ||
                    comboBox.Text == placeholderText;
            }

            return false;
        }


        // ============================================================
        // 15. MITARBEITER LÖSCHEN
        // ============================================================

        /// <summary>
        /// Löscht den ausgewählten Mitarbeiter nach einer
        /// Sicherheitsabfrage aus der Mitarbeiterliste.
        ///
        /// Die Änderung wird anschließend in JSON gespeichert.
        /// </summary>
        private void BtnMitarbeiterLoeschen_Click(
            object sender,
            EventArgs e)
        {
            // Prüfen, ob ein Mitarbeiter ausgewählt wurde.
            if (IsFieldEmpty(txtboxPersonalnummer, "123456789") ||
                IsFieldEmpty(txtboxVorname, "Günter") ||
                IsFieldEmpty(txtboxNachname, "Günsterer") ||
                IsFieldEmpty(comboBoxPosition, "Dropdown verwenden") ||
                IsFieldEmpty(comboboxTeam, "Dropdown verwenden") ||
                IsFieldEmpty(
                    comboboxDirekterVorgesetzter,
                    "Dropdown verwenden") ||
                IsFieldEmpty(txtboxTelefonnummer, "0664 / 9999999") ||
                IsFieldEmpty(txtboxWochenstunden, "00,0 oder 00.0") ||
                IsFieldEmpty(comboboxLohngruppe, "Dropdown verwenden"))
            {
                MessageBox.Show(
                    "Mitarbeiter zuerst auswählen!",
                    "Eingabefehler",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Aktuelle Zeile prüfen.
            if (DgvPersonalliste.CurrentRow != null)
            {
                // Sicherheitsabfrage.
                var result = MessageBox.Show(
                    "Mitarbeiter löschen?",
                    "Mitarbeiter löschen",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Ausgewähltes Mitarbeiterobjekt ermitteln.
                    var selectedMitarbeiter =
                        (Mitarbeiter)
                        DgvPersonalliste.CurrentRow.DataBoundItem;

                    // Mitarbeiter aus der Liste entfernen.
                    _mitarbeiterListe.Remove(
                        selectedMitarbeiter);

                    // Aktualisierte Mitarbeiterliste speichern.
                    _mitarbeiterService.SaveMitarbeiter(
                        _mitarbeiterListe);

                    // Anzeige aktualisieren.
                    RefreshDataGridView();

                    // Eingabefelder zurücksetzen.
                    ClearInputFields();
                }
            }
            else
            {
                MessageBox.Show(
                    "Zuerst Mitarbeiter aus Liste auswählen.",
                    "Mitarbeiter löschen",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }


        // ============================================================
        // 16. MITARBEITER BEARBEITEN
        // ============================================================

        /// <summary>
        /// Überträgt die Änderungen aus den Eingabefeldern
        /// in den ausgewählten Mitarbeiterdatensatz.
        ///
        /// Nach Bestätigung wird die JSON-Datei aktualisiert.
        /// </summary>
        private void BtnMitarbeiterAnpassen_Click(
            object sender,
            EventArgs e)
        {
            // Prüfen, ob gültige Daten vorhanden sind.
            if (IsFieldEmpty(txtboxPersonalnummer, "123456789") ||
                IsFieldEmpty(txtboxVorname, "Günter") ||
                IsFieldEmpty(txtboxNachname, "Günsterer") ||
                IsFieldEmpty(comboBoxPosition, "Dropdown verwenden") ||
                IsFieldEmpty(comboboxTeam, "Dropdown verwenden") ||
                IsFieldEmpty(
                    comboboxDirekterVorgesetzter,
                    "Dropdown verwenden") ||
                IsFieldEmpty(txtboxTelefonnummer, "0664/9999999") ||
                IsFieldEmpty(txtboxWochenstunden, "00,0") ||
                IsFieldEmpty(comboboxLohngruppe, "Dropdown verwenden"))
            {
                MessageBox.Show(
                    "Mitarbeiter zuerst auswählen!",
                    "Eingabefehler",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Prüfen, ob eine Zeile ausgewählt ist.
            if (DgvPersonalliste.CurrentRow != null)
            {
                // Änderungen bestätigen lassen.
                var result = MessageBox.Show(
                    "Änderungen von Mitarbeiter speichern?",
                    "Mitarbeiter anpassen",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Ausgewähltes Mitarbeiterobjekt auslesen.
                    var selectedMitarbeiter =
                        (Mitarbeiter)
                        DgvPersonalliste.CurrentRow.DataBoundItem;

                    // ------------------------------------------------
                    // Änderungen auf das Mitarbeiterobjekt übertragen.
                    // ------------------------------------------------

                    selectedMitarbeiter.Personalnummer =
                        int.Parse(txtboxPersonalnummer.Text);

                    selectedMitarbeiter.Vorname =
                        txtboxVorname.Text;

                    selectedMitarbeiter.Nachname =
                        txtboxNachname.Text;

                    selectedMitarbeiter.Position =
                        comboBoxPosition.Text;

                    selectedMitarbeiter.Eintritt =
                        datetimepickerEintritt.Value;

                    selectedMitarbeiter.Geburtstag =
                        datetimepickerGeburtstag.Value;

                    selectedMitarbeiter.Team =
                        int.Parse(comboboxTeam.Text);

                    selectedMitarbeiter.DirekterVorgesetzter =
                        comboboxDirekterVorgesetzter.Text;

                    selectedMitarbeiter.Telefonnummer =
                        txtboxTelefonnummer.Text;

                    selectedMitarbeiter.Wochenstunden =
                        decimal.Parse(txtboxWochenstunden.Text);

                    selectedMitarbeiter.Lohngruppe =
                        comboboxLohngruppe.Text;

                    // ------------------------------------------------
                    // Änderungen dauerhaft speichern.
                    // ------------------------------------------------

                    _mitarbeiterService.SaveMitarbeiter(
                        _mitarbeiterListe);

                    // DataGridView aktualisieren.
                    RefreshDataGridView();

                    // Eingabefelder zurücksetzen.
                    ClearInputFields();
                }
            }
            else
            {
                MessageBox.Show(
                    "Zuerst Mitarbeiter aus Liste auswählen.",
                    "Mitarbeiter anpassen",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }


        // ============================================================
        // 17. MITARBEITER IN DER LISTE AUSWÄHLEN
        // ============================================================

        /// <summary>
        /// Wird bei einem normalen Zellklick ausgeführt.
        ///
        /// Die Daten des ausgewählten Mitarbeiters werden
        /// in die Eingabefelder übernommen.
        ///
        /// Dadurch kann der Mitarbeiter anschließend
        /// bearbeitet oder gelöscht werden.
        /// </summary>
        private void DgvPersonalliste_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            // Prüfen, ob eine gültige Mitarbeiterzeile
            // angeklickt wurde.
            if (e.RowIndex >= 0)
            {
                // Mitarbeiterobjekt der angeklickten Zeile.
                var selectedMitarbeiter =
                    (Mitarbeiter)
                    DgvPersonalliste.Rows[e.RowIndex].DataBoundItem;

                // ----------------------------------------------------
                // Eingabefelder mit Mitarbeiterdaten befüllen.
                // ----------------------------------------------------

                txtboxPersonalnummer.Text =
                    selectedMitarbeiter.Personalnummer.ToString();

                txtboxVorname.Text =
                    selectedMitarbeiter.Vorname;

                txtboxNachname.Text =
                    selectedMitarbeiter.Nachname;

                comboBoxPosition.Text =
                    selectedMitarbeiter.Position;

                datetimepickerEintritt.Value =
                    selectedMitarbeiter.Eintritt;

                datetimepickerGeburtstag.Value =
                    selectedMitarbeiter.Geburtstag;

                comboboxTeam.Text =
                    selectedMitarbeiter.Team.ToString();

                comboboxDirekterVorgesetzter.Text =
                    selectedMitarbeiter.DirekterVorgesetzter;

                txtboxTelefonnummer.Text =
                    selectedMitarbeiter.Telefonnummer;

                txtboxWochenstunden.Text =
                    selectedMitarbeiter.Wochenstunden.ToString();

                comboboxLohngruppe.Text =
                    selectedMitarbeiter.Lohngruppe;

                // ----------------------------------------------------
                // Platzhalterfarben zurücksetzen.
                //
                // Ausgewählte Mitarbeiterdaten sollen normal
                // dargestellt werden und nicht in Platzhaltergrau.
                // ----------------------------------------------------

                txtboxPersonalnummer.ForeColor =
                    SystemColors.WindowText;

                txtboxVorname.ForeColor =
                    SystemColors.WindowText;

                txtboxNachname.ForeColor =
                    SystemColors.WindowText;

                comboBoxPosition.ForeColor =
                    SystemColors.WindowText;

                datetimepickerEintritt.ForeColor =
                    SystemColors.WindowText;

                datetimepickerGeburtstag.ForeColor =
                    SystemColors.WindowText;

                comboboxTeam.ForeColor =
                    SystemColors.WindowText;

                comboboxDirekterVorgesetzter.ForeColor =
                    SystemColors.WindowText;

                txtboxTelefonnummer.ForeColor =
                    SystemColors.WindowText;

                txtboxWochenstunden.ForeColor =
                    SystemColors.WindowText;

                comboboxLohngruppe.ForeColor =
                    SystemColors.WindowText;
            }
            else
            {
                // Bei Klick auf eine Überschrift
                // Eingabefelder zurücksetzen.
                ClearInputFields();
            }
        }


        // ============================================================
        // 18. TEAMFARBEN IN DER PERSONALLISTE
        // ============================================================

        /// <summary>
        /// Formatiert die Zeilen des DataGridView abhängig
        /// von der Teamnummer.
        ///
        /// Team 136 = SandyBrown
        /// Team 158 = Silver
        /// Team 159 = LightGray
        /// Team 160 = LightGoldenrodYellow
        ///
        /// Alle anderen Teams erhalten einen weißen Hintergrund.
        /// </summary>
        private void DgvPersonalliste_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            // Nur die Teamspalte auswerten.
            if (DgvPersonalliste.Columns[e.ColumnIndex].Name == "Team")
            {
                // Teamnummer aus der Zelle lesen.
                var teamValue =
                    DgvPersonalliste.Rows[e.RowIndex]
                        .Cells["Team"].Value;

                if (teamValue != null)
                {
                    // Teamnummer als Ganzzahl interpretieren.
                    if (int.TryParse(
                        teamValue.ToString(),
                        out int teamNumber))
                    {
                        // Zeilenfarbe entsprechend der
                        // vorhandenen Teamnummer festlegen.
                        switch (teamNumber)
                        {
                            case 136:

                                DgvPersonalliste.Rows[e.RowIndex]
                                    .DefaultCellStyle.BackColor =
                                        Color.SandyBrown;

                                break;

                            case 158:

                                DgvPersonalliste.Rows[e.RowIndex]
                                    .DefaultCellStyle.BackColor =
                                        Color.Silver;

                                break;

                            case 159:

                                DgvPersonalliste.Rows[e.RowIndex]
                                    .DefaultCellStyle.BackColor =
                                        Color.LightGray;

                                break;

                            case 160:

                                DgvPersonalliste.Rows[e.RowIndex]
                                    .DefaultCellStyle.BackColor =
                                        Color.LightGoldenrodYellow;

                                break;

                            default:

                                DgvPersonalliste.Rows[e.RowIndex]
                                    .DefaultCellStyle.BackColor =
                                        Color.White;

                                break;
                        }
                    }
                }
            }
        }


        // ============================================================
        // 19. PERSONALSTATISTIKEN BERECHNEN
        // ============================================================

        /// <summary>
        /// Ermittelt die wichtigsten Personal-Kennzahlen:
        ///
        /// - Mitarbeiter gesamt
        /// - Vollzeitmitarbeiter
        /// - Teilzeitmitarbeiter
        /// - Mitarbeiter in Karenz oder Mutterschutz
        /// - Vollzeitäquivalent
        /// - Produktivanteile
        /// - Allgemeiner Anteil
        ///
        /// Die Berechnungslogik und bestehenden Faktoren
        /// bleiben gegenüber der bisherigen Version erhalten.
        /// </summary>
        private void BerechneDatenAusDgv()
        {
            // --------------------------------------------------------
            // 19.1 ZÄHLER UND SUMMEN INITIALISIEREN
            // --------------------------------------------------------

            int mitarbeiterzahl = 0;

            int vollzeit = 0;

            int teilzeit = 0;

            int karenz = 0;

            double vollzeitAequivalent = 0.0;

            double produktiv = 0.0;


            // --------------------------------------------------------
            // 19.2 TEILZEITFAKTOREN DEFINIEREN
            // --------------------------------------------------------

            // Zuordnung der Wochenstunden zum bestehenden
            // Vollzeitäquivalent-Faktor.
            var produktivTeilzeit = new Dictionary<string, double>
            {
                { "16", 0.42 },
                { "18", 0.47 },
                { "19", 0.49 },
                { "20", 0.52 },
                { "23", 0.6 }
            };


            // --------------------------------------------------------
            // 19.3 PRODUKTIVITÄTSFAKTOREN DER POSITIONEN
            // --------------------------------------------------------

            // Der Faktor beschreibt den bisherigen
            // produktiven Anteil der jeweiligen Position.
            var produktivPosition = new Dictionary<string, double>
            {
                { "Aufleger:in", 1.0 },

                { "Teamleiter:in", 0.5 },

                { "Stv. Teamleiter:in", 0.75 },

                { "Anlagentechniker:in", 1.0 },

                { "US-Bediener:in", 1.0 },

                { "Werkzeugwart:in", 1.0 },

                { "Karenz/Mutterschutz", 0.0 }
            };


            // --------------------------------------------------------
            // 19.4 MITARBEITER DURCHLAUFEN
            // --------------------------------------------------------

            foreach (DataGridViewRow row in DgvPersonalliste.Rows)
            {
                // Mitarbeitergesamtzahl erhöhen.
                mitarbeiterzahl++;

                lblMitarbeiterGesamt.Text =
                    mitarbeiterzahl.ToString();

                // Wochenstunden aus der bestehenden Spalte lesen.
                string wochenstunden =
                    row.Cells[11].Value.ToString();


                // ----------------------------------------------------
                // VOLLZEIT
                // ----------------------------------------------------

                if (wochenstunden == "38,5" ||
                    wochenstunden == "38.5")
                {
                    vollzeit++;

                    lblVollzeit.Text =
                        vollzeit.ToString();

                    // Vollzeitkraft entspricht Faktor 1.
                    vollzeitAequivalent += 1;
                }

                // ----------------------------------------------------
                // KARENZ / MUTTERSCHUTZ
                // ----------------------------------------------------

                else if (
                    row.Cells["Position"].Value != null &&
                    row.Cells["Position"].Value.ToString() ==
                        "Karenz/Mutterschutz" &&
                    wochenstunden == "0")
                {
                    karenz++;

                    lblKarenz.Text =
                        karenz.ToString();
                }

                // ----------------------------------------------------
                // TEILZEIT
                // ----------------------------------------------------

                else
                {
                    teilzeit++;

                    lblTeilzeit.Text =
                        teilzeit.ToString();

                    // Teilzeitfaktor berücksichtigen,
                    // sofern ein entsprechender Wert definiert ist.
                    if (produktivTeilzeit.ContainsKey(wochenstunden))
                    {
                        vollzeitAequivalent +=
                            produktivTeilzeit[wochenstunden];
                    }
                }


                // ----------------------------------------------------
                // 19.5 PRODUKTIVANTEIL BERECHNEN
                // ----------------------------------------------------

                if (row.Cells["Position"].Value != null)
                {
                    string position =
                        row.Cells["Position"].Value.ToString();

                    // Nur Positionen berücksichtigen,
                    // für die ein Produktivitätsfaktor existiert.
                    if (produktivPosition.ContainsKey(position) &&
                        (
                            wochenstunden == "38,5" ||
                            wochenstunden == "38.5" ||
                            produktivTeilzeit.ContainsKey(wochenstunden)
                        ))
                    {
                        // Produktivität ergibt sich aus dem
                        // Positionsfaktor und Beschäftigungsausmaß.
                        produktiv +=
                            produktivPosition[position] *
                            (
                                wochenstunden == "38,5" ||
                                wochenstunden == "38.5"
                                    ? 1
                                    : produktivTeilzeit[wochenstunden]
                            );
                    }
                }
            }


            // --------------------------------------------------------
            // 19.6 ERGEBNISSE IN DEN LABELS ANZEIGEN
            // --------------------------------------------------------

            // Vollzeitäquivalent.
            lblVollzeitAequivalent.Text =
                vollzeitAequivalent.ToString();

            // Produktivanteile.
            lblProduktivstunden.Text =
                produktiv.ToString();

            // Allgemeiner Anteil als Differenz.
            lblAlgemein.Text =
                (vollzeitAequivalent - produktiv).ToString();

            // Mitarbeiter in Karenz oder Mutterschutz.
            lblKarenz.Text =
                karenz.ToString();
        }
    }
}
