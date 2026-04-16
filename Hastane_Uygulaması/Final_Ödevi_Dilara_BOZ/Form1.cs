using System; // Temel sistem fonksiyonlarını (DateTime, Exception vb.) kullanmak için
using System.Data.SQLite; // SQLite veritabanı işlemleri için
using System.Drawing; // Yazı tipi ve çizim işlemleri için
using System.Drawing.Printing; // Yazıcıdan çıktı alabilmek için
using System.Windows.Forms; // Windows Form bileşenlerini kullanmak için

namespace Final_Ödevi_Dilara_BOZ // Projenin bulunduğu namespace
{
    public partial class Form1 : Form // Ana form sınıfıdır
    {
        SQLiteConnection baglanti; // SQLite veritabanı bağlantısını tutan değişken
        string yol; // Veritabanı dosyasının yolunu tutan değişken

        public Form1() // Form açıldığında çalışan yapıcı metot
        {
            InitializeComponent(); // Designer’da oluşturulan kontrolleri ekrana yükleriz
            this.BackgroundImageLayout = ImageLayout.Stretch;

            yol = System.IO.Path.Combine(Application.StartupPath, "klinik.db");
            // Veritabanı dosyasının program klasöründeki yolunu belirleriz

            baglanti = new SQLiteConnection($"Data Source={yol};Version=3;");
            // SQLite bağlantısı oluşturulur

            TabloOlustur(); // Hasta tablosu yoksa otomatik olarak oluşturulur

            SiralariSifirla(); // Uygulama açıldığında eski hasta kayıtlarını sileriz

        }
        //Uygulama her başlatıldığında önce önceki günün hasta kayıtlarını temizliyorum
        //Böylece sıra sistemi her gün 1’den başlıyor ve karışıklık olmuyor
        void SiralariSifirla() 
        {
            baglanti.Open(); // Veritabanı bağlantısı açılır

            SQLiteCommand cmd = new SQLiteCommand(
                "DELETE FROM Hastalar", // Tüm eski hasta kayıtları silinir
                baglanti);

            cmd.ExecuteNonQuery(); // SQL komutu çalıştırılır

            baglanti.Close(); // Veritabanı bağlantısı kapatılır
        }

