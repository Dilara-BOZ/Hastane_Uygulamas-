namespace Final_Ödevi_Dilara_BOZ          // Projenin namespace’i
{
    partial class FormCagri              // FormCagri formunun Designer kısmı
    {
        // Form üzerindeki bileşenlerin tutulduğu container
        private System.ComponentModel.IContainer components = null;

        // Formda kullanılan kontroller
        private System.Windows.Forms.ListBox lstHastalar;   // Hasta listesi
        private System.Windows.Forms.Button btnSonraki;    // Sıradaki hastayı çağıran buton
        private System.Windows.Forms.Button btnOncelikli;  // Öncelikli hasta çağırma butonu
        private System.Windows.Forms.Button btnTamamlandi; // Muayene tamamlandı butonu
        private System.Windows.Forms.Label lblBeklemeSalon;// Bekleme salonu ekranı

        // Form kapatılırken kullanılan kaynakları temizler
        protected override void Dispose(bool disposing)
        {
            // Yönetilen kaynaklar varsa serbest bırakılır
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            // Üst sınıfın Dispose metodu çağrılır
            base.Dispose(disposing);
        }

        // Form üzerindeki kontrollerin oluşturulduğu metot
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCagri));
            this.lstHastalar = new System.Windows.Forms.ListBox();
            this.btnSonraki = new System.Windows.Forms.Button();
            this.btnOncelikli = new System.Windows.Forms.Button();
            this.btnTamamlandi = new System.Windows.Forms.Button();
            this.lblBeklemeSalon = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lstHastalar
            // 
            this.lstHastalar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lstHastalar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lstHastalar.FormattingEnabled = true;
            this.lstHastalar.ItemHeight = 16;
            this.lstHastalar.Location = new System.Drawing.Point(70, 30);
            this.lstHastalar.Name = "lstHastalar";
            this.lstHastalar.Size = new System.Drawing.Size(295, 260);
            this.lstHastalar.TabIndex = 0;
            // 
            // btnSonraki
            // 
            this.btnSonraki.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSonraki.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSonraki.Location = new System.Drawing.Point(70, 368);
            this.btnSonraki.Name = "btnSonraki";
            this.btnSonraki.Size = new System.Drawing.Size(295, 30);
            this.btnSonraki.TabIndex = 1;
            this.btnSonraki.Text = "Sonraki Hastayı Çağır";
            this.btnSonraki.UseVisualStyleBackColor = false;
            this.btnSonraki.Click += new System.EventHandler(this.btnSonraki_Click);
            // 
            // btnOncelikli
            // 
            this.btnOncelikli.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnOncelikli.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOncelikli.Location = new System.Drawing.Point(70, 332);
            this.btnOncelikli.Name = "btnOncelikli";
            this.btnOncelikli.Size = new System.Drawing.Size(295, 30);
            this.btnOncelikli.TabIndex = 2;
            this.btnOncelikli.Text = "Öncelikli Çağrı";
            this.btnOncelikli.UseVisualStyleBackColor = false;
            this.btnOncelikli.Click += new System.EventHandler(this.btnOncelikli_Click);
            // 
            // btnTamamlandi
            // 
            this.btnTamamlandi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnTamamlandi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnTamamlandi.Location = new System.Drawing.Point(70, 404);
            this.btnTamamlandi.Name = "btnTamamlandi";
            this.btnTamamlandi.Size = new System.Drawing.Size(295, 30);
            this.btnTamamlandi.TabIndex = 3;
            this.btnTamamlandi.Text = "Muayene Tamamlandı";
            this.btnTamamlandi.UseVisualStyleBackColor = false;
            this.btnTamamlandi.Click += new System.EventHandler(this.btnTamamlandi_Click);
            // 
            // lblBeklemeSalon
            // 
            this.lblBeklemeSalon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblBeklemeSalon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBeklemeSalon.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBeklemeSalon.Location = new System.Drawing.Point(435, 30);
            this.lblBeklemeSalon.Name = "lblBeklemeSalon";
            this.lblBeklemeSalon.Size = new System.Drawing.Size(295, 264);
            this.lblBeklemeSalon.TabIndex = 4;
            this.lblBeklemeSalon.Text = "Bekleme Salonu";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::Final_Ödevi_Dilara_BOZ.Properties.Resources.Фон_холст;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(469, 296);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(225, 170);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // FormCagri
            // 
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BackgroundImage = global::Final_Ödevi_Dilara_BOZ.Properties.Resources.Фон_холст;
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblBeklemeSalon);
            this.Controls.Add(this.btnTamamlandi);
            this.Controls.Add(this.btnOncelikli);
            this.Controls.Add(this.btnSonraki);
            this.Controls.Add(this.lstHastalar);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormCagri";
            this.Text = "DOKTOR / SEKRETER PANELİ";
            this.Activated += new System.EventHandler(this.FormCagri_Activated);
            this.Load += new System.EventHandler(this.FormCagri_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
