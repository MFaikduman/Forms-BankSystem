namespace BankaOtomasyonu
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabMusteriEkle = new System.Windows.Forms.TabPage();
            this.grpMusteriEkle = new System.Windows.Forms.GroupBox();
            this.btnMusteriEkle = new System.Windows.Forms.Button();
            this.cmbMusteriTipi = new System.Windows.Forms.ComboBox();
            this.lblMusteriTipi = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.txtMusteriNo = new System.Windows.Forms.TextBox();
            this.lblMusteriNo = new System.Windows.Forms.Label();
            this.tabHesapAc = new System.Windows.Forms.TabPage();
            this.grpHesapAc = new System.Windows.Forms.GroupBox();
            this.btnHesapAc = new System.Windows.Forms.Button();
            this.txtYeniHesapNo = new System.Windows.Forms.TextBox();
            this.lblYeniHesapNo = new System.Windows.Forms.Label();
            this.txtHesapAcMusteriNo = new System.Windows.Forms.TextBox();
            this.lblHesapAcMusteriNo = new System.Windows.Forms.Label();
            this.tabParaIslem = new System.Windows.Forms.TabPage();
            this.grpParaIslem = new System.Windows.Forms.GroupBox();
            this.btnParaCek = new System.Windows.Forms.Button();
            this.btnParaYatir = new System.Windows.Forms.Button();
            this.txtIslemTutar = new System.Windows.Forms.TextBox();
            this.lblIslemTutar = new System.Windows.Forms.Label();
            this.txtIslemHesapNo = new System.Windows.Forms.TextBox();
            this.lblIslemHesapNo = new System.Windows.Forms.Label();
            this.tabHavale = new System.Windows.Forms.TabPage();
            this.grpHavale = new System.Windows.Forms.GroupBox();
            this.btnHavaleYap = new System.Windows.Forms.Button();
            this.txtHavaleTutar = new System.Windows.Forms.TextBox();
            this.lblHavaleTutar = new System.Windows.Forms.Label();
            this.txtAliciHesap = new System.Windows.Forms.TextBox();
            this.lblAliciHesap = new System.Windows.Forms.Label();
            this.txtGonderenHesap = new System.Windows.Forms.TextBox();
            this.lblGonderenHesap = new System.Windows.Forms.Label();
            this.tabHesapOzeti = new System.Windows.Forms.TabPage();
            this.grpHesapOzeti = new System.Windows.Forms.GroupBox();
            this.dgvHesapOzeti = new System.Windows.Forms.DataGridView();
            this.btnOzetGetir = new System.Windows.Forms.Button();
            this.dtpOzetBitis = new System.Windows.Forms.DateTimePicker();
            this.lblOzetBitis = new System.Windows.Forms.Label();
            this.dtpOzetBaslangic = new System.Windows.Forms.DateTimePicker();
            this.lblOzetBaslangic = new System.Windows.Forms.Label();
            this.txtOzetHesapNo = new System.Windows.Forms.TextBox();
            this.lblOzetHesapNo = new System.Windows.Forms.Label();
            this.tabBankaRaporu = new System.Windows.Forms.TabPage();
            this.grpBankaRaporu = new System.Windows.Forms.GroupBox();
            this.dgvBankaRaporu = new System.Windows.Forms.DataGridView();
            this.btnRaporGuncelle = new System.Windows.Forms.Button();
            this.tabHesapKapat = new System.Windows.Forms.TabPage();
            this.grpHesapKapat = new System.Windows.Forms.GroupBox();
            this.btnHesapKapat = new System.Windows.Forms.Button();
            this.txtKapatHesapNo = new System.Windows.Forms.TextBox();
            this.lblKapatHesapNo = new System.Windows.Forms.Label();
            
            this.tabControl1.SuspendLayout();
            this.tabMusteriEkle.SuspendLayout();
            this.grpMusteriEkle.SuspendLayout();
            this.tabHesapAc.SuspendLayout();
            this.grpHesapAc.SuspendLayout();
            this.tabParaIslem.SuspendLayout();
            this.grpParaIslem.SuspendLayout();
            this.tabHavale.SuspendLayout();
            this.grpHavale.SuspendLayout();
            this.tabHesapOzeti.SuspendLayout();
            this.grpHesapOzeti.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHesapOzeti)).BeginInit();
            this.tabBankaRaporu.SuspendLayout();
            this.grpBankaRaporu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBankaRaporu)).BeginInit();
            this.tabHesapKapat.SuspendLayout();
            this.grpHesapKapat.SuspendLayout();
            this.SuspendLayout();

            // tabControl1
            this.tabControl1.Controls.Add(this.tabMusteriEkle);
            this.tabControl1.Controls.Add(this.tabHesapAc);
            this.tabControl1.Controls.Add(this.tabParaIslem);
            this.tabControl1.Controls.Add(this.tabHavale);
            this.tabControl1.Controls.Add(this.tabHesapOzeti);
            this.tabControl1.Controls.Add(this.tabBankaRaporu);
            this.tabControl1.Controls.Add(this.tabHesapKapat);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(600, 450);
            this.tabControl1.TabIndex = 0;

            // tabMusteriEkle
            this.tabMusteriEkle.Controls.Add(this.grpMusteriEkle);
            this.tabMusteriEkle.Location = new System.Drawing.Point(4, 24);
            this.tabMusteriEkle.Name = "tabMusteriEkle";
            this.tabMusteriEkle.Padding = new System.Windows.Forms.Padding(3);
            this.tabMusteriEkle.Size = new System.Drawing.Size(592, 422);
            this.tabMusteriEkle.TabIndex = 0;
            this.tabMusteriEkle.Text = "Müşteri Ekle";
            this.tabMusteriEkle.UseVisualStyleBackColor = true;

            // grpMusteriEkle
            this.grpMusteriEkle.Controls.Add(this.btnMusteriEkle);
            this.grpMusteriEkle.Controls.Add(this.cmbMusteriTipi);
            this.grpMusteriEkle.Controls.Add(this.lblMusteriTipi);
            this.grpMusteriEkle.Controls.Add(this.txtSoyad);
            this.grpMusteriEkle.Controls.Add(this.lblSoyad);
            this.grpMusteriEkle.Controls.Add(this.txtAd);
            this.grpMusteriEkle.Controls.Add(this.lblAd);
            this.grpMusteriEkle.Controls.Add(this.txtMusteriNo);
            this.grpMusteriEkle.Controls.Add(this.lblMusteriNo);
            this.grpMusteriEkle.Location = new System.Drawing.Point(20, 20);
            this.grpMusteriEkle.Name = "grpMusteriEkle";
            this.grpMusteriEkle.Size = new System.Drawing.Size(400, 250);
            this.grpMusteriEkle.TabIndex = 0;
            this.grpMusteriEkle.TabStop = false;
            this.grpMusteriEkle.Text = "Yeni Müşteri Bilgileri";

            // lblMusteriNo
            this.lblMusteriNo.AutoSize = true;
            this.lblMusteriNo.Location = new System.Drawing.Point(20, 40);
            this.lblMusteriNo.Name = "lblMusteriNo";
            this.lblMusteriNo.Size = new System.Drawing.Size(69, 15);
            this.lblMusteriNo.TabIndex = 0;
            this.lblMusteriNo.Text = "Müşteri No:";
            
            // txtMusteriNo
            this.txtMusteriNo.Location = new System.Drawing.Point(130, 37);
            this.txtMusteriNo.Name = "txtMusteriNo";
            this.txtMusteriNo.Size = new System.Drawing.Size(200, 23);
            this.txtMusteriNo.TabIndex = 1;

            // lblAd
            this.lblAd.AutoSize = true;
            this.lblAd.Location = new System.Drawing.Point(20, 75);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(25, 15);
            this.lblAd.TabIndex = 2;
            this.lblAd.Text = "Ad:";

            // txtAd
            this.txtAd.Location = new System.Drawing.Point(130, 72);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(200, 23);
            this.txtAd.TabIndex = 3;

            // lblSoyad
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Location = new System.Drawing.Point(20, 110);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(83, 15);
            this.lblSoyad.TabIndex = 4;
            this.lblSoyad.Text = "Soyad/Ünvan:";

            // txtSoyad
            this.txtSoyad.Location = new System.Drawing.Point(130, 107);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(200, 23);
            this.txtSoyad.TabIndex = 5;

            // lblMusteriTipi
            this.lblMusteriTipi.AutoSize = true;
            this.lblMusteriTipi.Location = new System.Drawing.Point(20, 145);
            this.lblMusteriTipi.Name = "lblMusteriTipi";
            this.lblMusteriTipi.Size = new System.Drawing.Size(74, 15);
            this.lblMusteriTipi.TabIndex = 6;
            this.lblMusteriTipi.Text = "Müşteri Tipi:";

            // cmbMusteriTipi
            this.cmbMusteriTipi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMusteriTipi.FormattingEnabled = true;
            this.cmbMusteriTipi.Items.AddRange(new object[] {
            "Bireysel",
            "Ticari"});
            this.cmbMusteriTipi.Location = new System.Drawing.Point(130, 142);
            this.cmbMusteriTipi.Name = "cmbMusteriTipi";
            this.cmbMusteriTipi.Size = new System.Drawing.Size(200, 23);
            this.cmbMusteriTipi.TabIndex = 7;

            // btnMusteriEkle
            this.btnMusteriEkle.Location = new System.Drawing.Point(130, 185);
            this.btnMusteriEkle.Name = "btnMusteriEkle";
            this.btnMusteriEkle.Size = new System.Drawing.Size(200, 30);
            this.btnMusteriEkle.TabIndex = 8;
            this.btnMusteriEkle.Text = "Müşteri Ekle";
            this.btnMusteriEkle.UseVisualStyleBackColor = true;
            this.btnMusteriEkle.Click += new System.EventHandler(this.btnMusteriEkle_Click);


            // tabHesapAc
            this.tabHesapAc.Controls.Add(this.grpHesapAc);
            this.tabHesapAc.Location = new System.Drawing.Point(4, 24);
            this.tabHesapAc.Name = "tabHesapAc";
            this.tabHesapAc.Padding = new System.Windows.Forms.Padding(3);
            this.tabHesapAc.Size = new System.Drawing.Size(592, 422);
            this.tabHesapAc.TabIndex = 1;
            this.tabHesapAc.Text = "Hesap Aç";
            this.tabHesapAc.UseVisualStyleBackColor = true;

            // grpHesapAc
            this.grpHesapAc.Controls.Add(this.btnHesapAc);
            this.grpHesapAc.Controls.Add(this.txtYeniHesapNo);
            this.grpHesapAc.Controls.Add(this.lblYeniHesapNo);
            this.grpHesapAc.Controls.Add(this.txtHesapAcMusteriNo);
            this.grpHesapAc.Controls.Add(this.lblHesapAcMusteriNo);
            this.grpHesapAc.Location = new System.Drawing.Point(20, 20);
            this.grpHesapAc.Name = "grpHesapAc";
            this.grpHesapAc.Size = new System.Drawing.Size(400, 200);
            this.grpHesapAc.TabIndex = 0;
            this.grpHesapAc.TabStop = false;
            this.grpHesapAc.Text = "Yeni Hesap Bilgileri";

            // lblHesapAcMusteriNo
            this.lblHesapAcMusteriNo.AutoSize = true;
            this.lblHesapAcMusteriNo.Location = new System.Drawing.Point(20, 40);
            this.lblHesapAcMusteriNo.Name = "lblHesapAcMusteriNo";
            this.lblHesapAcMusteriNo.Size = new System.Drawing.Size(69, 15);
            this.lblHesapAcMusteriNo.TabIndex = 0;
            this.lblHesapAcMusteriNo.Text = "Müşteri No:";

            // txtHesapAcMusteriNo
            this.txtHesapAcMusteriNo.Location = new System.Drawing.Point(130, 37);
            this.txtHesapAcMusteriNo.Name = "txtHesapAcMusteriNo";
            this.txtHesapAcMusteriNo.Size = new System.Drawing.Size(200, 23);
            this.txtHesapAcMusteriNo.TabIndex = 1;

            // lblYeniHesapNo
            this.lblYeniHesapNo.AutoSize = true;
            this.lblYeniHesapNo.Location = new System.Drawing.Point(20, 75);
            this.lblYeniHesapNo.Name = "lblYeniHesapNo";
            this.lblYeniHesapNo.Size = new System.Drawing.Size(60, 15);
            this.lblYeniHesapNo.TabIndex = 2;
            this.lblYeniHesapNo.Text = "Hesap No:";

            // txtYeniHesapNo
            this.txtYeniHesapNo.Location = new System.Drawing.Point(130, 72);
            this.txtYeniHesapNo.Name = "txtYeniHesapNo";
            this.txtYeniHesapNo.Size = new System.Drawing.Size(200, 23);
            this.txtYeniHesapNo.TabIndex = 3;

            // btnHesapAc
            this.btnHesapAc.Location = new System.Drawing.Point(130, 115);
            this.btnHesapAc.Name = "btnHesapAc";
            this.btnHesapAc.Size = new System.Drawing.Size(200, 30);
            this.btnHesapAc.TabIndex = 4;
            this.btnHesapAc.Text = "Hesap Aç";
            this.btnHesapAc.UseVisualStyleBackColor = true;
            this.btnHesapAc.Click += new System.EventHandler(this.btnHesapAc_Click);


            // tabParaIslem
            this.tabParaIslem.Controls.Add(this.grpParaIslem);
            this.tabParaIslem.Location = new System.Drawing.Point(4, 24);
            this.tabParaIslem.Name = "tabParaIslem";
            this.tabParaIslem.Size = new System.Drawing.Size(592, 422);
            this.tabParaIslem.TabIndex = 2;
            this.tabParaIslem.Text = "Para İşlemleri";
            this.tabParaIslem.UseVisualStyleBackColor = true;

            // grpParaIslem
            this.grpParaIslem.Controls.Add(this.btnParaCek);
            this.grpParaIslem.Controls.Add(this.btnParaYatir);
            this.grpParaIslem.Controls.Add(this.txtIslemTutar);
            this.grpParaIslem.Controls.Add(this.lblIslemTutar);
            this.grpParaIslem.Controls.Add(this.txtIslemHesapNo);
            this.grpParaIslem.Controls.Add(this.lblIslemHesapNo);
            this.grpParaIslem.Location = new System.Drawing.Point(20, 20);
            this.grpParaIslem.Name = "grpParaIslem";
            this.grpParaIslem.Size = new System.Drawing.Size(400, 200);
            this.grpParaIslem.TabIndex = 0;
            this.grpParaIslem.TabStop = false;
            this.grpParaIslem.Text = "Para Yatırma / Çekme";

            // lblIslemHesapNo
            this.lblIslemHesapNo.AutoSize = true;
            this.lblIslemHesapNo.Location = new System.Drawing.Point(20, 40);
            this.lblIslemHesapNo.Name = "lblIslemHesapNo";
            this.lblIslemHesapNo.Size = new System.Drawing.Size(60, 15);
            this.lblIslemHesapNo.TabIndex = 0;
            this.lblIslemHesapNo.Text = "Hesap No:";

            // txtIslemHesapNo
            this.txtIslemHesapNo.Location = new System.Drawing.Point(130, 37);
            this.txtIslemHesapNo.Name = "txtIslemHesapNo";
            this.txtIslemHesapNo.Size = new System.Drawing.Size(200, 23);
            this.txtIslemHesapNo.TabIndex = 1;

            // lblIslemTutar
            this.lblIslemTutar.AutoSize = true;
            this.lblIslemTutar.Location = new System.Drawing.Point(20, 75);
            this.lblIslemTutar.Name = "lblIslemTutar";
            this.lblIslemTutar.Size = new System.Drawing.Size(37, 15);
            this.lblIslemTutar.TabIndex = 2;
            this.lblIslemTutar.Text = "Tutar:";

            // txtIslemTutar
            this.txtIslemTutar.Location = new System.Drawing.Point(130, 72);
            this.txtIslemTutar.Name = "txtIslemTutar";
            this.txtIslemTutar.Size = new System.Drawing.Size(200, 23);
            this.txtIslemTutar.TabIndex = 3;

            // btnParaYatir
            this.btnParaYatir.Location = new System.Drawing.Point(130, 115);
            this.btnParaYatir.Name = "btnParaYatir";
            this.btnParaYatir.Size = new System.Drawing.Size(95, 30);
            this.btnParaYatir.TabIndex = 4;
            this.btnParaYatir.Text = "Para Yatır";
            this.btnParaYatir.UseVisualStyleBackColor = true;
            this.btnParaYatir.Click += new System.EventHandler(this.btnParaYatir_Click);

            // btnParaCek
            this.btnParaCek.Location = new System.Drawing.Point(235, 115);
            this.btnParaCek.Name = "btnParaCek";
            this.btnParaCek.Size = new System.Drawing.Size(95, 30);
            this.btnParaCek.TabIndex = 5;
            this.btnParaCek.Text = "Para Çek";
            this.btnParaCek.UseVisualStyleBackColor = true;
            this.btnParaCek.Click += new System.EventHandler(this.btnParaCek_Click);


            // tabHavale
            this.tabHavale.Controls.Add(this.grpHavale);
            this.tabHavale.Location = new System.Drawing.Point(4, 24);
            this.tabHavale.Name = "tabHavale";
            this.tabHavale.Size = new System.Drawing.Size(592, 422);
            this.tabHavale.TabIndex = 3;
            this.tabHavale.Text = "Havale";
            this.tabHavale.UseVisualStyleBackColor = true;

            // grpHavale
            this.grpHavale.Controls.Add(this.btnHavaleYap);
            this.grpHavale.Controls.Add(this.txtHavaleTutar);
            this.grpHavale.Controls.Add(this.lblHavaleTutar);
            this.grpHavale.Controls.Add(this.txtAliciHesap);
            this.grpHavale.Controls.Add(this.lblAliciHesap);
            this.grpHavale.Controls.Add(this.txtGonderenHesap);
            this.grpHavale.Controls.Add(this.lblGonderenHesap);
            this.grpHavale.Location = new System.Drawing.Point(20, 20);
            this.grpHavale.Name = "grpHavale";
            this.grpHavale.Size = new System.Drawing.Size(400, 200);
            this.grpHavale.TabIndex = 0;
            this.grpHavale.TabStop = false;
            this.grpHavale.Text = "Havale İşlemi";

            // lblGonderenHesap
            this.lblGonderenHesap.AutoSize = true;
            this.lblGonderenHesap.Location = new System.Drawing.Point(20, 40);
            this.lblGonderenHesap.Name = "lblGonderenHesap";
            this.lblGonderenHesap.Size = new System.Drawing.Size(95, 15);
            this.lblGonderenHesap.TabIndex = 0;
            this.lblGonderenHesap.Text = "Gönderen Hesap:";

            // txtGonderenHesap
            this.txtGonderenHesap.Location = new System.Drawing.Point(130, 37);
            this.txtGonderenHesap.Name = "txtGonderenHesap";
            this.txtGonderenHesap.Size = new System.Drawing.Size(200, 23);
            this.txtGonderenHesap.TabIndex = 1;

            // lblAliciHesap
            this.lblAliciHesap.AutoSize = true;
            this.lblAliciHesap.Location = new System.Drawing.Point(20, 75);
            this.lblAliciHesap.Name = "lblAliciHesap";
            this.lblAliciHesap.Size = new System.Drawing.Size(69, 15);
            this.lblAliciHesap.TabIndex = 2;
            this.lblAliciHesap.Text = "Alıcı Hesap:";

            // txtAliciHesap
            this.txtAliciHesap.Location = new System.Drawing.Point(130, 72);
            this.txtAliciHesap.Name = "txtAliciHesap";
            this.txtAliciHesap.Size = new System.Drawing.Size(200, 23);
            this.txtAliciHesap.TabIndex = 3;

            // lblHavaleTutar
            this.lblHavaleTutar.AutoSize = true;
            this.lblHavaleTutar.Location = new System.Drawing.Point(20, 110);
            this.lblHavaleTutar.Name = "lblHavaleTutar";
            this.lblHavaleTutar.Size = new System.Drawing.Size(37, 15);
            this.lblHavaleTutar.TabIndex = 4;
            this.lblHavaleTutar.Text = "Tutar:";

            // txtHavaleTutar
            this.txtHavaleTutar.Location = new System.Drawing.Point(130, 107);
            this.txtHavaleTutar.Name = "txtHavaleTutar";
            this.txtHavaleTutar.Size = new System.Drawing.Size(200, 23);
            this.txtHavaleTutar.TabIndex = 5;

            // btnHavaleYap
            this.btnHavaleYap.Location = new System.Drawing.Point(130, 145);
            this.btnHavaleYap.Name = "btnHavaleYap";
            this.btnHavaleYap.Size = new System.Drawing.Size(200, 30);
            this.btnHavaleYap.TabIndex = 6;
            this.btnHavaleYap.Text = "Havale Yap";
            this.btnHavaleYap.UseVisualStyleBackColor = true;
            this.btnHavaleYap.Click += new System.EventHandler(this.btnHavaleYap_Click);


            // tabHesapOzeti
            this.tabHesapOzeti.Controls.Add(this.grpHesapOzeti);
            this.tabHesapOzeti.Location = new System.Drawing.Point(4, 24);
            this.tabHesapOzeti.Name = "tabHesapOzeti";
            this.tabHesapOzeti.Size = new System.Drawing.Size(592, 422);
            this.tabHesapOzeti.TabIndex = 4;
            this.tabHesapOzeti.Text = "Hesap Özeti";
            this.tabHesapOzeti.UseVisualStyleBackColor = true;

            // grpHesapOzeti
            this.grpHesapOzeti.Controls.Add(this.dgvHesapOzeti);
            this.grpHesapOzeti.Controls.Add(this.btnOzetGetir);
            this.grpHesapOzeti.Controls.Add(this.dtpOzetBitis);
            this.grpHesapOzeti.Controls.Add(this.lblOzetBitis);
            this.grpHesapOzeti.Controls.Add(this.dtpOzetBaslangic);
            this.grpHesapOzeti.Controls.Add(this.lblOzetBaslangic);
            this.grpHesapOzeti.Controls.Add(this.txtOzetHesapNo);
            this.grpHesapOzeti.Controls.Add(this.lblOzetHesapNo);
            this.grpHesapOzeti.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpHesapOzeti.Location = new System.Drawing.Point(0, 0);
            this.grpHesapOzeti.Name = "grpHesapOzeti";
            this.grpHesapOzeti.Size = new System.Drawing.Size(592, 422);
            this.grpHesapOzeti.TabIndex = 0;
            this.grpHesapOzeti.TabStop = false;
            this.grpHesapOzeti.Text = "Hesap Özeti Getir";

            // lblOzetHesapNo
            this.lblOzetHesapNo.AutoSize = true;
            this.lblOzetHesapNo.Location = new System.Drawing.Point(20, 30);
            this.lblOzetHesapNo.Name = "lblOzetHesapNo";
            this.lblOzetHesapNo.Size = new System.Drawing.Size(60, 15);
            this.lblOzetHesapNo.TabIndex = 0;
            this.lblOzetHesapNo.Text = "Hesap No:";

            // txtOzetHesapNo
            this.txtOzetHesapNo.Location = new System.Drawing.Point(100, 27);
            this.txtOzetHesapNo.Name = "txtOzetHesapNo";
            this.txtOzetHesapNo.Size = new System.Drawing.Size(100, 23);
            this.txtOzetHesapNo.TabIndex = 1;

            // lblOzetBaslangic
            this.lblOzetBaslangic.AutoSize = true;
            this.lblOzetBaslangic.Location = new System.Drawing.Point(210, 30);
            this.lblOzetBaslangic.Name = "lblOzetBaslangic";
            this.lblOzetBaslangic.Size = new System.Drawing.Size(60, 15);
            this.lblOzetBaslangic.TabIndex = 2;
            this.lblOzetBaslangic.Text = "Başlangıç:";

            // dtpOzetBaslangic
            this.dtpOzetBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOzetBaslangic.Location = new System.Drawing.Point(280, 27);
            this.dtpOzetBaslangic.Name = "dtpOzetBaslangic";
            this.dtpOzetBaslangic.Size = new System.Drawing.Size(100, 23);
            this.dtpOzetBaslangic.TabIndex = 3;

            // lblOzetBitis
            this.lblOzetBitis.AutoSize = true;
            this.lblOzetBitis.Location = new System.Drawing.Point(390, 30);
            this.lblOzetBitis.Name = "lblOzetBitis";
            this.lblOzetBitis.Size = new System.Drawing.Size(32, 15);
            this.lblOzetBitis.TabIndex = 4;
            this.lblOzetBitis.Text = "Bitiş:";

            // dtpOzetBitis
            this.dtpOzetBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOzetBitis.Location = new System.Drawing.Point(430, 27);
            this.dtpOzetBitis.Name = "dtpOzetBitis";
            this.dtpOzetBitis.Size = new System.Drawing.Size(100, 23);
            this.dtpOzetBitis.TabIndex = 5;

            // btnOzetGetir
            this.btnOzetGetir.Location = new System.Drawing.Point(20, 60);
            this.btnOzetGetir.Name = "btnOzetGetir";
            this.btnOzetGetir.Size = new System.Drawing.Size(510, 30);
            this.btnOzetGetir.TabIndex = 6;
            this.btnOzetGetir.Text = "Özeti Getir";
            this.btnOzetGetir.UseVisualStyleBackColor = true;
            this.btnOzetGetir.Click += new System.EventHandler(this.btnOzetGetir_Click);

            // dgvHesapOzeti
            this.dgvHesapOzeti.AllowUserToAddRows = false;
            this.dgvHesapOzeti.AllowUserToDeleteRows = false;
            this.dgvHesapOzeti.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHesapOzeti.Location = new System.Drawing.Point(20, 100);
            this.dgvHesapOzeti.Name = "dgvHesapOzeti";
            this.dgvHesapOzeti.ReadOnly = true;
            this.dgvHesapOzeti.RowTemplate.Height = 25;
            this.dgvHesapOzeti.Size = new System.Drawing.Size(550, 300);
            this.dgvHesapOzeti.TabIndex = 7;


            // tabBankaRaporu
            this.tabBankaRaporu.Controls.Add(this.grpBankaRaporu);
            this.tabBankaRaporu.Location = new System.Drawing.Point(4, 24);
            this.tabBankaRaporu.Name = "tabBankaRaporu";
            this.tabBankaRaporu.Size = new System.Drawing.Size(592, 422);
            this.tabBankaRaporu.TabIndex = 5;
            this.tabBankaRaporu.Text = "Banka Raporu";
            this.tabBankaRaporu.UseVisualStyleBackColor = true;

            // grpBankaRaporu
            this.grpBankaRaporu.Controls.Add(this.btnRaporGuncelle);
            this.grpBankaRaporu.Controls.Add(this.dgvBankaRaporu);
            this.grpBankaRaporu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpBankaRaporu.Location = new System.Drawing.Point(0, 0);
            this.grpBankaRaporu.Name = "grpBankaRaporu";
            this.grpBankaRaporu.Size = new System.Drawing.Size(592, 422);
            this.grpBankaRaporu.TabIndex = 0;
            this.grpBankaRaporu.TabStop = false;
            this.grpBankaRaporu.Text = "Banka Gelir Gider Raporu";

            // btnRaporGuncelle
            this.btnRaporGuncelle.Location = new System.Drawing.Point(20, 30);
            this.btnRaporGuncelle.Name = "btnRaporGuncelle";
            this.btnRaporGuncelle.Size = new System.Drawing.Size(200, 30);
            this.btnRaporGuncelle.TabIndex = 0;
            this.btnRaporGuncelle.Text = "Raporu Güncelle";
            this.btnRaporGuncelle.UseVisualStyleBackColor = true;
            this.btnRaporGuncelle.Click += new System.EventHandler(this.btnRaporGuncelle_Click);

            // dgvBankaRaporu
            this.dgvBankaRaporu.AllowUserToAddRows = false;
            this.dgvBankaRaporu.AllowUserToDeleteRows = false;
            this.dgvBankaRaporu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBankaRaporu.Location = new System.Drawing.Point(20, 80);
            this.dgvBankaRaporu.Name = "dgvBankaRaporu";
            this.dgvBankaRaporu.ReadOnly = true;
            this.dgvBankaRaporu.RowTemplate.Height = 25;
            this.dgvBankaRaporu.Size = new System.Drawing.Size(550, 200);
            this.dgvBankaRaporu.TabIndex = 1;


            // tabHesapKapat
            this.tabHesapKapat.Controls.Add(this.grpHesapKapat);
            this.tabHesapKapat.Location = new System.Drawing.Point(4, 24);
            this.tabHesapKapat.Name = "tabHesapKapat";
            this.tabHesapKapat.Size = new System.Drawing.Size(592, 422);
            this.tabHesapKapat.TabIndex = 6;
            this.tabHesapKapat.Text = "Hesap Kapat";
            this.tabHesapKapat.UseVisualStyleBackColor = true;

            // grpHesapKapat
            this.grpHesapKapat.Controls.Add(this.btnHesapKapat);
            this.grpHesapKapat.Controls.Add(this.txtKapatHesapNo);
            this.grpHesapKapat.Controls.Add(this.lblKapatHesapNo);
            this.grpHesapKapat.Location = new System.Drawing.Point(20, 20);
            this.grpHesapKapat.Name = "grpHesapKapat";
            this.grpHesapKapat.Size = new System.Drawing.Size(400, 150);
            this.grpHesapKapat.TabIndex = 0;
            this.grpHesapKapat.TabStop = false;
            this.grpHesapKapat.Text = "Hesap Kapatma";

            // lblKapatHesapNo
            this.lblKapatHesapNo.AutoSize = true;
            this.lblKapatHesapNo.Location = new System.Drawing.Point(20, 40);
            this.lblKapatHesapNo.Name = "lblKapatHesapNo";
            this.lblKapatHesapNo.Size = new System.Drawing.Size(60, 15);
            this.lblKapatHesapNo.TabIndex = 0;
            this.lblKapatHesapNo.Text = "Hesap No:";

            // txtKapatHesapNo
            this.txtKapatHesapNo.Location = new System.Drawing.Point(130, 37);
            this.txtKapatHesapNo.Name = "txtKapatHesapNo";
            this.txtKapatHesapNo.Size = new System.Drawing.Size(200, 23);
            this.txtKapatHesapNo.TabIndex = 1;

            // btnHesapKapat
            this.btnHesapKapat.Location = new System.Drawing.Point(130, 80);
            this.btnHesapKapat.Name = "btnHesapKapat";
            this.btnHesapKapat.Size = new System.Drawing.Size(200, 30);
            this.btnHesapKapat.TabIndex = 2;
            this.btnHesapKapat.Text = "Hesabı Kapat";
            this.btnHesapKapat.UseVisualStyleBackColor = true;
            this.btnHesapKapat.Click += new System.EventHandler(this.btnHesapKapat_Click);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(610, 460);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Banka Otomasyonu";
            this.Load += new System.EventHandler(this.Form1_Load);
            
            this.tabControl1.ResumeLayout(false);
            this.tabMusteriEkle.ResumeLayout(false);
            this.grpMusteriEkle.ResumeLayout(false);
            this.grpMusteriEkle.PerformLayout();
            this.tabHesapAc.ResumeLayout(false);
            this.grpHesapAc.ResumeLayout(false);
            this.grpHesapAc.PerformLayout();
            this.tabParaIslem.ResumeLayout(false);
            this.grpParaIslem.ResumeLayout(false);
            this.grpParaIslem.PerformLayout();
            this.tabHavale.ResumeLayout(false);
            this.grpHavale.ResumeLayout(false);
            this.grpHavale.PerformLayout();
            this.tabHesapOzeti.ResumeLayout(false);
            this.grpHesapOzeti.ResumeLayout(false);
            this.grpHesapOzeti.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHesapOzeti)).EndInit();
            this.tabBankaRaporu.ResumeLayout(false);
            this.grpBankaRaporu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBankaRaporu)).EndInit();
            this.tabHesapKapat.ResumeLayout(false);
            this.grpHesapKapat.ResumeLayout(false);
            this.grpHesapKapat.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabMusteriEkle;
        private System.Windows.Forms.GroupBox grpMusteriEkle;
        private System.Windows.Forms.Label lblMusteriNo;
        private System.Windows.Forms.TextBox txtMusteriNo;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label lblMusteriTipi;
        private System.Windows.Forms.ComboBox cmbMusteriTipi;
        private System.Windows.Forms.Button btnMusteriEkle;

        private System.Windows.Forms.TabPage tabHesapAc;
        private System.Windows.Forms.GroupBox grpHesapAc;
        private System.Windows.Forms.Label lblHesapAcMusteriNo;
        private System.Windows.Forms.TextBox txtHesapAcMusteriNo;
        private System.Windows.Forms.Label lblYeniHesapNo;
        private System.Windows.Forms.TextBox txtYeniHesapNo;
        private System.Windows.Forms.Button btnHesapAc;

        private System.Windows.Forms.TabPage tabParaIslem;
        private System.Windows.Forms.GroupBox grpParaIslem;
        private System.Windows.Forms.Label lblIslemHesapNo;
        private System.Windows.Forms.TextBox txtIslemHesapNo;
        private System.Windows.Forms.Label lblIslemTutar;
        private System.Windows.Forms.TextBox txtIslemTutar;
        private System.Windows.Forms.Button btnParaYatir;
        private System.Windows.Forms.Button btnParaCek;

        private System.Windows.Forms.TabPage tabHavale;
        private System.Windows.Forms.GroupBox grpHavale;
        private System.Windows.Forms.Label lblGonderenHesap;
        private System.Windows.Forms.TextBox txtGonderenHesap;
        private System.Windows.Forms.Label lblAliciHesap;
        private System.Windows.Forms.TextBox txtAliciHesap;
        private System.Windows.Forms.Label lblHavaleTutar;
        private System.Windows.Forms.TextBox txtHavaleTutar;
        private System.Windows.Forms.Button btnHavaleYap;

        private System.Windows.Forms.TabPage tabHesapOzeti;
        private System.Windows.Forms.GroupBox grpHesapOzeti;
        private System.Windows.Forms.Label lblOzetHesapNo;
        private System.Windows.Forms.TextBox txtOzetHesapNo;
        private System.Windows.Forms.Label lblOzetBaslangic;
        private System.Windows.Forms.DateTimePicker dtpOzetBaslangic;
        private System.Windows.Forms.Label lblOzetBitis;
        private System.Windows.Forms.DateTimePicker dtpOzetBitis;
        private System.Windows.Forms.Button btnOzetGetir;
        private System.Windows.Forms.DataGridView dgvHesapOzeti;

        private System.Windows.Forms.TabPage tabBankaRaporu;
        private System.Windows.Forms.GroupBox grpBankaRaporu;
        private System.Windows.Forms.Button btnRaporGuncelle;
        private System.Windows.Forms.DataGridView dgvBankaRaporu;

        private System.Windows.Forms.TabPage tabHesapKapat;
        private System.Windows.Forms.GroupBox grpHesapKapat;
        private System.Windows.Forms.Label lblKapatHesapNo;
        private System.Windows.Forms.TextBox txtKapatHesapNo;
        private System.Windows.Forms.Button btnHesapKapat;
    }
}
