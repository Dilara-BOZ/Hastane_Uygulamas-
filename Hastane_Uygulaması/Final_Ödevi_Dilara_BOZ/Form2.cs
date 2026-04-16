using System;                     // Temel C# sınıfları
using System.Data.SQLite;         // SQLite veritabanı işlemleri
using System.Windows.Forms;       // Windows Form kontrolleri

namespace Final_Ödevi_Dilara_BOZ   // Proje namespace’i
{
    public partial class FormCagri : Form
    {
        SQLiteConnection baglanti; // Veritabanı bağlantı nesnesi
        string yol;                // Veritabanı dosya yolu

        public FormCagri()
        {
            InitializeComponent(); // Form bileşenlerini başlatır
            this.BackgroundImageLayout = ImageLayout.Stretch;

            // Veritabanı dosyasının uygulama klasöründeki yolu alınır
            yol = System.IO.Path.Combine(Application.StartupPath, "klinik.db");

            // SQLite bağlantısı oluşturulur
            baglanti = new SQLiteConnection($"Data Source={yol};Version=3;");
        }

        private void FormCagri_Load(object sender, EventArgs e)
        {
            // Form açıldığında hastalar listeye yüklenir
            HastalariListele();
        }

        // ListBox içinde hem görünen metni hem de hasta Id’sini tutmak için kullanılan sınıf
        private class ListItem
        {
            public int Id { get; set; }      // Hastanın veritabanındaki Id’si
            public string Text { get; set; } // Ekranda gösterilecek metin

            // ListBox’ta Text alanının görünmesini sağlar
            public override string ToString() => Text;
        }

        private void HastalariListele()
        {
            // Liste temizlenir
            lstHastalar.Items.Clear();

            // Veritabanı bağlantısı açılır
            baglanti.Open();

            // Tamamlanmamış hastalar öncelik ve sıraya göre çekilir
            SQLiteCommand cmd = new SQLiteCommand(
                "SELECT Id, Ad, Soyad, Durum, Oncelikli, SiraNo FROM Hastalar WHERE Durum != 'Tamamlandı' ORDER BY Oncelikli DESC, SiraNo ASC",
                baglanti);

            SQLiteDataReader dr = cmd.ExecuteReader();

            while (dr.Read()) // Her hasta için
            {
                int id = dr.GetInt32(0);        // Hasta Id
                string ad = dr.GetString(1);   // Hasta adı
                string soyad = dr.GetString(2);// Hasta soyadı
                int oncelikli = dr.GetInt32(4);// Öncelik durumu
                int sira = dr.GetInt32(5);     // Sıra numarası

                // Listede gösterilecek metin hazırlanır
                string display = $"{sira}. {ad} {soyad} [{(oncelikli == 1 ? "ÖNCELİKLİ" : "NORMAL")}]";

                // Hasta listeye eklenir
                lstHastalar.Items.Add(new ListItem { Id = id, Text = display });
            }

            // Veritabanı bağlantısı kapatılır
            baglanti.Close();
        }

        private void btnSonraki_Click(object sender, EventArgs e)
        {
            // Listede hasta yoksa işlem yapılmaz
            if (lstHastalar.Items.Count == 0) return;

            // Listedeki ilk hasta çağrılır
            CagirHastayi(lstHastalar.Items[0] as ListItem);
        }

        private void btnOncelikli_Click(object sender, EventArgs e)
        {
            // Listedeki hastalar tek tek kontrol edilir
            foreach (ListItem item in lstHastalar.Items)
            {
                baglanti.Open();

                // Hastanın öncelik durumu veritabanından kontrol edilir
                SQLiteCommand cmd = new SQLiteCommand(
                    "SELECT Oncelikli FROM Hastalar WHERE Id=@id",
                    baglanti);

                cmd.Parameters.AddWithValue("@id", item.Id);

                int oncelikli = Convert.ToInt32(cmd.ExecuteScalar());

                baglanti.Close();

                // Öncelikli hasta bulunursa çağrılır
                if (oncelikli == 1)
                {
                    CagirHastayi(item);
                    return;
                }
            }

            // Öncelikli hasta yoksa kullanıcı bilgilendirilir
            MessageBox.Show("Öncelikli hasta bulunamadı!");
        }

        private void CagirHastayi(ListItem hasta)
        {
            // Hasta bilgisi bekleme salonu ekranına yazdırılır
            if (hasta != null)
                lblBeklemeSalon.Text = $"Bekleme Salonu:\n{hasta.Text}";
        }

        private void btnTamamlandi_Click(object sender, EventArgs e)
        {
            // Listeden hasta seçilmediyse uyarı verilir
            if (lstHastalar.SelectedItem == null)
            {
                MessageBox.Show("Tamamlanan hastayı listeden seçin!");
                return;
            }

            // Seçilen hasta alınır
            ListItem hasta = lstHastalar.SelectedItem as ListItem;

            baglanti.Open();

            // Hastanın durumu tamamlandı olarak güncellenir
            SQLiteCommand cmd = new SQLiteCommand(
                "UPDATE Hastalar SET Durum='Tamamlandı' WHERE Id=@id",
                baglanti);

            cmd.Parameters.AddWithValue("@id", hasta.Id);
            cmd.ExecuteNonQuery();

            baglanti.Close();

            // Liste yenilenir
            HastalariListele();

            // Bekleme salonu ekranı sıfırlanır
            lblBeklemeSalon.Text = "Bekleme Salonu";
        }
        private void FormCagri_Activated(object sender, EventArgs e)
        {
            // Form her aktif olduğunda hasta listesi yenilenir
            HastalariListele();
        }
    }
}
