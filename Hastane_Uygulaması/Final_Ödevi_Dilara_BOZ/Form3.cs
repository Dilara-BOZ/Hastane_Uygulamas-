using System;                     // Temel C# sınıfları için
using System.Data.SQLite;         // SQLite veritabanı işlemleri için
using System.Linq;                // LINQ işlemleri için
using System.Windows.Forms;       // Windows Form kontrolleri için

namespace Final_Ödevi_Dilara_BOZ   // Projenin namespace’i
{
    public partial class FormBekleme : Form
    {
        SQLiteConnection baglanti; // Veritabanı bağlantısı
        string yol;                // Veritabanı dosya yolu
        Timer timer = new Timer(); // Otomatik yenileme için timer

        public FormBekleme()
        {
            InitializeComponent(); // Form bileşenlerini başlatır
            this.BackgroundImageLayout = ImageLayout.Stretch;

            // Veritabanı dosyasının uygulama klasöründeki yolunu alır
            yol = System.IO.Path.Combine(Application.StartupPath, "klinik.db");

            // SQLite bağlantı cümlesi oluşturulur
            baglanti = new SQLiteConnection($"Data Source={yol};Version=3;");

            // Timer ayarları (3 saniyede bir yenileme)
            timer.Interval = 3000;
            timer.Tick += Timer_Tick; // Timer çalıştığında yapılacak işlem
            timer.Start();            // Timer başlatılır
        }

        private void FormBekleme_Load(object sender, EventArgs e)
        {
            // Form açıldığında ilk verileri yükler
            Yenile();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            // Her timer tetiklendiğinde verileri yeniler
            Yenile();
        }

        private void Yenile()
        {
            // Önce eski liste temizlenir
            lstSon5.Items.Clear();

            // Veritabanı bağlantısı açılır
            baglanti.Open();

            // 🔹 En öndeki (çağrılacak) hastayı getirir
            SQLiteCommand cmdCagri = new SQLiteCommand(
                "SELECT Ad, Soyad, SiraNo, KayitTarihi, Oncelikli FROM Hastalar WHERE Durum != 'Tamamlandı' ORDER BY SiraNo ASC LIMIT 1",
                baglanti);

            SQLiteDataReader drCagri = cmdCagri.ExecuteReader();

            if (drCagri.Read()) // Eğer kayıt varsa
            {
                string ad = drCagri.GetString(0);      // Hasta adı
                string soyad = drCagri.GetString(1);   // Hasta soyadı
                int sira = drCagri.GetInt32(2);        // Sıra numarası
                string saat = DateTime.Parse(drCagri.GetString(3)).ToString("HH:mm:ss"); // Kayıt saati
                bool oncelikli = drCagri.GetInt32(4) == 1; // Öncelik durumu

                // Ekranda çağrılan hasta bilgileri gösterilir
                lblCagri.Text = $"Çağrılan Hasta:\n{ad} {soyad}\nSıra No: {sira}\nSaat: {saat}\n{(oncelikli ? "ÖNCELİKLİ" : "NORMAL")}";
            }
            else
            {
                // Bekleyen hasta yoksa
                lblCagri.Text = "Çağrılan Hasta: Yok";
            }

            drCagri.Close(); // DataReader kapatılır

            // 🔹 Bekleyen toplam kişi sayısını hesaplar
            SQLiteCommand cmdBekleyen = new SQLiteCommand(
                "SELECT COUNT(*) FROM Hastalar WHERE Durum != 'Tamamlandı'", baglanti);

            int bekleyen = Convert.ToInt32(cmdBekleyen.ExecuteScalar());

            // Bekleyen kişi sayısı ekranda gösterilir
            lblBekleyen.Text = $"Bekleyen Kişi Sayısı: {bekleyen}";

            // 🔹 Sıradaki ilk 5 hastayı getirir
            SQLiteCommand cmdSon5 = new SQLiteCommand(
                "SELECT Ad, Soyad, SiraNo, Oncelikli FROM Hastalar WHERE Durum != 'Tamamlandı' ORDER BY SiraNo ASC LIMIT 5",
                baglanti);

            SQLiteDataReader drSon5 = cmdSon5.ExecuteReader();

            while (drSon5.Read()) // İlk 5 hasta listeye eklenir
            {
                int sira = drSon5.GetInt32(2);        // Sıra numarası
                string ad = drSon5.GetString(0);     // Ad
                string soyad = drSon5.GetString(1);  // Soyad
                bool oncelikli = drSon5.GetInt32(3) == 1; // Öncelik durumu

                // Listeye yazdırılır
                lstSon5.Items.Add($"{sira}. {ad} {soyad} {(oncelikli ? "(ÖNCELİKLİ)" : "")}");
            }

            drSon5.Close();   // DataReader kapatılır
            baglanti.Close(); // Veritabanı bağlantısı kapatılır
        }

        private void lstSon5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
