// ====================================================================
// KSt 1127 - Industrial Control Center (Designer-sichere Ausgabe)
// Nur Standard-WinForms-Steuerelemente. Keine externen Custom-Typen.
// Originale Eventhandler bleiben unverändert und befinden sich in Form_Start.cs.
// ====================================================================
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace VerwaltungKST1127
{
    partial class Form_Start
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }
        #region Vom Windows Form-Designer generierter Code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Start));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.pictureBoxLinsenPrismen = new System.Windows.Forms.PictureBox();
            this.TimerDatumUhrzeit = new System.Windows.Forms.Timer(this.components);
            this.LblUeberschrift = new System.Windows.Forms.Label();
            this.LblUhrzeitDatum = new System.Windows.Forms.Label();
            this.BtnSerienartikelPrototyp = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.BtnPrototypenAuftragErstellen = new System.Windows.Forms.Button();
            this.LblInfo1 = new System.Windows.Forms.Label();
            this.BtnFarbwerte = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.LblQualitaet = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.Organisation = new System.Windows.Forms.Label();
            this.BtnMateriallager = new System.Windows.Forms.Button();
            this.BtnInformation = new System.Windows.Forms.Button();
            this.BtnLupe = new System.Windows.Forms.Button();
            this.BtnHomepage = new System.Windows.Forms.Button();
            this.ListBoxDocuments = new System.Windows.Forms.ListBox();
            this.BtnPersonalliste = new System.Windows.Forms.Button();
            this.PictureBoxBestellung = new System.Windows.Forms.PictureBox();
            this.process1 = new System.Diagnostics.Process();
            this.TimerCpu = new System.Windows.Forms.Timer(this.components);
            this.TimerRam = new System.Windows.Forms.Timer(this.components);
            this.LblRam = new System.Windows.Forms.Label();
            this.LblCpu = new System.Windows.Forms.Label();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.TimerBild = new System.Windows.Forms.Timer(this.components);
            this.chartPerformance = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.label1 = new System.Windows.Forms.Label();
            this.BtnEingabeRingSpannzange = new System.Windows.Forms.Button();
            this.lblOberflaechenGestern = new System.Windows.Forms.Label();
            this.lblOberflaechenHeute = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.TimerOberflaechenHeute = new System.Windows.Forms.Timer(this.components);
            this.BtngesamtOberflaechen = new System.Windows.Forms.Button();
            this.BtnGlasWaschDaten = new System.Windows.Forms.Button();
            this.BtnVerwaltung = new System.Windows.Forms.Button();
            this.lblOberflaechenGesamt = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblAngemeldet = new System.Windows.Forms.Label();
            this.btnProduktionsauswertung = new System.Windows.Forms.Button();
            this.BtnArtikelAendern = new System.Windows.Forms.Button();
            this.BtnRFIDAnischtWaschen = new System.Windows.Forms.Button();
            this.btnDatenExportTabellen = new System.Windows.Forms.Button();
            this.btnProduktionGestern = new System.Windows.Forms.Button();
            this.btnProduktionsTrend = new System.Windows.Forms.Button();
            this.BtnRingSegmentVerwaltung = new System.Windows.Forms.Button();
            this.industrialSurface = new System.Windows.Forms.Panel();
            this.industrialCardProduction = new System.Windows.Forms.Panel();
            this.industrialTitleProduction = new System.Windows.Forms.Panel();
            this.lblIndustrialHeadingProduction = new System.Windows.Forms.Label();
            this.lblIndustrialProductionGroup = new System.Windows.Forms.Label();
            this.industrialCardQuality = new System.Windows.Forms.Panel();
            this.btnProductionCockpit = new System.Windows.Forms.Button();
            this.industrialTitleQuality = new System.Windows.Forms.Panel();
            this.lblIndustrialHeadingQuality = new System.Windows.Forms.Label();
            this.lblIndustrialQualityGroup = new System.Windows.Forms.Label();
            this.industrialCardDepartment = new System.Windows.Forms.Panel();
            this.industrialTitleDepartment = new System.Windows.Forms.Panel();
            this.lblIndustrialHeadingDepartment = new System.Windows.Forms.Label();
            this.lblIndustrialDepartmentGroup = new System.Windows.Forms.Label();
            this.industrialCardRight = new System.Windows.Forms.Panel();
            this.industrialTitleRight = new System.Windows.Forms.Panel();
            this.lblIndustrialHeadingRight = new System.Windows.Forms.Label();
            this.lblIndustrialDocsCaption = new System.Windows.Forms.Label();
            this.industrialStats = new System.Windows.Forms.Panel();
            this.lblIndustrialStatsCaption = new System.Windows.Forms.Label();
            this.lblIndustrialStatsHeute = new System.Windows.Forms.Label();
            this.lblIndustrialStatsGestern = new System.Windows.Forms.Label();
            this.lblIndustrialStatsGesamt = new System.Windows.Forms.Label();
            this.industrialFooter = new System.Windows.Forms.Panel();
            this.lblIndustrialFooterLeft = new System.Windows.Forms.Label();
            this.lblIndustrialFooterRight = new System.Windows.Forms.Label();
            this.industrialHeader = new System.Windows.Forms.Panel();
            this.industrialHeaderAccent = new System.Windows.Forms.Panel();
            this.industrialMetricDate = new System.Windows.Forms.Panel();
            this.lblIndustrialDateCaption = new System.Windows.Forms.Label();
            this.industrialMetricUser = new System.Windows.Forms.Panel();
            this.lblIndustrialUserCaption = new System.Windows.Forms.Label();
            this.industrialMetricChart = new System.Windows.Forms.Panel();
            this.industrialMetricCpu = new System.Windows.Forms.Panel();
            this.industrialMetricRam = new System.Windows.Forms.Panel();
            this.lblIndustrialChartCaption = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLinsenPrismen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBoxBestellung)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPerformance)).BeginInit();
            this.industrialSurface.SuspendLayout();
            this.industrialCardProduction.SuspendLayout();
            this.industrialTitleProduction.SuspendLayout();
            this.industrialCardQuality.SuspendLayout();
            this.industrialTitleQuality.SuspendLayout();
            this.industrialCardDepartment.SuspendLayout();
            this.industrialTitleDepartment.SuspendLayout();
            this.industrialCardRight.SuspendLayout();
            this.industrialTitleRight.SuspendLayout();
            this.industrialStats.SuspendLayout();
            this.industrialFooter.SuspendLayout();
            this.industrialHeader.SuspendLayout();
            this.industrialMetricDate.SuspendLayout();
            this.industrialMetricUser.SuspendLayout();
            this.industrialMetricChart.SuspendLayout();
            this.industrialMetricCpu.SuspendLayout();
            this.industrialMetricRam.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBoxLinsenPrismen
            // 
            this.pictureBoxLinsenPrismen.BackColor = System.Drawing.Color.Transparent;
            this.pictureBoxLinsenPrismen.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxLinsenPrismen.Image")));
            this.pictureBoxLinsenPrismen.Location = new System.Drawing.Point(1324, 14);
            this.pictureBoxLinsenPrismen.Name = "pictureBoxLinsenPrismen";
            this.pictureBoxLinsenPrismen.Size = new System.Drawing.Size(140, 144);
            this.pictureBoxLinsenPrismen.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxLinsenPrismen.TabIndex = 3;
            this.pictureBoxLinsenPrismen.TabStop = false;
            // 
            // TimerDatumUhrzeit
            // 
            this.TimerDatumUhrzeit.Interval = 1000;
            this.TimerDatumUhrzeit.Tick += new System.EventHandler(this.TimerDatumUhrzeit_Tick);
            // 
            // LblUeberschrift
            // 
            this.LblUeberschrift.BackColor = System.Drawing.Color.Transparent;
            this.LblUeberschrift.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.LblUeberschrift.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.LblUeberschrift.Location = new System.Drawing.Point(29, 30);
            this.LblUeberschrift.Name = "LblUeberschrift";
            this.LblUeberschrift.Size = new System.Drawing.Size(1180, 54);
            this.LblUeberschrift.TabIndex = 2;
            this.LblUeberschrift.Text = "Verwaltung Kst1127  |  US-Reinigen / Vergüten";
            this.LblUeberschrift.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LblUhrzeitDatum
            // 
            this.LblUhrzeitDatum.BackColor = System.Drawing.Color.Transparent;
            this.LblUhrzeitDatum.Font = new System.Drawing.Font("Segoe UI", 11.6F, System.Drawing.FontStyle.Bold);
            this.LblUhrzeitDatum.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.LblUhrzeitDatum.Location = new System.Drawing.Point(11, 20);
            this.LblUhrzeitDatum.Name = "LblUhrzeitDatum";
            this.LblUhrzeitDatum.Size = new System.Drawing.Size(240, 25);
            this.LblUhrzeitDatum.TabIndex = 1;
            this.LblUhrzeitDatum.Text = "Datum + Uhrzeit";
            this.LblUhrzeitDatum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // BtnSerienartikelPrototyp
            // 
            this.BtnSerienartikelPrototyp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(96)))), ((int)(((byte)(79)))));
            this.BtnSerienartikelPrototyp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnSerienartikelPrototyp.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(164)))), ((int)(((byte)(135)))));
            this.BtnSerienartikelPrototyp.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(61)))));
            this.BtnSerienartikelPrototyp.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(122)))), ((int)(((byte)(97)))));
            this.BtnSerienartikelPrototyp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSerienartikelPrototyp.Font = new System.Drawing.Font("Segoe UI", 9.2F, System.Drawing.FontStyle.Bold);
            this.BtnSerienartikelPrototyp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.BtnSerienartikelPrototyp.Location = new System.Drawing.Point(16, 150);
            this.BtnSerienartikelPrototyp.Name = "BtnSerienartikelPrototyp";
            this.BtnSerienartikelPrototyp.Padding = new System.Windows.Forms.Padding(12, 0, 4, 0);
            this.BtnSerienartikelPrototyp.Size = new System.Drawing.Size(142, 64);
            this.BtnSerienartikelPrototyp.TabIndex = 2;
            this.BtnSerienartikelPrototyp.Text = "＋  Neuer Artikel";
            this.BtnSerienartikelPrototyp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnSerienartikelPrototyp.UseVisualStyleBackColor = false;
            this.BtnSerienartikelPrototyp.Click += new System.EventHandler(this.BtnSerienartikelPrototyp_Click);
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 100);
            this.panel1.TabIndex = 0;
            this.panel1.Visible = false;
            // 
            // panel2
            // 
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(200, 100);
            this.panel2.TabIndex = 0;
            this.panel2.Visible = false;
            // 
            // BtnPrototypenAuftragErstellen
            // 
            this.BtnPrototypenAuftragErstellen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(96)))), ((int)(((byte)(79)))));
            this.BtnPrototypenAuftragErstellen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnPrototypenAuftragErstellen.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(164)))), ((int)(((byte)(135)))));
            this.BtnPrototypenAuftragErstellen.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(61)))));
            this.BtnPrototypenAuftragErstellen.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(122)))), ((int)(((byte)(97)))));
            this.BtnPrototypenAuftragErstellen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnPrototypenAuftragErstellen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.BtnPrototypenAuftragErstellen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.BtnPrototypenAuftragErstellen.Location = new System.Drawing.Point(16, 490);
            this.BtnPrototypenAuftragErstellen.Name = "BtnPrototypenAuftragErstellen";
            this.BtnPrototypenAuftragErstellen.Padding = new System.Windows.Forms.Padding(12, 0, 4, 0);
            this.BtnPrototypenAuftragErstellen.Size = new System.Drawing.Size(298, 56);
            this.BtnPrototypenAuftragErstellen.TabIndex = 5;
            this.BtnPrototypenAuftragErstellen.Text = "⚗  Prototypenauftrag erstellen";
            this.BtnPrototypenAuftragErstellen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnPrototypenAuftragErstellen.UseVisualStyleBackColor = false;
            this.BtnPrototypenAuftragErstellen.Click += new System.EventHandler(this.BtnPrototypenAuftragErstellen_Click);
            // 
            // LblInfo1
            // 
            this.LblInfo1.Location = new System.Drawing.Point(0, 0);
            this.LblInfo1.Name = "LblInfo1";
            this.LblInfo1.Size = new System.Drawing.Size(100, 23);
            this.LblInfo1.TabIndex = 0;
            this.LblInfo1.Visible = false;
            // 
            // BtnFarbwerte
            // 
            this.BtnFarbwerte.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(96)))), ((int)(((byte)(79)))));
            this.BtnFarbwerte.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnFarbwerte.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(164)))), ((int)(((byte)(135)))));
            this.BtnFarbwerte.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(61)))));
            this.BtnFarbwerte.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(122)))), ((int)(((byte)(97)))));
            this.BtnFarbwerte.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnFarbwerte.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.BtnFarbwerte.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.BtnFarbwerte.Location = new System.Drawing.Point(16, 85);
            this.BtnFarbwerte.Name = "BtnFarbwerte";
            this.BtnFarbwerte.Padding = new System.Windows.Forms.Padding(12, 0, 4, 0);
            this.BtnFarbwerte.Size = new System.Drawing.Size(298, 54);
            this.BtnFarbwerte.TabIndex = 6;
            this.BtnFarbwerte.Text = "◎  Farbauswertung";
            this.BtnFarbwerte.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnFarbwerte.UseVisualStyleBackColor = false;
            this.BtnFarbwerte.Click += new System.EventHandler(this.BtnFarbwerte_Click);
            // 
            // panel3
            // 
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(200, 100);
            this.panel3.TabIndex = 0;
            this.panel3.Visible = false;
            // 
            // LblQualitaet
            // 
            this.LblQualitaet.Location = new System.Drawing.Point(0, 0);
            this.LblQualitaet.Name = "LblQualitaet";
            this.LblQualitaet.Size = new System.Drawing.Size(100, 23);
            this.LblQualitaet.TabIndex = 0;
            this.LblQualitaet.Visible = false;
            // 
            // panel4
            // 
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(200, 100);
            this.panel4.TabIndex = 0;
            this.panel4.Visible = false;
            // 
            // Organisation
            // 
            this.Organisation.Location = new System.Drawing.Point(0, 0);
            this.Organisation.Name = "Organisation";
            this.Organisation.Size = new System.Drawing.Size(100, 23);
            this.Organisation.TabIndex = 0;
            this.Organisation.Visible = false;
            // 
            // BtnMateriallager
            // 
            this.BtnMateriallager.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(96)))), ((int)(((byte)(79)))));
            this.BtnMateriallager.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnMateriallager.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(164)))), ((int)(((byte)(135)))));
            this.BtnMateriallager.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(61)))));
            this.BtnMateriallager.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(122)))), ((int)(((byte)(97)))));
            this.BtnMateriallager.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnMateriallager.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.BtnMateriallager.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.BtnMateriallager.Location = new System.Drawing.Point(16, 85);
            this.BtnMateriallager.Name = "BtnMateriallager";
            this.BtnMateriallager.Padding = new System.Windows.Forms.Padding(12, 0, 4, 0);
            this.BtnMateriallager.Size = new System.Drawing.Size(298, 54);
            this.BtnMateriallager.TabIndex = 11;
            this.BtnMateriallager.Text = "▣  Materiallager";
            this.BtnMateriallager.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnMateriallager.UseVisualStyleBackColor = false;
            this.BtnMateriallager.Click += new System.EventHandler(this.BtnMateriallager_Click);
            // 
            // BtnInformation
            // 
            this.BtnInformation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(79)))));
            this.BtnInformation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnInformation.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(231)))), ((int)(((byte)(151)))));
            this.BtnInformation.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(79)))));
            this.BtnInformation.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(160)))), ((int)(((byte)(97)))));
            this.BtnInformation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnInformation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.BtnInformation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.BtnInformation.Location = new System.Drawing.Point(218, 525);
            this.BtnInformation.Name = "BtnInformation";
            this.BtnInformation.Padding = new System.Windows.Forms.Padding(12, 0, 4, 0);
            this.BtnInformation.Size = new System.Drawing.Size(185, 31);
            this.BtnInformation.TabIndex = 19;
            this.BtnInformation.Text = "ⓘ  Information";
            this.BtnInformation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnInformation.UseVisualStyleBackColor = false;
            this.BtnInformation.Click += new System.EventHandler(this.BtnInformation_Click);
            // 
            // BtnLupe
            // 
            this.BtnLupe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(79)))));
            this.BtnLupe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnLupe.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(231)))), ((int)(((byte)(151)))));
            this.BtnLupe.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(79)))));
            this.BtnLupe.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(160)))), ((int)(((byte)(97)))));
            this.BtnLupe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnLupe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.BtnLupe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.BtnLupe.Location = new System.Drawing.Point(16, 525);
            this.BtnLupe.Name = "BtnLupe";
            this.BtnLupe.Padding = new System.Windows.Forms.Padding(12, 0, 4, 0);
            this.BtnLupe.Size = new System.Drawing.Size(185, 31);
            this.BtnLupe.TabIndex = 18;
            this.BtnLupe.Text = "↗  Intranet";
            this.BtnLupe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnLupe.UseVisualStyleBackColor = false;
            this.BtnLupe.Click += new System.EventHandler(this.BtnLupe_Click);
            // 
            // BtnHomepage
            // 
            this.BtnHomepage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(79)))));
            this.BtnHomepage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnHomepage.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(231)))), ((int)(((byte)(151)))));
            this.BtnHomepage.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(79)))));
            this.BtnHomepage.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(160)))), ((int)(((byte)(97)))));
            this.BtnHomepage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnHomepage.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.BtnHomepage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.BtnHomepage.Location = new System.Drawing.Point(16, 482);
            this.BtnHomepage.Name = "BtnHomepage";
            this.BtnHomepage.Padding = new System.Windows.Forms.Padding(12, 0, 4, 0);
            this.BtnHomepage.Size = new System.Drawing.Size(387, 34);
            this.BtnHomepage.TabIndex = 17;
            this.BtnHomepage.Text = "⌂  Homepage";
            this.BtnHomepage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnHomepage.UseVisualStyleBackColor = false;
            this.BtnHomepage.Click += new System.EventHandler(this.BtnHomepage_Click);
            // 
            // ListBoxDocuments
            // 
            this.ListBoxDocuments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(42)))), ((int)(((byte)(35)))));
            this.ListBoxDocuments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ListBoxDocuments.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ListBoxDocuments.Font = new System.Drawing.Font("Segoe UI", 9.1F);
            this.ListBoxDocuments.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.ListBoxDocuments.FormattingEnabled = true;
            this.ListBoxDocuments.ItemHeight = 15;
            this.ListBoxDocuments.Location = new System.Drawing.Point(16, 95);
            this.ListBoxDocuments.Name = "ListBoxDocuments";
            this.ListBoxDocuments.Size = new System.Drawing.Size(387, 167);
            this.ListBoxDocuments.TabIndex = 2;
            this.ListBoxDocuments.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.ListBoxDocuments_DrawItem);
            this.ListBoxDocuments.DoubleClick += new System.EventHandler(this.ListBoxDocuments_DoubleClick);
            this.ListBoxDocuments.MouseLeave += new System.EventHandler(this.ListBoxDocuments_MouseLeave);
            this.ListBoxDocuments.MouseMove += new System.Windows.Forms.MouseEventHandler(this.ListBoxDocuments_MouseMove);
            // 
            // BtnPersonalliste
            // 
            this.BtnPersonalliste.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(96)))), ((int)(((byte)(79)))));
            this.BtnPersonalliste.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnPersonalliste.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(164)))), ((int)(((byte)(135)))));
            this.BtnPersonalliste.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(61)))));
            this.BtnPersonalliste.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(122)))), ((int)(((byte)(97)))));
            this.BtnPersonalliste.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnPersonalliste.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.BtnPersonalliste.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.BtnPersonalliste.Location = new System.Drawing.Point(16, 151);
            this.BtnPersonalliste.Name = "BtnPersonalliste";
            this.BtnPersonalliste.Padding = new System.Windows.Forms.Padding(12, 0, 4, 0);
            this.BtnPersonalliste.Size = new System.Drawing.Size(298, 54);
            this.BtnPersonalliste.TabIndex = 12;
            this.BtnPersonalliste.Text = "♙  Personalliste";
            this.BtnPersonalliste.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnPersonalliste.UseVisualStyleBackColor = false;
            this.BtnPersonalliste.Click += new System.EventHandler(this.BtnPersonalliste_Click);
            // 
            // PictureBoxBestellung
            // 
            this.PictureBoxBestellung.BackColor = System.Drawing.Color.Transparent;
            this.PictureBoxBestellung.Location = new System.Drawing.Point(275, 98);
            this.PictureBoxBestellung.Name = "PictureBoxBestellung";
            this.PictureBoxBestellung.Size = new System.Drawing.Size(25, 25);
            this.PictureBoxBestellung.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PictureBoxBestellung.TabIndex = 16;
            this.PictureBoxBestellung.TabStop = false;
            this.PictureBoxBestellung.Visible = false;
            // 
            // process1
            // 
            this.process1.StartInfo.Domain = "";
            this.process1.StartInfo.LoadUserProfile = false;
            this.process1.StartInfo.Password = null;
            this.process1.StartInfo.StandardErrorEncoding = null;
            this.process1.StartInfo.StandardOutputEncoding = null;
            this.process1.StartInfo.UserName = "";
            this.process1.SynchronizingObject = this;
            // 
            // TimerCpu
            // 
            this.TimerCpu.Interval = 1000;
            this.TimerCpu.Tick += new System.EventHandler(this.TimerCpu_Tick);
            // 
            // TimerRam
            // 
            this.TimerRam.Interval = 1000;
            this.TimerRam.Tick += new System.EventHandler(this.TimerRam_Tick);
            // 
            // LblRam
            // 
            this.LblRam.BackColor = System.Drawing.Color.Transparent;
            this.LblRam.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.LblRam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(231)))), ((int)(((byte)(151)))));
            this.LblRam.Location = new System.Drawing.Point(2, 4);
            this.LblRam.Name = "LblRam";
            this.LblRam.Size = new System.Drawing.Size(172, 38);
            this.LblRam.TabIndex = 0;
            this.LblRam.Text = "RAM: — %";
            this.LblRam.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LblCpu
            // 
            this.LblCpu.BackColor = System.Drawing.Color.Transparent;
            this.LblCpu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.LblCpu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(231)))), ((int)(((byte)(151)))));
            this.LblCpu.Location = new System.Drawing.Point(2, 4);
            this.LblCpu.Name = "LblCpu";
            this.LblCpu.Size = new System.Drawing.Size(172, 38);
            this.LblCpu.TabIndex = 0;
            this.LblCpu.Text = "CPU: — %";
            this.LblCpu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // splitter1
            // 
            this.splitter1.Location = new System.Drawing.Point(0, 0);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(3, 3);
            this.splitter1.TabIndex = 0;
            this.splitter1.TabStop = false;
            this.splitter1.Visible = false;
            // 
            // chartPerformance
            // 
            this.chartPerformance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.chartPerformance.BorderlineColor = System.Drawing.Color.Transparent;
            chartArea1.AxisX.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 6F);
            chartArea1.AxisX.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(208)))), ((int)(((byte)(178)))));
            chartArea1.AxisX.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(118)))), ((int)(((byte)(90)))));
            chartArea1.AxisX.MajorGrid.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(95)))), ((int)(((byte)(70)))));
            chartArea1.AxisY.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 6F);
            chartArea1.AxisY.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(208)))), ((int)(((byte)(178)))));
            chartArea1.AxisY.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(118)))), ((int)(((byte)(90)))));
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(95)))), ((int)(((byte)(70)))));
            chartArea1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            chartArea1.Name = "ChartArea1";
            this.chartPerformance.ChartAreas.Add(chartArea1);
            legend1.Enabled = false;
            legend1.Name = "Legend1";
            this.chartPerformance.Legends.Add(legend1);
            this.chartPerformance.Location = new System.Drawing.Point(5, 2);
            this.chartPerformance.Name = "chartPerformance";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartPerformance.Series.Add(series1);
            this.chartPerformance.Size = new System.Drawing.Size(284, 44);
            this.chartPerformance.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 0;
            this.label1.Visible = false;
            // 
            // BtnEingabeRingSpannzange
            // 
            this.BtnEingabeRingSpannzange.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(96)))), ((int)(((byte)(79)))));
            this.BtnEingabeRingSpannzange.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnEingabeRingSpannzange.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(164)))), ((int)(((byte)(135)))));
            this.BtnEingabeRingSpannzange.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(61)))));
            this.BtnEingabeRingSpannzange.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(122)))), ((int)(((byte)(97)))));
            this.BtnEingabeRingSpannzange.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnEingabeRingSpannzange.Font = new System.Drawing.Font("Segoe UI", 9.6F, System.Drawing.FontStyle.Bold);
            this.BtnEingabeRingSpannzange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.BtnEingabeRingSpannzange.Location = new System.Drawing.Point(16, 283);
            this.BtnEingabeRingSpannzange.Name = "BtnEingabeRingSpannzange";
            this.BtnEingabeRingSpannzange.Padding = new System.Windows.Forms.Padding(12, 0, 4, 0);
            this.BtnEingabeRingSpannzange.Size = new System.Drawing.Size(298, 68);
            this.BtnEingabeRingSpannzange.TabIndex = 14;
            this.BtnEingabeRingSpannzange.Text = "⚒  Neuer Ring/Spannzange\nZuordnung Boxen/Artikel";
            this.BtnEingabeRingSpannzange.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnEingabeRingSpannzange.UseVisualStyleBackColor = false;
            this.BtnEingabeRingSpannzange.Click += new System.EventHandler(this.BtnEingabeRingSpannzange_Click);
            // 
            // lblOberflaechenGestern
            // 
            this.lblOberflaechenGestern.BackColor = System.Drawing.Color.Transparent;
            this.lblOberflaechenGestern.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblOberflaechenGestern.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(231)))), ((int)(((byte)(151)))));
            this.lblOberflaechenGestern.Location = new System.Drawing.Point(184, 63);
            this.lblOberflaechenGestern.Name = "lblOberflaechenGestern";
            this.lblOberflaechenGestern.Size = new System.Drawing.Size(185, 27);
            this.lblOberflaechenGestern.TabIndex = 5;
            this.lblOberflaechenGestern.Text = "0 Stk.";
            this.lblOberflaechenGestern.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblOberflaechenHeute
            // 
            this.lblOberflaechenHeute.BackColor = System.Drawing.Color.Transparent;
            this.lblOberflaechenHeute.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblOberflaechenHeute.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(231)))), ((int)(((byte)(151)))));
            this.lblOberflaechenHeute.Location = new System.Drawing.Point(184, 30);
            this.lblOberflaechenHeute.Name = "lblOberflaechenHeute";
            this.lblOberflaechenHeute.Size = new System.Drawing.Size(185, 27);
            this.lblOberflaechenHeute.TabIndex = 4;
            this.lblOberflaechenHeute.Text = "0 Stk.";
            this.lblOberflaechenHeute.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.TabIndex = 0;
            this.label3.Visible = false;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.TabIndex = 0;
            this.label2.Visible = false;
            // 
            // TimerOberflaechenHeute
            // 
            this.TimerOberflaechenHeute.Interval = 30000;
            this.TimerOberflaechenHeute.Tick += new System.EventHandler(this.TimerOberflaechenHeute_Tick);
            // 
            // BtngesamtOberflaechen
            // 
            this.BtngesamtOberflaechen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(81)))), ((int)(((byte)(75)))), ((int)(((byte)(28)))));
            this.BtngesamtOberflaechen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtngesamtOberflaechen.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(201)))), ((int)(((byte)(63)))));
            this.BtngesamtOberflaechen.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(59)))), ((int)(((byte)(25)))));
            this.BtngesamtOberflaechen.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(32)))));
            this.BtngesamtOberflaechen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtngesamtOberflaechen.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.BtngesamtOberflaechen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(236)))), ((int)(((byte)(135)))));
            this.BtngesamtOberflaechen.Location = new System.Drawing.Point(16, 441);
            this.BtngesamtOberflaechen.Name = "BtngesamtOberflaechen";
            this.BtngesamtOberflaechen.Padding = new System.Windows.Forms.Padding(12, 0, 4, 0);
            this.BtngesamtOberflaechen.Size = new System.Drawing.Size(387, 34);
            this.BtngesamtOberflaechen.TabIndex = 16;
            this.BtngesamtOberflaechen.Text = "◉  Ansicht Oberflächen";
            this.BtngesamtOberflaechen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtngesamtOberflaechen.UseVisualStyleBackColor = false;
            this.BtngesamtOberflaechen.Click += new System.EventHandler(this.BtngesamtOberflaechen_Click);
            // 
            // BtnGlasWaschDaten
            // 
            this.BtnGlasWaschDaten.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(96)))), ((int)(((byte)(79)))));
            this.BtnGlasWaschDaten.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnGlasWaschDaten.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(164)))), ((int)(((byte)(135)))));
            this.BtnGlasWaschDaten.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(61)))));
            this.BtnGlasWaschDaten.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(122)))), ((int)(((byte)(97)))));
            this.BtnGlasWaschDaten.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnGlasWaschDaten.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.BtnGlasWaschDaten.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.BtnGlasWaschDaten.Location = new System.Drawing.Point(16, 151);
            this.BtnGlasWaschDaten.Name = "BtnGlasWaschDaten";
            this.BtnGlasWaschDaten.Padding = new System.Windows.Forms.Padding(12, 0, 4, 0);
            this.BtnGlasWaschDaten.Size = new System.Drawing.Size(298, 54);
            this.BtnGlasWaschDaten.TabIndex = 7;
            this.BtnGlasWaschDaten.Text = "◇  Glas / Waschdaten";
            this.BtnGlasWaschDaten.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnGlasWaschDaten.UseVisualStyleBackColor = false;
            this.BtnGlasWaschDaten.Click += new System.EventHandler(this.BtnGlasWaschDaten_Click);
            // 
            // BtnVerwaltung
            // 
            this.BtnVerwaltung.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(79)))));
            this.BtnVerwaltung.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnVerwaltung.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(231)))), ((int)(((byte)(151)))));
            this.BtnVerwaltung.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(79)))));
            this.BtnVerwaltung.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(160)))), ((int)(((byte)(97)))));
            this.BtnVerwaltung.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnVerwaltung.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.BtnVerwaltung.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.BtnVerwaltung.Location = new System.Drawing.Point(16, 85);
            this.BtnVerwaltung.Name = "BtnVerwaltung";
            this.BtnVerwaltung.Padding = new System.Windows.Forms.Padding(12, 0, 4, 0);
            this.BtnVerwaltung.Size = new System.Drawing.Size(298, 54);
            this.BtnVerwaltung.TabIndex = 1;
            this.BtnVerwaltung.Text = "▤  Auftragsverwaltung";
            this.BtnVerwaltung.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnVerwaltung.UseVisualStyleBackColor = false;
            this.BtnVerwaltung.Click += new System.EventHandler(this.BtnVerwaltung_Click);
            // 
            // lblOberflaechenGesamt
            // 
            this.lblOberflaechenGesamt.BackColor = System.Drawing.Color.Transparent;
            this.lblOberflaechenGesamt.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblOberflaechenGesamt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(231)))), ((int)(((byte)(151)))));
            this.lblOberflaechenGesamt.Location = new System.Drawing.Point(184, 96);
            this.lblOberflaechenGesamt.Name = "lblOberflaechenGesamt";
            this.lblOberflaechenGesamt.Size = new System.Drawing.Size(185, 27);
            this.lblOberflaechenGesamt.TabIndex = 6;
            this.lblOberflaechenGesamt.Text = "0 Stk.";
            this.lblOberflaechenGesamt.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(0, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 23);
            this.label4.TabIndex = 0;
            this.label4.Visible = false;
            // 
            // lblAngemeldet
            // 
            this.lblAngemeldet.BackColor = System.Drawing.Color.Transparent;
            this.lblAngemeldet.Font = new System.Drawing.Font("Segoe UI", 9.8F);
            this.lblAngemeldet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.lblAngemeldet.Location = new System.Drawing.Point(11, 20);
            this.lblAngemeldet.Name = "lblAngemeldet";
            this.lblAngemeldet.Size = new System.Drawing.Size(242, 24);
            this.lblAngemeldet.TabIndex = 1;
            this.lblAngemeldet.Text = "Angemeldet: —";
            this.lblAngemeldet.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnProduktionsauswertung
            // 
            this.btnProduktionsauswertung.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(96)))), ((int)(((byte)(79)))));
            this.btnProduktionsauswertung.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProduktionsauswertung.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(164)))), ((int)(((byte)(135)))));
            this.btnProduktionsauswertung.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(61)))));
            this.btnProduktionsauswertung.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(122)))), ((int)(((byte)(97)))));
            this.btnProduktionsauswertung.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProduktionsauswertung.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnProduktionsauswertung.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.btnProduktionsauswertung.Location = new System.Drawing.Point(249, 482);
            this.btnProduktionsauswertung.Name = "btnProduktionsauswertung";
            this.btnProduktionsauswertung.Padding = new System.Windows.Forms.Padding(12, 0, 4, 0);
            this.btnProduktionsauswertung.Size = new System.Drawing.Size(67, 54);
            this.btnProduktionsauswertung.TabIndex = 10;
            this.btnProduktionsauswertung.Text = "▤  Produktionsauswertung Alt";
            this.btnProduktionsauswertung.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProduktionsauswertung.UseVisualStyleBackColor = false;
            this.btnProduktionsauswertung.Visible = false;
            this.btnProduktionsauswertung.Click += new System.EventHandler(this.btnProduktionsauswertung_Click);
            // 
            // BtnArtikelAendern
            // 
            this.BtnArtikelAendern.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(96)))), ((int)(((byte)(79)))));
            this.BtnArtikelAendern.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnArtikelAendern.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(164)))), ((int)(((byte)(135)))));
            this.BtnArtikelAendern.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(61)))));
            this.BtnArtikelAendern.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(122)))), ((int)(((byte)(97)))));
            this.BtnArtikelAendern.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnArtikelAendern.Font = new System.Drawing.Font("Segoe UI", 9.2F, System.Drawing.FontStyle.Bold);
            this.BtnArtikelAendern.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.BtnArtikelAendern.Location = new System.Drawing.Point(172, 150);
            this.BtnArtikelAendern.Name = "BtnArtikelAendern";
            this.BtnArtikelAendern.Padding = new System.Windows.Forms.Padding(12, 0, 4, 0);
            this.BtnArtikelAendern.Size = new System.Drawing.Size(142, 64);
            this.BtnArtikelAendern.TabIndex = 3;
            this.BtnArtikelAendern.Text = "✎  Artikel ändern";
            this.BtnArtikelAendern.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnArtikelAendern.UseVisualStyleBackColor = false;
            this.BtnArtikelAendern.Click += new System.EventHandler(this.BtnArtikelAendern_Click);
            // 
            // BtnRFIDAnischtWaschen
            // 
            this.BtnRFIDAnischtWaschen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(96)))), ((int)(((byte)(79)))));
            this.BtnRFIDAnischtWaschen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnRFIDAnischtWaschen.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(164)))), ((int)(((byte)(135)))));
            this.BtnRFIDAnischtWaschen.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(61)))));
            this.BtnRFIDAnischtWaschen.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(122)))), ((int)(((byte)(97)))));
            this.BtnRFIDAnischtWaschen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnRFIDAnischtWaschen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.BtnRFIDAnischtWaschen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.BtnRFIDAnischtWaschen.Location = new System.Drawing.Point(16, 227);
            this.BtnRFIDAnischtWaschen.Name = "BtnRFIDAnischtWaschen";
            this.BtnRFIDAnischtWaschen.Padding = new System.Windows.Forms.Padding(12, 0, 4, 0);
            this.BtnRFIDAnischtWaschen.Size = new System.Drawing.Size(298, 57);
            this.BtnRFIDAnischtWaschen.TabIndex = 4;
            this.BtnRFIDAnischtWaschen.Text = "◇  RFID Waschanlagen";
            this.BtnRFIDAnischtWaschen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnRFIDAnischtWaschen.UseVisualStyleBackColor = false;
            this.BtnRFIDAnischtWaschen.Click += new System.EventHandler(this.BtnRFIDAnischtWaschen_Click);
            // 
            // btnDatenExportTabellen
            // 
            this.btnDatenExportTabellen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(96)))), ((int)(((byte)(79)))));
            this.btnDatenExportTabellen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDatenExportTabellen.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(164)))), ((int)(((byte)(135)))));
            this.btnDatenExportTabellen.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(61)))));
            this.btnDatenExportTabellen.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(122)))), ((int)(((byte)(97)))));
            this.btnDatenExportTabellen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDatenExportTabellen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDatenExportTabellen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.btnDatenExportTabellen.Location = new System.Drawing.Point(16, 490);
            this.btnDatenExportTabellen.Name = "btnDatenExportTabellen";
            this.btnDatenExportTabellen.Padding = new System.Windows.Forms.Padding(12, 0, 4, 0);
            this.btnDatenExportTabellen.Size = new System.Drawing.Size(298, 56);
            this.btnDatenExportTabellen.TabIndex = 15;
            this.btnDatenExportTabellen.Text = "↥  Datenexporte";
            this.btnDatenExportTabellen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDatenExportTabellen.UseVisualStyleBackColor = false;
            this.btnDatenExportTabellen.Click += new System.EventHandler(this.btnDatenExportTabellen_Click);
            // 
            // btnProduktionGestern
            // 
            this.btnProduktionGestern.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(96)))), ((int)(((byte)(79)))));
            this.btnProduktionGestern.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProduktionGestern.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(164)))), ((int)(((byte)(135)))));
            this.btnProduktionGestern.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(61)))));
            this.btnProduktionGestern.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(122)))), ((int)(((byte)(97)))));
            this.btnProduktionGestern.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProduktionGestern.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnProduktionGestern.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.btnProduktionGestern.Location = new System.Drawing.Point(18, 426);
            this.btnProduktionGestern.Name = "btnProduktionGestern";
            this.btnProduktionGestern.Padding = new System.Windows.Forms.Padding(12, 0, 4, 0);
            this.btnProduktionGestern.Size = new System.Drawing.Size(298, 54);
            this.btnProduktionGestern.TabIndex = 9;
            this.btnProduktionGestern.Text = "◷  Anlagenauswertung  ·  Einzelner Tag";
            this.btnProduktionGestern.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProduktionGestern.UseVisualStyleBackColor = false;
            this.btnProduktionGestern.Click += new System.EventHandler(this.btnProduktionGestern_Click);
            // 
            // btnProduktionsTrend
            // 
            this.btnProduktionsTrend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(96)))), ((int)(((byte)(79)))));
            this.btnProduktionsTrend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProduktionsTrend.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(164)))), ((int)(((byte)(135)))));
            this.btnProduktionsTrend.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(61)))));
            this.btnProduktionsTrend.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(122)))), ((int)(((byte)(97)))));
            this.btnProduktionsTrend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProduktionsTrend.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnProduktionsTrend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.btnProduktionsTrend.Location = new System.Drawing.Point(18, 366);
            this.btnProduktionsTrend.Name = "btnProduktionsTrend";
            this.btnProduktionsTrend.Padding = new System.Windows.Forms.Padding(12, 0, 4, 0);
            this.btnProduktionsTrend.Size = new System.Drawing.Size(298, 54);
            this.btnProduktionsTrend.TabIndex = 8;
            this.btnProduktionsTrend.Text = "▥  Anlagenauswertung  ·  Zeitraum";
            this.btnProduktionsTrend.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProduktionsTrend.UseVisualStyleBackColor = false;
            this.btnProduktionsTrend.Click += new System.EventHandler(this.btnProduktionsTrend_Click);
            // 
            // BtnRingSegmentVerwaltung
            // 
            this.BtnRingSegmentVerwaltung.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(96)))), ((int)(((byte)(79)))));
            this.BtnRingSegmentVerwaltung.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnRingSegmentVerwaltung.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(164)))), ((int)(((byte)(135)))));
            this.BtnRingSegmentVerwaltung.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(61)))));
            this.BtnRingSegmentVerwaltung.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(122)))), ((int)(((byte)(97)))));
            this.BtnRingSegmentVerwaltung.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnRingSegmentVerwaltung.Font = new System.Drawing.Font("Segoe UI", 9.7F, System.Drawing.FontStyle.Bold);
            this.BtnRingSegmentVerwaltung.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.BtnRingSegmentVerwaltung.Location = new System.Drawing.Point(16, 217);
            this.BtnRingSegmentVerwaltung.Name = "BtnRingSegmentVerwaltung";
            this.BtnRingSegmentVerwaltung.Padding = new System.Windows.Forms.Padding(12, 0, 4, 0);
            this.BtnRingSegmentVerwaltung.Size = new System.Drawing.Size(298, 54);
            this.BtnRingSegmentVerwaltung.TabIndex = 13;
            this.BtnRingSegmentVerwaltung.Text = "◎  Ring- / Segmentverwaltung";
            this.BtnRingSegmentVerwaltung.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnRingSegmentVerwaltung.UseVisualStyleBackColor = false;
            this.BtnRingSegmentVerwaltung.Click += new System.EventHandler(this.BtnRingSegmentVerwaltung_Click);
            // 
            // industrialSurface
            // 
            this.industrialSurface.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(55)))), ((int)(((byte)(46)))));
            this.industrialSurface.Controls.Add(this.industrialCardProduction);
            this.industrialSurface.Controls.Add(this.industrialCardQuality);
            this.industrialSurface.Controls.Add(this.industrialCardDepartment);
            this.industrialSurface.Controls.Add(this.industrialCardRight);
            this.industrialSurface.Controls.Add(this.industrialFooter);
            this.industrialSurface.Controls.Add(this.industrialHeader);
            this.industrialSurface.Location = new System.Drawing.Point(0, 0);
            this.industrialSurface.Name = "industrialSurface";
            this.industrialSurface.Size = new System.Drawing.Size(1484, 791);
            this.industrialSurface.TabIndex = 0;
            // 
            // industrialCardProduction
            // 
            this.industrialCardProduction.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.industrialCardProduction.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.industrialCardProduction.Controls.Add(this.industrialTitleProduction);
            this.industrialCardProduction.Controls.Add(this.BtnVerwaltung);
            this.industrialCardProduction.Controls.Add(this.BtnSerienartikelPrototyp);
            this.industrialCardProduction.Controls.Add(this.BtnArtikelAendern);
            this.industrialCardProduction.Controls.Add(this.BtnRFIDAnischtWaschen);
            this.industrialCardProduction.Controls.Add(this.lblIndustrialProductionGroup);
            this.industrialCardProduction.Controls.Add(this.BtnPrototypenAuftragErstellen);
            this.industrialCardProduction.Location = new System.Drawing.Point(14, 189);
            this.industrialCardProduction.Name = "industrialCardProduction";
            this.industrialCardProduction.Size = new System.Drawing.Size(332, 563);
            this.industrialCardProduction.TabIndex = 0;
            // 
            // industrialTitleProduction
            // 
            this.industrialTitleProduction.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(102)))), ((int)(((byte)(69)))));
            this.industrialTitleProduction.Controls.Add(this.lblIndustrialHeadingProduction);
            this.industrialTitleProduction.Location = new System.Drawing.Point(0, 0);
            this.industrialTitleProduction.Name = "industrialTitleProduction";
            this.industrialTitleProduction.Size = new System.Drawing.Size(332, 65);
            this.industrialTitleProduction.TabIndex = 0;
            // 
            // lblIndustrialHeadingProduction
            // 
            this.lblIndustrialHeadingProduction.BackColor = System.Drawing.Color.Transparent;
            this.lblIndustrialHeadingProduction.Font = new System.Drawing.Font("Segoe UI", 13.3F, System.Drawing.FontStyle.Bold);
            this.lblIndustrialHeadingProduction.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.lblIndustrialHeadingProduction.Location = new System.Drawing.Point(17, 3);
            this.lblIndustrialHeadingProduction.Name = "lblIndustrialHeadingProduction";
            this.lblIndustrialHeadingProduction.Size = new System.Drawing.Size(305, 57);
            this.lblIndustrialHeadingProduction.TabIndex = 0;
            this.lblIndustrialHeadingProduction.Text = "⚙   01  /  PRODUKTION";
            this.lblIndustrialHeadingProduction.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblIndustrialProductionGroup
            // 
            this.lblIndustrialProductionGroup.BackColor = System.Drawing.Color.Transparent;
            this.lblIndustrialProductionGroup.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblIndustrialProductionGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(208)))), ((int)(((byte)(178)))));
            this.lblIndustrialProductionGroup.Location = new System.Drawing.Point(14, 457);
            this.lblIndustrialProductionGroup.Name = "lblIndustrialProductionGroup";
            this.lblIndustrialProductionGroup.Size = new System.Drawing.Size(300, 23);
            this.lblIndustrialProductionGroup.TabIndex = 5;
            this.lblIndustrialProductionGroup.Text = "PROTOTYPEN";
            this.lblIndustrialProductionGroup.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // industrialCardQuality
            // 
            this.industrialCardQuality.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.industrialCardQuality.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.industrialCardQuality.Controls.Add(this.btnProductionCockpit);
            this.industrialCardQuality.Controls.Add(this.industrialTitleQuality);
            this.industrialCardQuality.Controls.Add(this.BtnFarbwerte);
            this.industrialCardQuality.Controls.Add(this.BtnGlasWaschDaten);
            this.industrialCardQuality.Controls.Add(this.lblIndustrialQualityGroup);
            this.industrialCardQuality.Controls.Add(this.btnProduktionsTrend);
            this.industrialCardQuality.Controls.Add(this.btnProduktionGestern);
            this.industrialCardQuality.Controls.Add(this.btnProduktionsauswertung);
            this.industrialCardQuality.Location = new System.Drawing.Point(359, 189);
            this.industrialCardQuality.Name = "industrialCardQuality";
            this.industrialCardQuality.Size = new System.Drawing.Size(332, 563);
            this.industrialCardQuality.TabIndex = 1;
            this.industrialCardQuality.Paint += new System.Windows.Forms.PaintEventHandler(this.IndustrialCardQuality_Paint);
            // 
            // btnProductionCockpit
            // 
            this.btnProductionCockpit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(96)))), ((int)(((byte)(79)))));
            this.btnProductionCockpit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProductionCockpit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(164)))), ((int)(((byte)(135)))));
            this.btnProductionCockpit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(61)))));
            this.btnProductionCockpit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(122)))), ((int)(((byte)(97)))));
            this.btnProductionCockpit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProductionCockpit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnProductionCockpit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.btnProductionCockpit.Location = new System.Drawing.Point(18, 492);
            this.btnProductionCockpit.Name = "btnProductionCockpit";
            this.btnProductionCockpit.Padding = new System.Windows.Forms.Padding(12, 0, 4, 0);
            this.btnProductionCockpit.Size = new System.Drawing.Size(298, 54);
            this.btnProductionCockpit.TabIndex = 11;
            this.btnProductionCockpit.Text = "▥  Produktion\r\n";
            this.btnProductionCockpit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProductionCockpit.UseVisualStyleBackColor = false;
            this.btnProductionCockpit.Click += new System.EventHandler(this.btnProductionCockpit_Click);
            // 
            // industrialTitleQuality
            // 
            this.industrialTitleQuality.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(102)))), ((int)(((byte)(69)))));
            this.industrialTitleQuality.Controls.Add(this.lblIndustrialHeadingQuality);
            this.industrialTitleQuality.Location = new System.Drawing.Point(0, 0);
            this.industrialTitleQuality.Name = "industrialTitleQuality";
            this.industrialTitleQuality.Size = new System.Drawing.Size(332, 65);
            this.industrialTitleQuality.TabIndex = 0;
            // 
            // lblIndustrialHeadingQuality
            // 
            this.lblIndustrialHeadingQuality.BackColor = System.Drawing.Color.Transparent;
            this.lblIndustrialHeadingQuality.Font = new System.Drawing.Font("Segoe UI", 13.3F, System.Drawing.FontStyle.Bold);
            this.lblIndustrialHeadingQuality.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.lblIndustrialHeadingQuality.Location = new System.Drawing.Point(17, 3);
            this.lblIndustrialHeadingQuality.Name = "lblIndustrialHeadingQuality";
            this.lblIndustrialHeadingQuality.Size = new System.Drawing.Size(305, 57);
            this.lblIndustrialHeadingQuality.TabIndex = 0;
            this.lblIndustrialHeadingQuality.Text = "▥   02  /  QUALITÄT";
            this.lblIndustrialHeadingQuality.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblIndustrialQualityGroup
            // 
            this.lblIndustrialQualityGroup.BackColor = System.Drawing.Color.Transparent;
            this.lblIndustrialQualityGroup.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblIndustrialQualityGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(208)))), ((int)(((byte)(178)))));
            this.lblIndustrialQualityGroup.Location = new System.Drawing.Point(15, 331);
            this.lblIndustrialQualityGroup.Name = "lblIndustrialQualityGroup";
            this.lblIndustrialQualityGroup.Size = new System.Drawing.Size(300, 20);
            this.lblIndustrialQualityGroup.TabIndex = 8;
            this.lblIndustrialQualityGroup.Text = "ANLAGEN- UND PRODUKTIONSANALYSE";
            this.lblIndustrialQualityGroup.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // industrialCardDepartment
            // 
            this.industrialCardDepartment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(62)))), ((int)(((byte)(51)))));
            this.industrialCardDepartment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.industrialCardDepartment.Controls.Add(this.industrialTitleDepartment);
            this.industrialCardDepartment.Controls.Add(this.BtnMateriallager);
            this.industrialCardDepartment.Controls.Add(this.BtnPersonalliste);
            this.industrialCardDepartment.Controls.Add(this.BtnRingSegmentVerwaltung);
            this.industrialCardDepartment.Controls.Add(this.BtnEingabeRingSpannzange);
            this.industrialCardDepartment.Controls.Add(this.lblIndustrialDepartmentGroup);
            this.industrialCardDepartment.Controls.Add(this.btnDatenExportTabellen);
            this.industrialCardDepartment.Controls.Add(this.PictureBoxBestellung);
            this.industrialCardDepartment.Location = new System.Drawing.Point(704, 189);
            this.industrialCardDepartment.Name = "industrialCardDepartment";
            this.industrialCardDepartment.Size = new System.Drawing.Size(332, 563);
            this.industrialCardDepartment.TabIndex = 2;
            // 
            // industrialTitleDepartment
            // 
            this.industrialTitleDepartment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(102)))), ((int)(((byte)(69)))));
            this.industrialTitleDepartment.Controls.Add(this.lblIndustrialHeadingDepartment);
            this.industrialTitleDepartment.Location = new System.Drawing.Point(0, 0);
            this.industrialTitleDepartment.Name = "industrialTitleDepartment";
            this.industrialTitleDepartment.Size = new System.Drawing.Size(332, 65);
            this.industrialTitleDepartment.TabIndex = 0;
            // 
            // lblIndustrialHeadingDepartment
            // 
            this.lblIndustrialHeadingDepartment.BackColor = System.Drawing.Color.Transparent;
            this.lblIndustrialHeadingDepartment.Font = new System.Drawing.Font("Segoe UI", 13.3F, System.Drawing.FontStyle.Bold);
            this.lblIndustrialHeadingDepartment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.lblIndustrialHeadingDepartment.Location = new System.Drawing.Point(17, 3);
            this.lblIndustrialHeadingDepartment.Name = "lblIndustrialHeadingDepartment";
            this.lblIndustrialHeadingDepartment.Size = new System.Drawing.Size(305, 57);
            this.lblIndustrialHeadingDepartment.TabIndex = 0;
            this.lblIndustrialHeadingDepartment.Text = "▦   03  /  ABTEILUNG";
            this.lblIndustrialHeadingDepartment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblIndustrialDepartmentGroup
            // 
            this.lblIndustrialDepartmentGroup.BackColor = System.Drawing.Color.Transparent;
            this.lblIndustrialDepartmentGroup.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblIndustrialDepartmentGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(208)))), ((int)(((byte)(178)))));
            this.lblIndustrialDepartmentGroup.Location = new System.Drawing.Point(13, 457);
            this.lblIndustrialDepartmentGroup.Name = "lblIndustrialDepartmentGroup";
            this.lblIndustrialDepartmentGroup.Size = new System.Drawing.Size(300, 20);
            this.lblIndustrialDepartmentGroup.TabIndex = 15;
            this.lblIndustrialDepartmentGroup.Text = "DATENVERWALTUNG";
            this.lblIndustrialDepartmentGroup.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // industrialCardRight
            // 
            this.industrialCardRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(65)))), ((int)(((byte)(53)))));
            this.industrialCardRight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.industrialCardRight.Controls.Add(this.industrialTitleRight);
            this.industrialCardRight.Controls.Add(this.lblIndustrialDocsCaption);
            this.industrialCardRight.Controls.Add(this.ListBoxDocuments);
            this.industrialCardRight.Controls.Add(this.industrialStats);
            this.industrialCardRight.Controls.Add(this.BtngesamtOberflaechen);
            this.industrialCardRight.Controls.Add(this.BtnHomepage);
            this.industrialCardRight.Controls.Add(this.BtnLupe);
            this.industrialCardRight.Controls.Add(this.BtnInformation);
            this.industrialCardRight.Location = new System.Drawing.Point(1049, 189);
            this.industrialCardRight.Name = "industrialCardRight";
            this.industrialCardRight.Size = new System.Drawing.Size(421, 563);
            this.industrialCardRight.TabIndex = 3;
            // 
            // industrialTitleRight
            // 
            this.industrialTitleRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(102)))), ((int)(((byte)(69)))));
            this.industrialTitleRight.Controls.Add(this.lblIndustrialHeadingRight);
            this.industrialTitleRight.Location = new System.Drawing.Point(0, 0);
            this.industrialTitleRight.Name = "industrialTitleRight";
            this.industrialTitleRight.Size = new System.Drawing.Size(421, 65);
            this.industrialTitleRight.TabIndex = 0;
            // 
            // lblIndustrialHeadingRight
            // 
            this.lblIndustrialHeadingRight.BackColor = System.Drawing.Color.Transparent;
            this.lblIndustrialHeadingRight.Font = new System.Drawing.Font("Segoe UI", 12.8F, System.Drawing.FontStyle.Bold);
            this.lblIndustrialHeadingRight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.lblIndustrialHeadingRight.Location = new System.Drawing.Point(17, 3);
            this.lblIndustrialHeadingRight.Name = "lblIndustrialHeadingRight";
            this.lblIndustrialHeadingRight.Size = new System.Drawing.Size(394, 57);
            this.lblIndustrialHeadingRight.TabIndex = 0;
            this.lblIndustrialHeadingRight.Text = "▤   04  /  DOKUMENTE & STATUS";
            this.lblIndustrialHeadingRight.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblIndustrialDocsCaption
            // 
            this.lblIndustrialDocsCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblIndustrialDocsCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblIndustrialDocsCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(208)))), ((int)(((byte)(178)))));
            this.lblIndustrialDocsCaption.Location = new System.Drawing.Point(16, 69);
            this.lblIndustrialDocsCaption.Name = "lblIndustrialDocsCaption";
            this.lblIndustrialDocsCaption.Size = new System.Drawing.Size(385, 20);
            this.lblIndustrialDocsCaption.TabIndex = 1;
            this.lblIndustrialDocsCaption.Text = "Doppelklick öffnet Dokument oder Ordner";
            this.lblIndustrialDocsCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // industrialStats
            // 
            this.industrialStats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(77)))), ((int)(((byte)(56)))));
            this.industrialStats.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.industrialStats.Controls.Add(this.lblIndustrialStatsCaption);
            this.industrialStats.Controls.Add(this.lblIndustrialStatsHeute);
            this.industrialStats.Controls.Add(this.lblIndustrialStatsGestern);
            this.industrialStats.Controls.Add(this.lblIndustrialStatsGesamt);
            this.industrialStats.Controls.Add(this.lblOberflaechenHeute);
            this.industrialStats.Controls.Add(this.lblOberflaechenGestern);
            this.industrialStats.Controls.Add(this.lblOberflaechenGesamt);
            this.industrialStats.Location = new System.Drawing.Point(16, 284);
            this.industrialStats.Name = "industrialStats";
            this.industrialStats.Size = new System.Drawing.Size(387, 144);
            this.industrialStats.TabIndex = 3;
            // 
            // lblIndustrialStatsCaption
            // 
            this.lblIndustrialStatsCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblIndustrialStatsCaption.Font = new System.Drawing.Font("Segoe UI", 8.8F, System.Drawing.FontStyle.Bold);
            this.lblIndustrialStatsCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(231)))), ((int)(((byte)(151)))));
            this.lblIndustrialStatsCaption.Location = new System.Drawing.Point(13, 4);
            this.lblIndustrialStatsCaption.Name = "lblIndustrialStatsCaption";
            this.lblIndustrialStatsCaption.Size = new System.Drawing.Size(350, 21);
            this.lblIndustrialStatsCaption.TabIndex = 0;
            this.lblIndustrialStatsCaption.Text = "OBERFLÄCHEN  ·  PRODUKTION";
            this.lblIndustrialStatsCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblIndustrialStatsHeute
            // 
            this.lblIndustrialStatsHeute.BackColor = System.Drawing.Color.Transparent;
            this.lblIndustrialStatsHeute.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblIndustrialStatsHeute.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.lblIndustrialStatsHeute.Location = new System.Drawing.Point(13, 31);
            this.lblIndustrialStatsHeute.Name = "lblIndustrialStatsHeute";
            this.lblIndustrialStatsHeute.Size = new System.Drawing.Size(188, 25);
            this.lblIndustrialStatsHeute.TabIndex = 1;
            this.lblIndustrialStatsHeute.Text = "Heute";
            this.lblIndustrialStatsHeute.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblIndustrialStatsGestern
            // 
            this.lblIndustrialStatsGestern.BackColor = System.Drawing.Color.Transparent;
            this.lblIndustrialStatsGestern.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblIndustrialStatsGestern.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.lblIndustrialStatsGestern.Location = new System.Drawing.Point(13, 64);
            this.lblIndustrialStatsGestern.Name = "lblIndustrialStatsGestern";
            this.lblIndustrialStatsGestern.Size = new System.Drawing.Size(188, 25);
            this.lblIndustrialStatsGestern.TabIndex = 2;
            this.lblIndustrialStatsGestern.Text = "Gestern";
            this.lblIndustrialStatsGestern.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblIndustrialStatsGesamt
            // 
            this.lblIndustrialStatsGesamt.BackColor = System.Drawing.Color.Transparent;
            this.lblIndustrialStatsGesamt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblIndustrialStatsGesamt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(250)))), ((int)(((byte)(246)))));
            this.lblIndustrialStatsGesamt.Location = new System.Drawing.Point(13, 97);
            this.lblIndustrialStatsGesamt.Name = "lblIndustrialStatsGesamt";
            this.lblIndustrialStatsGesamt.Size = new System.Drawing.Size(188, 25);
            this.lblIndustrialStatsGesamt.TabIndex = 3;
            this.lblIndustrialStatsGesamt.Text = "Gesamt ab 03/2024";
            this.lblIndustrialStatsGesamt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // industrialFooter
            // 
            this.industrialFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(42)))), ((int)(((byte)(34)))));
            this.industrialFooter.Controls.Add(this.lblIndustrialFooterLeft);
            this.industrialFooter.Controls.Add(this.lblIndustrialFooterRight);
            this.industrialFooter.Location = new System.Drawing.Point(0, 758);
            this.industrialFooter.Name = "industrialFooter";
            this.industrialFooter.Size = new System.Drawing.Size(1484, 33);
            this.industrialFooter.TabIndex = 4;
            // 
            // lblIndustrialFooterLeft
            // 
            this.lblIndustrialFooterLeft.BackColor = System.Drawing.Color.Transparent;
            this.lblIndustrialFooterLeft.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblIndustrialFooterLeft.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(231)))), ((int)(((byte)(151)))));
            this.lblIndustrialFooterLeft.Location = new System.Drawing.Point(17, 4);
            this.lblIndustrialFooterLeft.Name = "lblIndustrialFooterLeft";
            this.lblIndustrialFooterLeft.Size = new System.Drawing.Size(670, 23);
            this.lblIndustrialFooterLeft.TabIndex = 0;
            this.lblIndustrialFooterLeft.Text = "●  KST 1127  |  PRODUKTIONSVERWALTUNG";
            this.lblIndustrialFooterLeft.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblIndustrialFooterRight
            // 
            this.lblIndustrialFooterRight.BackColor = System.Drawing.Color.Transparent;
            this.lblIndustrialFooterRight.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblIndustrialFooterRight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(208)))), ((int)(((byte)(178)))));
            this.lblIndustrialFooterRight.Location = new System.Drawing.Point(910, 4);
            this.lblIndustrialFooterRight.Name = "lblIndustrialFooterRight";
            this.lblIndustrialFooterRight.Size = new System.Drawing.Size(555, 23);
            this.lblIndustrialFooterRight.TabIndex = 1;
            this.lblIndustrialFooterRight.Text = "ULTRASONIC CLEANING  /  OPTICAL COATINGS";
            this.lblIndustrialFooterRight.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // industrialHeader
            // 
            this.industrialHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(67)))), ((int)(((byte)(51)))));
            this.industrialHeader.Controls.Add(this.industrialHeaderAccent);
            this.industrialHeader.Controls.Add(this.LblUeberschrift);
            this.industrialHeader.Controls.Add(this.pictureBoxLinsenPrismen);
            this.industrialHeader.Controls.Add(this.industrialMetricDate);
            this.industrialHeader.Controls.Add(this.industrialMetricUser);
            this.industrialHeader.Controls.Add(this.industrialMetricChart);
            this.industrialHeader.Controls.Add(this.industrialMetricCpu);
            this.industrialHeader.Controls.Add(this.industrialMetricRam);
            this.industrialHeader.Controls.Add(this.lblIndustrialChartCaption);
            this.industrialHeader.Location = new System.Drawing.Point(0, 0);
            this.industrialHeader.Name = "industrialHeader";
            this.industrialHeader.Size = new System.Drawing.Size(1484, 176);
            this.industrialHeader.TabIndex = 5;
            // 
            // industrialHeaderAccent
            // 
            this.industrialHeaderAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(231)))), ((int)(((byte)(151)))));
            this.industrialHeaderAccent.Location = new System.Drawing.Point(0, 173);
            this.industrialHeaderAccent.Name = "industrialHeaderAccent";
            this.industrialHeaderAccent.Size = new System.Drawing.Size(1484, 3);
            this.industrialHeaderAccent.TabIndex = 0;
            // 
            // industrialMetricDate
            // 
            this.industrialMetricDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.industrialMetricDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.industrialMetricDate.Controls.Add(this.lblIndustrialDateCaption);
            this.industrialMetricDate.Controls.Add(this.LblUhrzeitDatum);
            this.industrialMetricDate.Location = new System.Drawing.Point(24, 118);
            this.industrialMetricDate.Name = "industrialMetricDate";
            this.industrialMetricDate.Size = new System.Drawing.Size(263, 49);
            this.industrialMetricDate.TabIndex = 4;
            // 
            // lblIndustrialDateCaption
            // 
            this.lblIndustrialDateCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblIndustrialDateCaption.Font = new System.Drawing.Font("Segoe UI", 7.3F, System.Drawing.FontStyle.Bold);
            this.lblIndustrialDateCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(208)))), ((int)(((byte)(178)))));
            this.lblIndustrialDateCaption.Location = new System.Drawing.Point(11, 2);
            this.lblIndustrialDateCaption.Name = "lblIndustrialDateCaption";
            this.lblIndustrialDateCaption.Size = new System.Drawing.Size(240, 15);
            this.lblIndustrialDateCaption.TabIndex = 0;
            this.lblIndustrialDateCaption.Text = "DATUM / UHRZEIT";
            this.lblIndustrialDateCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // industrialMetricUser
            // 
            this.industrialMetricUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.industrialMetricUser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.industrialMetricUser.Controls.Add(this.lblIndustrialUserCaption);
            this.industrialMetricUser.Controls.Add(this.lblAngemeldet);
            this.industrialMetricUser.Location = new System.Drawing.Point(298, 118);
            this.industrialMetricUser.Name = "industrialMetricUser";
            this.industrialMetricUser.Size = new System.Drawing.Size(265, 49);
            this.industrialMetricUser.TabIndex = 5;
            // 
            // lblIndustrialUserCaption
            // 
            this.lblIndustrialUserCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblIndustrialUserCaption.Font = new System.Drawing.Font("Segoe UI", 7.3F, System.Drawing.FontStyle.Bold);
            this.lblIndustrialUserCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(208)))), ((int)(((byte)(178)))));
            this.lblIndustrialUserCaption.Location = new System.Drawing.Point(11, 2);
            this.lblIndustrialUserCaption.Name = "lblIndustrialUserCaption";
            this.lblIndustrialUserCaption.Size = new System.Drawing.Size(234, 15);
            this.lblIndustrialUserCaption.TabIndex = 0;
            this.lblIndustrialUserCaption.Text = "BENUTZER";
            this.lblIndustrialUserCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // industrialMetricChart
            // 
            this.industrialMetricChart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.industrialMetricChart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.industrialMetricChart.Controls.Add(this.chartPerformance);
            this.industrialMetricChart.Location = new System.Drawing.Point(575, 118);
            this.industrialMetricChart.Name = "industrialMetricChart";
            this.industrialMetricChart.Size = new System.Drawing.Size(296, 49);
            this.industrialMetricChart.TabIndex = 6;
            // 
            // industrialMetricCpu
            // 
            this.industrialMetricCpu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.industrialMetricCpu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.industrialMetricCpu.Controls.Add(this.LblCpu);
            this.industrialMetricCpu.Location = new System.Drawing.Point(883, 118);
            this.industrialMetricCpu.Name = "industrialMetricCpu";
            this.industrialMetricCpu.Size = new System.Drawing.Size(180, 49);
            this.industrialMetricCpu.TabIndex = 7;
            // 
            // industrialMetricRam
            // 
            this.industrialMetricRam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.industrialMetricRam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.industrialMetricRam.Controls.Add(this.LblRam);
            this.industrialMetricRam.Location = new System.Drawing.Point(1075, 118);
            this.industrialMetricRam.Name = "industrialMetricRam";
            this.industrialMetricRam.Size = new System.Drawing.Size(180, 49);
            this.industrialMetricRam.TabIndex = 8;
            // 
            // lblIndustrialChartCaption
            // 
            this.lblIndustrialChartCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblIndustrialChartCaption.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblIndustrialChartCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(208)))), ((int)(((byte)(178)))));
            this.lblIndustrialChartCaption.Location = new System.Drawing.Point(584, 101);
            this.lblIndustrialChartCaption.Name = "lblIndustrialChartCaption";
            this.lblIndustrialChartCaption.Size = new System.Drawing.Size(260, 18);
            this.lblIndustrialChartCaption.TabIndex = 9;
            this.lblIndustrialChartCaption.Text = "SYSTEMLAST · CPU / RAM";
            this.lblIndustrialChartCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Form_Start
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(45)))), ((int)(((byte)(38)))));
            this.BackgroundImage = global::VerwaltungKST1127.Properties.Resources.StartHintergrund2;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1484, 791);
            this.Controls.Add(this.industrialSurface);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form_Start";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Verwaltung KSt1127 - US-Reinigen / Vergüten";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLinsenPrismen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBoxBestellung)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartPerformance)).EndInit();
            this.industrialSurface.ResumeLayout(false);
            this.industrialCardProduction.ResumeLayout(false);
            this.industrialTitleProduction.ResumeLayout(false);
            this.industrialCardQuality.ResumeLayout(false);
            this.industrialTitleQuality.ResumeLayout(false);
            this.industrialCardDepartment.ResumeLayout(false);
            this.industrialTitleDepartment.ResumeLayout(false);
            this.industrialCardRight.ResumeLayout(false);
            this.industrialTitleRight.ResumeLayout(false);
            this.industrialStats.ResumeLayout(false);
            this.industrialFooter.ResumeLayout(false);
            this.industrialHeader.ResumeLayout(false);
            this.industrialMetricDate.ResumeLayout(false);
            this.industrialMetricUser.ResumeLayout(false);
            this.industrialMetricChart.ResumeLayout(false);
            this.industrialMetricCpu.ResumeLayout(false);
            this.industrialMetricRam.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        #endregion

        // Darstellung des ORIGINALEN Hintergrundadlers als dezentes Wasserzeichen.
        // Das Paint-Ereignis gehört zu einem normalen WinForms-Panel und
        // kann deshalb auch im Visual-Studio-Designer ausgelöst werden.
        private void IndustrialCardQuality_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Image image = global::VerwaltungKST1127.Properties.Resources.StartHintergrund2;
            if (image == null || image.Width == 0 || image.Height == 0) return;
            using (var attributes = new ImageAttributes())
            {
                var matrix = new ColorMatrix();
                matrix.Matrix33 = 0.12F;
                attributes.SetColorMatrix(matrix);
                e.Graphics.DrawImage(image, new Rectangle(-110, 110, 530, 420),
                    0, 0, image.Width, image.Height, GraphicsUnit.Pixel, attributes);
            }
        }

        private System.Windows.Forms.PictureBox pictureBoxLinsenPrismen;
        private System.Windows.Forms.Timer TimerDatumUhrzeit;
        private System.Windows.Forms.Label LblUeberschrift;
        private System.Windows.Forms.Label LblUhrzeitDatum;
        private System.Windows.Forms.Button BtnSerienartikelPrototyp;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button BtnPrototypenAuftragErstellen;
        private System.Windows.Forms.Label LblInfo1;
        private System.Windows.Forms.Button BtnFarbwerte;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label LblQualitaet;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label Organisation;
        private System.Windows.Forms.Button BtnMateriallager;
        private System.Windows.Forms.Button BtnInformation;
        private System.Windows.Forms.Button BtnLupe;
        private System.Windows.Forms.Button BtnHomepage;
        private System.Windows.Forms.ListBox ListBoxDocuments;
        private System.Windows.Forms.Button BtnPersonalliste;
        private System.Windows.Forms.PictureBox PictureBoxBestellung;
        private System.Diagnostics.Process process1;
        private System.Windows.Forms.Timer TimerCpu;
        private System.Windows.Forms.Timer TimerRam;
        private System.Windows.Forms.Label LblRam;
        private System.Windows.Forms.Label LblCpu;
        private System.Windows.Forms.Splitter splitter1;
        private System.Windows.Forms.Timer TimerBild;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPerformance;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BtnEingabeRingSpannzange;
        private System.Windows.Forms.Label lblOberflaechenGestern;
        private System.Windows.Forms.Label lblOberflaechenHeute;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Timer TimerOberflaechenHeute;
        private System.Windows.Forms.Button BtngesamtOberflaechen;
        private System.Windows.Forms.Button BtnGlasWaschDaten;
        private System.Windows.Forms.Button BtnVerwaltung;
        private System.Windows.Forms.Label lblOberflaechenGesamt;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblAngemeldet;
        private System.Windows.Forms.Button btnProduktionsauswertung;
        private System.Windows.Forms.Button BtnArtikelAendern;
        private System.Windows.Forms.Button BtnRFIDAnischtWaschen;
        private System.Windows.Forms.Button btnDatenExportTabellen;
        private System.Windows.Forms.Button btnProduktionGestern;
        private System.Windows.Forms.Button btnProduktionsTrend;
        private System.Windows.Forms.Button BtnRingSegmentVerwaltung;
        private System.Windows.Forms.Panel industrialSurface;
        private System.Windows.Forms.Panel industrialHeader;
        private System.Windows.Forms.Panel industrialHeaderAccent;
        private System.Windows.Forms.Panel industrialCardProduction;
        private System.Windows.Forms.Panel industrialCardQuality;
        private System.Windows.Forms.Panel industrialCardDepartment;
        private System.Windows.Forms.Panel industrialCardRight;
        private System.Windows.Forms.Panel industrialFooter;
        private System.Windows.Forms.Panel industrialMetricDate;
        private System.Windows.Forms.Panel industrialMetricUser;
        private System.Windows.Forms.Panel industrialMetricChart;
        private System.Windows.Forms.Panel industrialMetricCpu;
        private System.Windows.Forms.Panel industrialMetricRam;
        private System.Windows.Forms.Panel industrialStats;
        private System.Windows.Forms.Panel industrialTitleProduction;
        private System.Windows.Forms.Panel industrialTitleQuality;
        private System.Windows.Forms.Panel industrialTitleDepartment;
        private System.Windows.Forms.Panel industrialTitleRight;
        private System.Windows.Forms.Label lblIndustrialDateCaption;
        private System.Windows.Forms.Label lblIndustrialUserCaption;
        private System.Windows.Forms.Label lblIndustrialChartCaption;
        private System.Windows.Forms.Label lblIndustrialDocsCaption;
        private System.Windows.Forms.Label lblIndustrialStatsCaption;
        private System.Windows.Forms.Label lblIndustrialStatsHeute;
        private System.Windows.Forms.Label lblIndustrialStatsGestern;
        private System.Windows.Forms.Label lblIndustrialStatsGesamt;
        private System.Windows.Forms.Label lblIndustrialFooterLeft;
        private System.Windows.Forms.Label lblIndustrialFooterRight;
        private System.Windows.Forms.Label lblIndustrialHeadingProduction;
        private System.Windows.Forms.Label lblIndustrialHeadingQuality;
        private System.Windows.Forms.Label lblIndustrialHeadingDepartment;
        private System.Windows.Forms.Label lblIndustrialHeadingRight;
        private System.Windows.Forms.Label lblIndustrialQualityGroup;
        private System.Windows.Forms.Label lblIndustrialDepartmentGroup;
        private System.Windows.Forms.Label lblIndustrialProductionGroup;
        private Button btnProductionCockpit;
    }
}
