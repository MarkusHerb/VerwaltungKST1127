
using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Newtonsoft.Json;

namespace VerwaltungKST1127.Produktionsauswertung
{
    public partial class Form_ProductionCockpit : Form
    {
        // Aktualisierungsintervall: 5 Minuten
        private const int RefreshSeconds = 300;

        private int _remainingSeconds = RefreshSeconds;

        private bool _initialized;
        private bool _isLoading;

        private string _htmlTemplate;
        private DateTime? _lastSuccessfulRefresh;

        public Form_ProductionCockpit()
        {
            InitializeComponent();

            // Events zentral verbinden.
            Load += Form_ProductionCockpit_Load;
            btnNeuLaden.Click += btnNeuLaden_Click;
            chkAutoRefresh.CheckedChanged += chkAutoRefresh_CheckedChanged;
            timerAutoRefresh.Tick += timerAutoRefresh_Tick;
            FormClosing += (s, e) => timerAutoRefresh.Stop();
        }

        // Initialisierung beim Öffnen des Fensters.
        private async void Form_ProductionCockpit_Load(
            object sender, EventArgs e)
        {
            try
            {
                lblStatus.Text = "Initialisiere WebView2...";

                string userDataFolder = Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData),
                    "VerwaltungKST1127",
                    "WebView2");

                Directory.CreateDirectory(userDataFolder);

                var environment =
                    await CoreWebView2Environment.CreateAsync(
                        null, userDataFolder);

                if (IsDisposed || Disposing)
                    return;

                await webView.EnsureCoreWebView2Async(environment);

                if (IsDisposed || Disposing)
                    return;

                // Browserfunktionen deaktivieren.
                webView.CoreWebView2.Settings
                    .AreDefaultContextMenusEnabled = false;

                webView.CoreWebView2.Settings
                    .AreDevToolsEnabled = false;

                webView.CoreWebView2.Settings
                    .IsStatusBarEnabled = false;

                _htmlTemplate = LadeHtmlTemplate();

                _initialized = true;

                // Dashboard beim Öffnen sofort laden.
                await LadeDashboardAsync();

                if (!IsDisposed && !Disposing && chkAutoRefresh.Checked)
                    timerAutoRefresh.Start();
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                    lblStatus.Text = "Initialisierungsfehler: " + ex.Message;
            }
        }

        // Produktions- und RFID-Daten aktualisieren.
        private async Task LadeDashboardAsync()
        {
            if (!_initialized || _isLoading || IsDisposed || Disposing)
                return;

            _isLoading = true;
            btnNeuLaden.Enabled = false;

            lblStatus.Text = "Lade Produktions- und RFID-Daten...";

            try
            {
                var data =
                    await ProductionCockpitDataService.LoadAsync();

                if (IsDisposed || Disposing)
                    return;

                // HTML-relevante Zeichen im JSON sicher maskieren.
                string json = JsonConvert.SerializeObject(
                    data,
                    new JsonSerializerSettings
                    {
                        StringEscapeHandling =
                            StringEscapeHandling.EscapeHtml
                    });

                string injection =
                    "<script>window.__COCKPIT_DATA__ = "
                    + json + ";</script>";

                string html = _htmlTemplate.Replace(
                    "</head>",
                    injection + "</head>");

                webView.CoreWebView2.NavigateToString(html);

                _lastSuccessfulRefresh = DateTime.Now;

                lblStatus.Text =
                    "Letzte Aktualisierung: "
                    + _lastSuccessfulRefresh.Value.ToString("HH:mm:ss");
            }
            catch (Exception ex)
            {
                // Keine MessageBox: Das Cockpit soll dauerhaft
                // ohne Benutzereingriff weiterlaufen können.
                if (!IsDisposed && !Disposing)
                {
                    string stand = _lastSuccessfulRefresh.HasValue
                        ? _lastSuccessfulRefresh.Value.ToString("HH:mm:ss")
                        : "keine Daten";

                    lblStatus.Text =
                        "Daten möglicherweise veraltet! Stand: "
                        + stand + " | " + ex.Message;
                }
            }
            finally
            {
                _isLoading = false;

                if (!IsDisposed && !Disposing)
                {
                    btnNeuLaden.Enabled = true;
                    ResetCountdown();
                }
            }
        }

        // HTML-Datei als eingebettete Ressource laden.
        private string LadeHtmlTemplate()
        {
            const string resourceName =
                "VerwaltungKST1127.Produktionsauswertung."
                + "Resources.ProductionCockpit.html";

            var assembly = Assembly.GetExecutingAssembly();

            using (var stream =
                assembly.GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                {
                    throw new InvalidOperationException(
                        "ProductionCockpit.html wurde nicht gefunden. "
                        + "Buildvorgang der HTML-Datei überprüfen.");
                }

                using (var reader = new StreamReader(stream))
                    return reader.ReadToEnd();
            }
        }

        // Manuelle Aktualisierung.
        private async void btnNeuLaden_Click(
            object sender, EventArgs e)
        {
            await LadeDashboardAsync();
        }

        // Auto-Aktualisierung aktivieren oder deaktivieren.
        private void chkAutoRefresh_CheckedChanged(
            object sender, EventArgs e)
        {
            if (chkAutoRefresh.Checked)
            {
                ResetCountdown();

                if (_initialized)
                    timerAutoRefresh.Start();
            }
            else
            {
                timerAutoRefresh.Stop();
                lblCountdown.Text = "Pausiert";
            }
        }

        // Countdown nach jeder Aktualisierung zurücksetzen.
        private void ResetCountdown()
        {
            _remainingSeconds = RefreshSeconds;
            AktualisiereCountdown();
        }

        private void AktualisiereCountdown()
        {
            if (!chkAutoRefresh.Checked)
            {
                lblCountdown.Text = "Pausiert";
                return;
            }

            lblCountdown.Text = string.Format(
                "{0:00}:{1:00}",
                _remainingSeconds / 60,
                _remainingSeconds % 60);
        }

        // Sekündlicher Timer.
        private async void timerAutoRefresh_Tick(
            object sender, EventArgs e)
        {
            if (!chkAutoRefresh.Checked || _isLoading)
                return;

            _remainingSeconds--;

            if (_remainingSeconds <= 0)
                await LadeDashboardAsync();
            else
                AktualisiereCountdown();
        }
    }
}
