namespace ImageClassifier;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    private PictureBox pbGorsel;
    private Label lblDosyaAdi;
    private Label lblTahminBaslik;
    private Label lblTahmin;
    private Label lblGuvenSkoru;
    private ProgressBar prgGuven;
    private Label lblSonuclarBaslik;
    private ListBox lstSonuclar;
    private Button btnGorselSec;
    private Button btnTahminEt;
    private Button btnTemizle;
    private StatusStrip statusStrip1;
    private ToolStripStatusLabel tsslDurum;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pbGorsel = new PictureBox();
        lblDosyaAdi = new Label();
        lblTahminBaslik = new Label();
        lblTahmin = new Label();
        lblGuvenSkoru = new Label();
        prgGuven = new ProgressBar();
        lblSonuclarBaslik = new Label();
        lstSonuclar = new ListBox();
        btnGorselSec = new Button();
        btnTahminEt = new Button();
        btnTemizle = new Button();
        statusStrip1 = new StatusStrip();
        tsslDurum = new ToolStripStatusLabel();

        ((System.ComponentModel.ISupportInitialize)pbGorsel).BeginInit();
        statusStrip1.SuspendLayout();
        SuspendLayout();

        // pbGorsel
        pbGorsel.BorderStyle = BorderStyle.FixedSingle;
        pbGorsel.BackColor = Color.WhiteSmoke;
        pbGorsel.Location = new Point(16, 16);
        pbGorsel.Name = "pbGorsel";
        pbGorsel.Size = new Size(360, 320);
        pbGorsel.SizeMode = PictureBoxSizeMode.Zoom;
        pbGorsel.TabIndex = 0;
        pbGorsel.TabStop = false;

        // lblDosyaAdi
        lblDosyaAdi.AutoEllipsis = true;
        lblDosyaAdi.Location = new Point(16, 344);
        lblDosyaAdi.Name = "lblDosyaAdi";
        lblDosyaAdi.Size = new Size(360, 22);
        lblDosyaAdi.TabIndex = 1;
        lblDosyaAdi.Text = "Seçilen Dosya: -";

        // lblTahminBaslik
        lblTahminBaslik.AutoSize = true;
        lblTahminBaslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTahminBaslik.Location = new Point(396, 16);
        lblTahminBaslik.Name = "lblTahminBaslik";
        lblTahminBaslik.Size = new Size(105, 17);
        lblTahminBaslik.TabIndex = 2;
        lblTahminBaslik.Text = "Tahmin Sonucu";

        // lblTahmin
        lblTahmin.AutoSize = false;
        lblTahmin.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTahmin.ForeColor = Color.DarkBlue;
        lblTahmin.Location = new Point(396, 40);
        lblTahmin.Name = "lblTahmin";
        lblTahmin.Size = new Size(310, 32);
        lblTahmin.TabIndex = 3;
        lblTahmin.Text = "Tahmin: -";

        // lblGuvenSkoru
        lblGuvenSkoru.AutoSize = false;
        lblGuvenSkoru.Font = new Font("Segoe UI", 10F);
        lblGuvenSkoru.Location = new Point(396, 82);
        lblGuvenSkoru.Name = "lblGuvenSkoru";
        lblGuvenSkoru.Size = new Size(310, 24);
        lblGuvenSkoru.TabIndex = 4;
        lblGuvenSkoru.Text = "Model Güven Skoru: -";

        // prgGuven
        prgGuven.Location = new Point(396, 110);
        prgGuven.Maximum = 100;
        prgGuven.Minimum = 0;
        prgGuven.Name = "prgGuven";
        prgGuven.Size = new Size(310, 24);
        prgGuven.TabIndex = 5;
        prgGuven.Value = 0;

        // lblSonuclarBaslik
        lblSonuclarBaslik.AutoSize = true;
        lblSonuclarBaslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblSonuclarBaslik.Location = new Point(396, 152);
        lblSonuclarBaslik.Name = "lblSonuclarBaslik";
        lblSonuclarBaslik.Size = new Size(130, 17);
        lblSonuclarBaslik.TabIndex = 6;
        lblSonuclarBaslik.Text = "Kategori Skorları";

        // lstSonuclar
        lstSonuclar.Font = new Font("Segoe UI", 9.5F);
        lstSonuclar.FormattingEnabled = true;
        lstSonuclar.ItemHeight = 20;
        lstSonuclar.Location = new Point(396, 176);
        lstSonuclar.Name = "lstSonuclar";
        lstSonuclar.Size = new Size(310, 160);
        lstSonuclar.TabIndex = 7;

        // btnGorselSec
        btnGorselSec.Location = new Point(16, 380);
        btnGorselSec.Name = "btnGorselSec";
        btnGorselSec.Size = new Size(125, 34);
        btnGorselSec.TabIndex = 8;
        btnGorselSec.Text = "Görsel Seç";
        btnGorselSec.UseVisualStyleBackColor = true;

        // btnTahminEt
        btnTahminEt.Enabled = false;
        btnTahminEt.Location = new Point(155, 380);
        btnTahminEt.Name = "btnTahminEt";
        btnTahminEt.Size = new Size(125, 34);
        btnTahminEt.TabIndex = 9;
        btnTahminEt.Text = "Tahmin Et";
        btnTahminEt.UseVisualStyleBackColor = true;

        // btnTemizle
        btnTemizle.Location = new Point(294, 380);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(110, 34);
        btnTemizle.TabIndex = 10;
        btnTemizle.Text = "Temizle";
        btnTemizle.UseVisualStyleBackColor = true;

        // statusStrip1
        statusStrip1.Items.AddRange(new ToolStripItem[] { tsslDurum });
        statusStrip1.Location = new Point(0, 429);
        statusStrip1.Name = "statusStrip1";
        statusStrip1.Size = new Size(724, 22);
        statusStrip1.TabIndex = 11;
        statusStrip1.Text = "statusStrip1";

        // tsslDurum
        tsslDurum.Name = "tsslDurum";
        tsslDurum.Size = new Size(39, 17);
        tsslDurum.Text = "Hazır";

        // Form1
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(724, 451);
        Controls.Add(statusStrip1);
        Controls.Add(btnTemizle);
        Controls.Add(btnTahminEt);
        Controls.Add(btnGorselSec);
        Controls.Add(lstSonuclar);
        Controls.Add(lblSonuclarBaslik);
        Controls.Add(prgGuven);
        Controls.Add(lblGuvenSkoru);
        Controls.Add(lblTahmin);
        Controls.Add(lblTahminBaslik);
        Controls.Add(lblDosyaAdi);
        Controls.Add(pbGorsel);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimumSize = new Size(740, 490);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Görüntü Sınıflandırma";

        ((System.ComponentModel.ISupportInitialize)pbGorsel).EndInit();
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