        void TabloOlustur() // Veritabanı tablosunu oluşturan metot
        {
            try // Hata kontrolü için try bloğu
            {
                baglanti.Open(); // Veritabanı bağlantısı açılır

                SQLiteCommand cmd = new SQLiteCommand(@"
                    CREATE TABLE IF NOT EXISTS Hastalar(
                        Id INTEGER PRIMARY KEY AUTOINCREMENT, -- Otomatik artan hasta ID
                        Ad TEXT, -- Hasta adı
                        Soyad TEXT, -- Hasta soyadı
                        TCKN TEXT, -- T.C. Kimlik Numarası
                        DogumTarihi TEXT, -- Doğum tarihi
                        KayitTarihi TEXT, -- Sisteme kayıt tarihi
                        SiraNo INTEGER, -- Hastaya verilen sıra numarası
                        Oncelikli INTEGER, -- Öncelik durumu (0 veya 1)
                        Durum TEXT -- Hasta durumu (NORMAL / ÖNCELİKLİ)
                    )", baglanti); // SQL komutu hazırlanır

                cmd.ExecuteNonQuery(); // SQL komutu çalıştırılır
            }
            catch (Exception ex) // Hata oluşursa yakalamak için
            {
                MessageBox.Show("Tablo oluşturma hatası: " + ex.Message);
                // Kullanıcıya hata mesajı gösterilir
            }
            finally // Hata olsa da olmasa da çalışır
            {
                baglanti.Close(); // Veritabanı bağlantısı kapatılır
            }
        }

        private void btnSiraAl_Click(object sender, EventArgs e)
        // Sıra Al butonuna basıldığında çalışan metot
        {
            try // Hata kontrolü
            {
                if (string.IsNullOrWhiteSpace(txtAd.Text))
                // Ad alanı boş mu kontrol edilir
                {
                    MessageBox.Show("Lütfen adınızı giriniz."); // Uyarı verilir
                    txtAd.Focus(); // İmleç ad alanına getirilir
                    return; // Metottan çıkılır
                }

                if (string.IsNullOrWhiteSpace(txtSoyad.Text))
                // Soyad alanı boş mu kontrol edilir
                {
                    MessageBox.Show("Lütfen soyadınızı giriniz."); // Uyarı verilir
                    txtSoyad.Focus(); // İmleç soyad alanına getirilir
                    return; // Metottan çıkılır
                }

                if (string.IsNullOrWhiteSpace(txtTCKN.Text) ||
                    txtTCKN.Text.Length != 11 ||
                    !long.TryParse(txtTCKN.Text, out _))
                // TCKN 11 haneli ve sayısal mı kontrol edilir
                {
                    MessageBox.Show("Geçerli 11 haneli TCKN giriniz."); // Uyarı verilir
                    txtTCKN.Focus(); // İmleç TCKN alanına getirilir
                    return; // Metottan çıkılır
                }

                if (dtpDogum.Value > DateTime.Now)
                // Doğum tarihi ileri tarih mi kontrol edilir
                {
                    MessageBox.Show("Doğum tarihi bugünden sonra olamaz."); // Uyarı verilir
                    return; // Metottan çıkılır
                }

                string ad = txtAd.Text; // Ad bilgisi almak
                string soyad = txtSoyad.Text; // Soyad bilgisi almak
                string tckn = txtTCKN.Text; // TCKN bilgisi almak
                DateTime dogum = dtpDogum.Value; // Doğum tarihi almak
                DateTime kayitTarihi = DateTime.Now; // Kayıt zamanı almak

                int yas = kayitTarihi.Year - dogum.Year; // Yaş hesaplanırız
                if (dogum > kayitTarihi.AddYears(-yas)) yas--;
                // Doğum günü gelmediyse yaş bir azaltılır

                int oncelikli = yas >= 60 ? 1 : 0;
                // 60 yaş ve üzeri öncelikli kabul edilir

                string durum = oncelikli == 1 ? "ÖNCELİKLİ" : "NORMAL";
                // Hastanın durumu belirlenir

                baglanti.Open(); // Veritabanı bağlantısı açılır

                SQLiteCommand cmdSonSira =
                    new SQLiteCommand("SELECT MAX(SiraNo) FROM Hastalar", baglanti);
                // Son verilen sıra numarası alınır

                object sonuc = cmdSonSira.ExecuteScalar();
                // SQL sonucu alınır

                int yeniSira = sonuc != DBNull.Value
                    ? Convert.ToInt32(sonuc) + 1
                    : 1;
                // Yeni sıra numarası hesaplanır

                SQLiteCommand cmdEkle = new SQLiteCommand(@"
                    INSERT INTO Hastalar
                    (Ad, Soyad, TCKN, DogumTarihi, KayitTarihi, SiraNo, Oncelikli, Durum)
                    VALUES
                    (@ad, @soyad, @tckn, @dogum, @kayit, @sira, @oncelikli, @durum)",
                    baglanti);
                // Hasta ekleme SQL komutu hazırlanır

                cmdEkle.Parameters.AddWithValue("@ad", ad); // Ad parametresi
                cmdEkle.Parameters.AddWithValue("@soyad", soyad); // Soyad parametresi
                cmdEkle.Parameters.AddWithValue("@tckn", tckn); // TCKN parametresi
                cmdEkle.Parameters.AddWithValue("@dogum", dogum.ToString("yyyy-MM-dd"));
                // Doğum tarihi parametresi
                cmdEkle.Parameters.AddWithValue("@kayit", kayitTarihi.ToString("yyyy-MM-dd HH:mm:ss"));
                // Kayıt tarihi parametresi
                cmdEkle.Parameters.AddWithValue("@sira", yeniSira); // Sıra numarası
                cmdEkle.Parameters.AddWithValue("@oncelikli", oncelikli); // Öncelik durumu
                cmdEkle.Parameters.AddWithValue("@durum", durum); // Hasta durumu

                cmdEkle.ExecuteNonQuery(); // Hasta veritabanına eklenir

                string fis =
                    "*** HASTA SIRA FİŞİ ***\n" +
                    "Sıra No: " + yeniSira + "\n" +
                    "Hasta: " + ad + " " + soyad + "\n" +
                    "Yaş: " + yas + "\n" +
                    "Durum: " + durum + "\n" +
                    "Saat: " + kayitTarihi.ToString("HH:mm");
                // Hastaya gösterilecek fiş metni

                MessageBox.Show(fis, "Sıra Bilgisi"); // Fiş ekranda gösterilir

                YazdirFis(fis); // Fiş yazıcıya gönderilir

                if (Application.OpenForms["FormBekleme"] == null)
                // Bekleme salonu açık mı kontrol edilir
                {
                    new FormBekleme().Show(); // Açık değilse açılır
                }

                if (Application.OpenForms["FormCagri"] == null)
                // Doktor paneli açık mı kontrol edilir
                {
                    new FormCagri().Show(); // Açık değilse açılır
                }
            }
            catch (Exception ex) // Genel hata yakalama
            {
                MessageBox.Show("Hata oluştu: " + ex.Message); // Hata mesajı gösterilir
            }
            finally // Her durumda çalışır
            {
                baglanti.Close(); // Veritabanı bağlantısı kapatılır
            }
        }

        private void YazdirFis(string fisMetni) // Fiş yazdırma metodu
        {
            PrintDocument pd = new PrintDocument(); // Yazdırma belgesi oluşturulur

            pd.PrintPage += (sender, e) =>
            {
                e.Graphics.DrawString(
                    fisMetni,
                    new Font("Arial", 12),
                    Brushes.Black,
                    50,
                    50);
                // Fiş yazısı sayfaya çizilir
            };

            PrintDialog printDialog = new PrintDialog(); // Yazıcı seçme penceresi
            printDialog.Document = pd; // Yazdırılacak belge atanır

            if (printDialog.ShowDialog() == DialogResult.OK)
            // Kullanıcı yazdırmayı onaylarsa
            {
                pd.Print(); // Yazdırma işlemi başlatılır
            }
        }

        private void lblSoyad_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dtpDogum_ValueChanged(object sender, EventArgs e)
        {
            dtpDogum.BackColor = Color.FromArgb(192, 255, 255);
        }
    }
}
