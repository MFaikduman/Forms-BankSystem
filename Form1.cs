using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BankaOtomasyonu
{
    public partial class Form1 : Form
    {
        private Banka banka;

        public Form1()
        {
            InitializeComponent();
            banka = new Banka();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ApplyModernStyle();
            cmbMusteriTipi.SelectedIndex = 0; // Varsayılan Bireysel
        }

        private void btnMusteriEkle_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMusteriNo.Text) || 
                    string.IsNullOrWhiteSpace(txtAd.Text) || 
                    string.IsNullOrWhiteSpace(txtSoyad.Text))
                {
                    MessageBox.Show("Lütfen tüm alanları doldurun.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtMusteriNo.Text, out int musteriNo) || musteriNo <= 0)
                {
                    MessageBox.Show("Geçerli bir müşteri numarası girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Musteri yeniMusteri;
                if (cmbMusteriTipi.SelectedItem.ToString() == "Bireysel")
                {
                    yeniMusteri = new BireyselMusteri();
                }
                else
                {
                    yeniMusteri = new TicariMusteri();
                }

                yeniMusteri.MusteriNo = musteriNo;
                yeniMusteri.Ad = txtAd.Text.Trim();
                yeniMusteri.SoyadUnvan = txtSoyad.Text.Trim();

                banka.MusteriEkle(yeniMusteri);
                MessageBox.Show("Müşteri başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtMusteriNo.Clear();
                txtAd.Clear();
                txtSoyad.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHesapAc_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtHesapAcMusteriNo.Text, out int musteriNo) || 
                    !int.TryParse(txtYeniHesapNo.Text, out int hesapNo) ||
                    musteriNo <= 0 || hesapNo <= 0)
                {
                    MessageBox.Show("Geçerli müşteri ve hesap numarası girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                banka.HesapAc(musteriNo, hesapNo);
                MessageBox.Show("Hesap başarıyla açıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtHesapAcMusteriNo.Clear();
                txtYeniHesapNo.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnParaYatir_Click(object sender, EventArgs e)
        {
            IslemYap(isParaYatir: true);
        }

        private void btnParaCek_Click(object sender, EventArgs e)
        {
            IslemYap(isParaYatir: false);
        }

        private void IslemYap(bool isParaYatir)
        {
            try
            {
                if (!int.TryParse(txtIslemHesapNo.Text, out int hesapNo) || 
                    !decimal.TryParse(txtIslemTutar.Text, out decimal tutar) ||
                    hesapNo <= 0 || tutar <= 0)
                {
                    MessageBox.Show("Geçerli hesap numarası ve tutar girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (isParaYatir)
                {
                    banka.ParaYatir(hesapNo, tutar);
                    MessageBox.Show("Para yatırma işlemi başarılı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    banka.ParaCek(hesapNo, tutar);
                    MessageBox.Show("Para çekme işlemi başarılı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                txtIslemHesapNo.Clear();
                txtIslemTutar.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHavaleYap_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtGonderenHesap.Text, out int gonderenHesapNo) || 
                    !int.TryParse(txtAliciHesap.Text, out int aliciHesapNo) ||
                    !decimal.TryParse(txtHavaleTutar.Text, out decimal tutar) ||
                    gonderenHesapNo <= 0 || aliciHesapNo <= 0 || tutar <= 0)
                {
                    MessageBox.Show("Geçerli hesap numaraları ve tutar girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                banka.HavaleYap(gonderenHesapNo, aliciHesapNo, tutar);
                MessageBox.Show("Havale işlemi başarıyla tamamlandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtGonderenHesap.Clear();
                txtAliciHesap.Clear();
                txtHavaleTutar.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOzetGetir_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtOzetHesapNo.Text, out int hesapNo) || hesapNo <= 0)
                {
                    MessageBox.Show("Geçerli bir hesap numarası girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var hesap = banka.HesapBul(hesapNo);
                if (hesap == null)
                {
                    MessageBox.Show("Hesap bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateTime baslangic = dtpOzetBaslangic.Value.Date;
                DateTime bitis = dtpOzetBitis.Value.Date.AddDays(1).AddTicks(-1);

                var filtrelenmisIslemler = hesap.Islemler
                    .Where(i => i.Tarih >= baslangic && i.Tarih <= bitis)
                    .Select(i => new
                    {
                        Tarih = i.Tarih.ToString("dd.MM.yyyy HH:mm:ss"),
                        Islem = i.IslemTipi,
                        Tutar = i.Tutar.ToString("C2"),
                        Aciklama = i.Aciklama
                    }).ToList();

                dgvHesapOzeti.DataSource = filtrelenmisIslemler;
                
                // Sütun genişliklerini ayarla
                if(dgvHesapOzeti.Columns.Count > 0)
                {
                    dgvHesapOzeti.Columns[0].Width = 120;
                    dgvHesapOzeti.Columns[1].Width = 100;
                    dgvHesapOzeti.Columns[2].Width = 80;
                    dgvHesapOzeti.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }

                if (filtrelenmisIslemler.Count == 0)
                {
                    MessageBox.Show("Seçilen tarih aralığında işlem bulunmamaktadır.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRaporGuncelle_Click(object sender, EventArgs e)
        {
            var raporListesi = new[]
            {
                new { Aciklama = "Bankaya Gelen Toplam Para", Deger = banka.ToplamGelenPara.ToString("C2") },
                new { Aciklama = "Bankadan Çıkan Toplam Para", Deger = banka.ToplamCikanPara.ToString("C2") },
                new { Aciklama = "Bankanın Havale Ücreti Geliri", Deger = banka.ToplamHavaleUcreti.ToString("C2") },
                new { Aciklama = "Bankada Bulunan Toplam Bakiye", Deger = banka.ToplamBakiyeGetir().ToString("C2") }
            };

            dgvBankaRaporu.DataSource = raporListesi;
            if(dgvBankaRaporu.Columns.Count > 0)
            {
                dgvBankaRaporu.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvBankaRaporu.Columns[1].Width = 150;
            }
        }

        private void btnHesapKapat_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtKapatHesapNo.Text, out int hesapNo) || hesapNo <= 0)
                {
                    MessageBox.Show("Geçerli bir hesap numarası girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                banka.HesapKapat(hesapNo);
                MessageBox.Show("Hesap başarıyla kapatıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                txtKapatHesapNo.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyModernStyle()
        {
            this.Size = new Size(950, 650);
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Sekmeleri (Tab) çok satıra inmekten kurtar ve düzenli göster
            this.tabControl1.ItemSize = new Size(130, 40);
            this.tabControl1.SizeMode = TabSizeMode.Fixed;

            string imagePath = "Banka.png";
            if (!System.IO.File.Exists(imagePath))
                imagePath = @"..\..\Banka.png";
            if (!System.IO.File.Exists(imagePath))
                imagePath = @"..\..\..\Banka.png";

            Image bgImage = null;
            if (System.IO.File.Exists(imagePath))
            {
                using (Image original = Image.FromFile(imagePath))
                {
                    bgImage = DimImage(original, 0.75f); // %75 siyah katman ekleyerek resmi koyulaştır
                }
                this.BackgroundImage = bgImage;
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }

            StyleControls(this.Controls, bgImage);
        }

        private Image DimImage(Image originalImage, float darkness)
        {
            Bitmap bmp = new Bitmap(originalImage.Width, originalImage.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.DrawImage(originalImage, 0, 0, bmp.Width, bmp.Height);
                int alpha = (int)(255 * darkness);
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(alpha, 0, 0, 0)))
                {
                    g.FillRectangle(brush, 0, 0, bmp.Width, bmp.Height);
                }
            }
            return bmp;
        }

        private void StyleControls(Control.ControlCollection controls, Image bgImage)
        {
            foreach (Control ctrl in controls)
            {
                if (ctrl is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.BackColor = Color.FromArgb(0, 122, 204);
                    btn.ForeColor = Color.White;
                    btn.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(162)));
                    btn.Cursor = Cursors.Hand;
                    btn.Height = 40; // Butonları biraz daha büyüt
                }
                else if (ctrl is TextBox txt)
                {
                    txt.BorderStyle = BorderStyle.FixedSingle;
                    txt.BackColor = Color.FromArgb(60, 60, 65); // Daha okunabilir bir koyu gri
                    txt.ForeColor = Color.White;
                    txt.Font = new Font("Segoe UI", 11F);
                }
                else if (ctrl is ComboBox cmb)
                {
                    cmb.FlatStyle = FlatStyle.Flat;
                    cmb.BackColor = Color.FromArgb(60, 60, 65);
                    cmb.ForeColor = Color.White;
                    cmb.Font = new Font("Segoe UI", 11F);
                }
                else if (ctrl is DataGridView dgv)
                {
                    dgv.BackgroundColor = Color.FromArgb(45, 45, 48);
                    dgv.BorderStyle = BorderStyle.None;
                    dgv.EnableHeadersVisualStyles = false;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(60, 60, 65);
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F);
                    dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
                    
                    dgv.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
                    dgv.DefaultCellStyle.ForeColor = Color.White;
                    dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 122, 204);
                    dgv.DefaultCellStyle.SelectionForeColor = Color.White;
                    
                    dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(55, 55, 58);
                    dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                    dgv.GridColor = Color.FromArgb(80, 80, 80);
                    dgv.RowHeadersVisible = false;
                    dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                }
                else if (ctrl is GroupBox grp)
                {
                    grp.ForeColor = Color.FromArgb(150, 200, 255);
                    grp.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
                    grp.BackColor = Color.Transparent;

                    // Eğer Dock özelliği None ise (yani tam sayfa değilse) kutuyu ortala
                    if (grp.Dock == DockStyle.None && grp.Parent is TabPage parentTab)
                    {
                        int x = (parentTab.Width - grp.Width) / 2;
                        int y = (parentTab.Height - grp.Height) / 2;
                        if (x > 0 && y > 0)
                        {
                            grp.Location = new Point(x, y - 30); // Tam ortanın çok hafif üstüne koy
                        }
                    }
                }
                else if (ctrl is TabPage tabPage)
                {
                    if (bgImage != null)
                    {
                        tabPage.BackgroundImage = bgImage;
                        tabPage.BackgroundImageLayout = ImageLayout.Stretch;
                    }
                    else
                    {
                        tabPage.BackColor = Color.FromArgb(30, 30, 30);
                    }
                }
                else if (ctrl is Label lbl)
                {
                    lbl.ForeColor = Color.White;
                    lbl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    lbl.BackColor = Color.Transparent;
                }
                else if (ctrl is DateTimePicker dtp)
                {
                    dtp.CalendarMonthBackground = Color.FromArgb(45, 45, 48);
                    dtp.CalendarTitleBackColor = Color.FromArgb(0, 122, 204);
                    dtp.CalendarTitleForeColor = Color.White;
                    dtp.CalendarTrailingForeColor = Color.Gray;
                    dtp.CalendarForeColor = Color.White;
                }
                
                // Rekürsif olarak alt kontrolleri de stillendir
                if (ctrl.Controls.Count > 0)
                {
                    StyleControls(ctrl.Controls, bgImage);
                }
            }
        }
    }
}
