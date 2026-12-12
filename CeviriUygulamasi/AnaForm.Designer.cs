namespace CeviriUygulamasi
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tablo = new TableLayoutPanel();
            pnlKaynakDil = new Panel();
            cbKaynak = new ComboBox();
            btnDegistir = new Button();
            cbHedef = new ComboBox();
            txtKaynak = new TextBox();
            txtSonuc = new TextBox();
            pnlKaynakAlt = new Panel();
            lblSayac = new Label();
            btnIptal = new Button();
            btnCevir = new Button();
            pnlSonucAlt = new Panel();
            lblSure = new Label();
            btnKopyala = new Button();
            lblHata = new Label();
            grpGecmis = new GroupBox();
            lvGecmis = new ListView();
            chZaman = new ColumnHeader();
            chDiller = new ColumnHeader();
            chMetin = new ColumnHeader();
            chCeviri = new ColumnHeader();
            pnlGecmisAlt = new Panel();
            btnGecmisKaydet = new Button();
            btnGecmisTemizle = new Button();
            durumCubugu = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            ilerleme = new ToolStripProgressBar();
            tablo.SuspendLayout();
            pnlKaynakDil.SuspendLayout();
            pnlKaynakAlt.SuspendLayout();
            pnlSonucAlt.SuspendLayout();
            grpGecmis.SuspendLayout();
            pnlGecmisAlt.SuspendLayout();
            durumCubugu.SuspendLayout();
            SuspendLayout();
            //
            // tablo
            //
            tablo.ColumnCount = 2;
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tablo.Controls.Add(pnlKaynakDil, 0, 0);
            tablo.Controls.Add(cbHedef, 1, 0);
            tablo.Controls.Add(txtKaynak, 0, 1);
            tablo.Controls.Add(txtSonuc, 1, 1);
            tablo.Controls.Add(pnlKaynakAlt, 0, 2);
            tablo.Controls.Add(pnlSonucAlt, 1, 2);
            tablo.Controls.Add(lblHata, 0, 3);
            tablo.SetColumnSpan(lblHata, 2);
            tablo.Dock = DockStyle.Fill;
            tablo.Location = new Point(0, 0);
            tablo.Name = "tablo";
            tablo.Padding = new Padding(10, 10, 10, 4);
            tablo.RowCount = 4;
            tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tablo.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tablo.TabIndex = 0;
            //
            // pnlKaynakDil
            //
            pnlKaynakDil.Controls.Add(cbKaynak);
            pnlKaynakDil.Controls.Add(btnDegistir);
            pnlKaynakDil.Dock = DockStyle.Fill;
            pnlKaynakDil.Name = "pnlKaynakDil";
            pnlKaynakDil.TabIndex = 0;
            //
            // cbKaynak
            //
            cbKaynak.Dock = DockStyle.Fill;
            cbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
            cbKaynak.Font = new Font("Segoe UI", 11F);
            cbKaynak.Name = "cbKaynak";
            cbKaynak.TabIndex = 0;
            //
            // btnDegistir
            //
            btnDegistir.Dock = DockStyle.Right;
            btnDegistir.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDegistir.Name = "btnDegistir";
            btnDegistir.Size = new Size(48, 38);
            btnDegistir.TabIndex = 1;
            btnDegistir.Text = "⇄";
            btnDegistir.UseVisualStyleBackColor = true;
            btnDegistir.Click += btnDegistir_Click;
            //
            // cbHedef
            //
            cbHedef.Dock = DockStyle.Fill;
            cbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
            cbHedef.Font = new Font("Segoe UI", 11F);
            cbHedef.Name = "cbHedef";
            cbHedef.TabIndex = 1;
            //
            // txtKaynak
            //
            txtKaynak.Dock = DockStyle.Fill;
            txtKaynak.Font = new Font("Segoe UI", 12F);
            txtKaynak.Multiline = true;
            txtKaynak.Name = "txtKaynak";
            txtKaynak.PlaceholderText = "Çevrilecek metni buraya yazın (Ctrl+Enter ile çevirin)";
            txtKaynak.ScrollBars = ScrollBars.Vertical;
            txtKaynak.TabIndex = 2;
            txtKaynak.TextChanged += txtKaynak_TextChanged;
            txtKaynak.KeyDown += txtKaynak_KeyDown;
            //
            // txtSonuc
            //
            txtSonuc.BackColor = Color.FromArgb(244, 247, 251);
            txtSonuc.Dock = DockStyle.Fill;
            txtSonuc.Font = new Font("Segoe UI", 12F);
            txtSonuc.Multiline = true;
            txtSonuc.Name = "txtSonuc";
            txtSonuc.PlaceholderText = "Çeviri burada görünecek";
            txtSonuc.ReadOnly = true;
            txtSonuc.ScrollBars = ScrollBars.Vertical;
            txtSonuc.TabIndex = 3;
            //
            // pnlKaynakAlt
            //
            pnlKaynakAlt.Controls.Add(lblSayac);
            pnlKaynakAlt.Controls.Add(btnIptal);
            pnlKaynakAlt.Controls.Add(btnCevir);
            pnlKaynakAlt.Dock = DockStyle.Fill;
            pnlKaynakAlt.Name = "pnlKaynakAlt";
            pnlKaynakAlt.TabIndex = 4;
            //
            // lblSayac
            //
            lblSayac.Dock = DockStyle.Right;
            lblSayac.Name = "lblSayac";
            lblSayac.Size = new Size(110, 44);
            lblSayac.TabIndex = 2;
            lblSayac.Text = "0 / 500";
            lblSayac.TextAlign = ContentAlignment.MiddleRight;
            //
            // btnIptal
            //
            btnIptal.Dock = DockStyle.Left;
            btnIptal.Enabled = false;
            btnIptal.Margin = new Padding(0);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(90, 44);
            btnIptal.TabIndex = 1;
            btnIptal.Text = "İptal";
            btnIptal.UseVisualStyleBackColor = true;
            btnIptal.Click += btnIptal_Click;
            //
            // btnCevir
            //
            btnCevir.BackColor = Color.FromArgb(0, 120, 212);
            btnCevir.Dock = DockStyle.Left;
            btnCevir.FlatStyle = FlatStyle.Flat;
            btnCevir.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCevir.ForeColor = Color.White;
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(130, 44);
            btnCevir.TabIndex = 0;
            btnCevir.Text = "Çevir";
            btnCevir.UseVisualStyleBackColor = false;
            btnCevir.Click += btnCevir_Click;
            //
            // pnlSonucAlt
            //
            pnlSonucAlt.Controls.Add(lblSure);
            pnlSonucAlt.Controls.Add(btnKopyala);
            pnlSonucAlt.Dock = DockStyle.Fill;
            pnlSonucAlt.Name = "pnlSonucAlt";
            pnlSonucAlt.TabIndex = 5;
            //
            // lblSure
            //
            lblSure.Dock = DockStyle.Fill;
            lblSure.Name = "lblSure";
            lblSure.TabIndex = 1;
            lblSure.TextAlign = ContentAlignment.MiddleRight;
            //
            // btnKopyala
            //
            btnKopyala.Dock = DockStyle.Left;
            btnKopyala.Name = "btnKopyala";
            btnKopyala.Size = new Size(130, 44);
            btnKopyala.TabIndex = 0;
            btnKopyala.Text = "Kopyala";
            btnKopyala.UseVisualStyleBackColor = true;
            btnKopyala.Click += btnKopyala_Click;
            //
            // lblHata
            //
            lblHata.BackColor = Color.FromArgb(178, 34, 34);
            lblHata.Dock = DockStyle.Fill;
            lblHata.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblHata.ForeColor = Color.White;
            lblHata.Name = "lblHata";
            lblHata.Padding = new Padding(10, 0, 10, 0);
            lblHata.Size = new Size(100, 36);
            lblHata.TabIndex = 6;
            lblHata.TextAlign = ContentAlignment.MiddleLeft;
            lblHata.Visible = false;
            //
            // grpGecmis
            //
            grpGecmis.Controls.Add(lvGecmis);
            grpGecmis.Controls.Add(pnlGecmisAlt);
            grpGecmis.Dock = DockStyle.Bottom;
            grpGecmis.Name = "grpGecmis";
            grpGecmis.Padding = new Padding(10, 6, 10, 8);
            grpGecmis.Size = new Size(920, 230);
            grpGecmis.TabIndex = 1;
            grpGecmis.TabStop = false;
            grpGecmis.Text = "Çeviri geçmişi (satıra çift tıklayınca ekrana geri gelir)";
            //
            // lvGecmis
            //
            lvGecmis.Columns.AddRange(new ColumnHeader[] { chZaman, chDiller, chMetin, chCeviri });
            lvGecmis.Dock = DockStyle.Fill;
            lvGecmis.FullRowSelect = true;
            lvGecmis.GridLines = true;
            lvGecmis.HideSelection = false;
            lvGecmis.MultiSelect = false;
            lvGecmis.Name = "lvGecmis";
            lvGecmis.TabIndex = 0;
            lvGecmis.UseCompatibleStateImageBehavior = false;
            lvGecmis.View = View.Details;
            lvGecmis.DoubleClick += lvGecmis_DoubleClick;
            //
            // chZaman / chDiller / chMetin / chCeviri
            //
            chZaman.Text = "Zaman";
            chZaman.Width = 110;
            chDiller.Text = "Diller";
            chDiller.Width = 110;
            chMetin.Text = "Metin";
            chMetin.Width = 330;
            chCeviri.Text = "Çeviri";
            chCeviri.Width = 330;
            //
            // pnlGecmisAlt
            //
            pnlGecmisAlt.Controls.Add(btnGecmisTemizle);
            pnlGecmisAlt.Controls.Add(btnGecmisKaydet);
            pnlGecmisAlt.Dock = DockStyle.Bottom;
            pnlGecmisAlt.Name = "pnlGecmisAlt";
            pnlGecmisAlt.Size = new Size(900, 38);
            pnlGecmisAlt.TabIndex = 1;
            //
            // btnGecmisKaydet
            //
            btnGecmisKaydet.Dock = DockStyle.Left;
            btnGecmisKaydet.Name = "btnGecmisKaydet";
            btnGecmisKaydet.Size = new Size(190, 38);
            btnGecmisKaydet.TabIndex = 0;
            btnGecmisKaydet.Text = "Geçmişi dosyaya kaydet (.csv)";
            btnGecmisKaydet.UseVisualStyleBackColor = true;
            btnGecmisKaydet.Click += btnGecmisKaydet_Click;
            //
            // btnGecmisTemizle
            //
            btnGecmisTemizle.Dock = DockStyle.Right;
            btnGecmisTemizle.Name = "btnGecmisTemizle";
            btnGecmisTemizle.Size = new Size(150, 38);
            btnGecmisTemizle.TabIndex = 1;
            btnGecmisTemizle.Text = "Geçmişi temizle";
            btnGecmisTemizle.UseVisualStyleBackColor = true;
            btnGecmisTemizle.Click += btnGecmisTemizle_Click;
            //
            // durumCubugu
            //
            durumCubugu.Items.AddRange(new ToolStripItem[] { lblDurum, ilerleme });
            durumCubugu.Name = "durumCubugu";
            durumCubugu.TabIndex = 2;
            //
            // lblDurum
            //
            lblDurum.Name = "lblDurum";
            lblDurum.Spring = true;
            lblDurum.Text = "Hazır.";
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            //
            // ilerleme
            //
            ilerleme.MarqueeAnimationSpeed = 30;
            ilerleme.Name = "ilerleme";
            ilerleme.Size = new Size(140, 16);
            ilerleme.Style = ProgressBarStyle.Marquee;
            ilerleme.Visible = false;
            //
            // AnaForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 700);
            Controls.Add(tablo);
            Controls.Add(grpGecmis);
            Controls.Add(durumCubugu);
            MinimumSize = new Size(780, 620);
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 - Çok Dilli Çeviri (MyMemory API)";
            FormClosing += AnaForm_FormClosing;
            Load += AnaForm_Load;
            tablo.ResumeLayout(false);
            pnlKaynakDil.ResumeLayout(false);
            pnlKaynakAlt.ResumeLayout(false);
            pnlSonucAlt.ResumeLayout(false);
            grpGecmis.ResumeLayout(false);
            pnlGecmisAlt.ResumeLayout(false);
            durumCubugu.ResumeLayout(false);
            durumCubugu.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tablo;
        private Panel pnlKaynakDil;
        private ComboBox cbKaynak;
        private Button btnDegistir;
        private ComboBox cbHedef;
        private TextBox txtKaynak;
        private TextBox txtSonuc;
        private Panel pnlKaynakAlt;
        private Label lblSayac;
        private Button btnIptal;
        private Button btnCevir;
        private Panel pnlSonucAlt;
        private Label lblSure;
        private Button btnKopyala;
        private Label lblHata;
        private GroupBox grpGecmis;
        private ListView lvGecmis;
        private ColumnHeader chZaman;
        private ColumnHeader chDiller;
        private ColumnHeader chMetin;
        private ColumnHeader chCeviri;
        private Panel pnlGecmisAlt;
        private Button btnGecmisKaydet;
        private Button btnGecmisTemizle;
        private StatusStrip durumCubugu;
        private ToolStripStatusLabel lblDurum;
        private ToolStripProgressBar ilerleme;
    }
}
