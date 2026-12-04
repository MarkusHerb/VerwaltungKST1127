
namespace VerwaltungKST1127.Produktionsauswertung
{
    partial class Form_ProductionCockpit
    {
        private System.ComponentModel.IContainer components = null;

        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
        private System.Windows.Forms.FlowLayoutPanel panelToolbar;
        private System.Windows.Forms.Button btnNeuLaden;
        private System.Windows.Forms.CheckBox chkAutoRefresh;
        private System.Windows.Forms.Label lblCountdown;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Timer timerAutoRefresh;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components =
                new System.ComponentModel.Container();

            this.webView =
                new Microsoft.Web.WebView2.WinForms.WebView2();

            this.panelToolbar =
                new System.Windows.Forms.FlowLayoutPanel();

            this.btnNeuLaden = new System.Windows.Forms.Button();
            this.chkAutoRefresh = new System.Windows.Forms.CheckBox();
            this.lblCountdown = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();

            this.timerAutoRefresh =
                new System.Windows.Forms.Timer(this.components);

            ((System.ComponentModel.ISupportInitialize)
                (this.webView)).BeginInit();

            this.panelToolbar.SuspendLayout();
            this.SuspendLayout();

            // WebView2
            this.webView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webView.DefaultBackgroundColor =
                System.Drawing.Color.FromArgb(20, 23, 38);

            this.webView.Name = "webView";
            this.webView.TabIndex = 0;

            // Obere Werkzeugleiste
            this.panelToolbar.Dock =
                System.Windows.Forms.DockStyle.Top;

            this.panelToolbar.Height = 42;
            this.panelToolbar.WrapContents = false;

            this.panelToolbar.BackColor =
                System.Drawing.Color.FromArgb(23, 28, 48);

            this.panelToolbar.Padding =
                new System.Windows.Forms.Padding(8, 5, 8, 5);

            // Neu laden
            this.btnNeuLaden.Name = "btnNeuLaden";
            this.btnNeuLaden.Text = "Neu laden";

            this.btnNeuLaden.Size =
                new System.Drawing.Size(110, 28);

            this.btnNeuLaden.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnNeuLaden.BackColor =
                System.Drawing.Color.FromArgb(125, 204, 238);

            this.btnNeuLaden.ForeColor =
                System.Drawing.Color.FromArgb(20, 23, 38);

            // Auto-Aktualisierung
            this.chkAutoRefresh.Name = "chkAutoRefresh";
            this.chkAutoRefresh.Text = "Auto-Aktualisierung";
            this.chkAutoRefresh.AutoSize = true;
            this.chkAutoRefresh.Checked = true;
            this.chkAutoRefresh.ForeColor = System.Drawing.Color.White;

            this.chkAutoRefresh.Margin =
                new System.Windows.Forms.Padding(12, 8, 3, 3);

            // Countdown
            this.lblCountdown.Name = "lblCountdown";
            this.lblCountdown.Text = "05:00";
            this.lblCountdown.AutoSize = true;

            this.lblCountdown.ForeColor =
                System.Drawing.Color.FromArgb(125, 204, 238);

            this.lblCountdown.Margin =
                new System.Windows.Forms.Padding(10, 8, 15, 3);

            // Statusanzeige
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Initialisiere Dashboard...";
            this.lblStatus.AutoSize = true;

            this.lblStatus.ForeColor =
                System.Drawing.Color.FromArgb(180, 190, 215);

            this.lblStatus.Margin =
                new System.Windows.Forms.Padding(10, 8, 3, 3);

            // Timer: Countdown im Sekundentakt
            this.timerAutoRefresh.Interval = 1000;

            // Steuerelemente zur Werkzeugleiste hinzufügen
            this.panelToolbar.Controls.Add(this.btnNeuLaden);
            this.panelToolbar.Controls.Add(this.chkAutoRefresh);
            this.panelToolbar.Controls.Add(this.lblCountdown);
            this.panelToolbar.Controls.Add(this.lblStatus);

            // Hauptfenster
            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;

            this.ClientSize =
                new System.Drawing.Size(1600, 900);

            this.MinimumSize =
                new System.Drawing.Size(1200, 700);

            this.BackColor =
                System.Drawing.Color.FromArgb(20, 23, 38);

            this.Font = new System.Drawing.Font("Segoe UI", 9F);

            // Hauptlayout: Werkzeugleiste und Dashboard strikt trennen.
            var mainLayout = new System.Windows.Forms.TableLayoutPanel();

            mainLayout.Name = "mainLayout";
            mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            mainLayout.ColumnCount = 1;
            mainLayout.RowCount = 2;

            mainLayout.Margin = System.Windows.Forms.Padding.Empty;
            mainLayout.Padding = System.Windows.Forms.Padding.Empty;

            mainLayout.ColumnStyles.Add(
                new System.Windows.Forms.ColumnStyle(
                    System.Windows.Forms.SizeType.Percent, 100F));

            // Obere Werkzeugleiste mit fixer Höhe.
            mainLayout.RowStyles.Add(
                new System.Windows.Forms.RowStyle(
                    System.Windows.Forms.SizeType.Absolute, 42F));

            // Dashboard nutzt den gesamten verbleibenden Platz.
            mainLayout.RowStyles.Add(
                new System.Windows.Forms.RowStyle(
                    System.Windows.Forms.SizeType.Percent, 100F));

            this.panelToolbar.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.panelToolbar.Margin =
                System.Windows.Forms.Padding.Empty;

            this.webView.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.webView.Margin =
                System.Windows.Forms.Padding.Empty;

            mainLayout.Controls.Add(this.panelToolbar, 0, 0);
            mainLayout.Controls.Add(this.webView, 0, 1);

            this.Controls.Add(mainLayout);

            this.Name = "Form_ProductionCockpit";
            this.Text = "Smart Production Cockpit";

            ((System.ComponentModel.ISupportInitialize)
                (this.webView)).EndInit();

            this.panelToolbar.ResumeLayout(false);
            this.panelToolbar.PerformLayout();

            this.ResumeLayout(false);
        }
    }
}
