namespace Final_Ödevi_Dilara_BOZ       // Projenin namespace’i
{
    partial class FormBekleme         // FormBekleme sınıfının Designer kısmı
    {
        // Form üzerinde kullanılan bileşenlerin tutulduğu container
        private System.ComponentModel.IContainer components = null;

        // Formda kullanılan label ve listbox kontrolleri
        private System.Windows.Forms.Label lblCagri;     // Çağrılan hasta bilgisi
        private System.Windows.Forms.Label lblBekleyen;  // Bekleyen kişi sayısı
        private System.Windows.Forms.ListBox lstSon5;    // Son 5 hasta listesi

        // Form kapatılırken kullanılan kaynakları temizler
        protected override void Dispose(bool disposing)
        {
            // Eğer yönetilen kaynaklar varsa serbest bırakılır
            if (disposing && (components != null))
                components.Dispose();

            // Üst sınıfın Dispose metodu çağrılır
            base.Dispose(disposing);
        }

        // Form üzerindeki tüm kontrollerin oluşturulduğu metot
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormBekleme));
            this.lblCagri = new System.Windows.Forms.Label();
            this.lblBekleyen = new System.Windows.Forms.Label();
            this.lstSon5 = new System.Windows.Forms.ListBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCagri
            // 
            this.lblCagri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblCagri.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCagri.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCagri.Location = new System.Drawing.Point(70, 27);
            this.lblCagri.Name = "lblCagri";
            this.lblCagri.Size = new System.Drawing.Size(295, 264);
            this.lblCagri.TabIndex = 0;
            this.lblCagri.Text = "Çağrılan Hasta:";
            // 
            // lblBekleyen
            // 
            this.lblBekleyen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblBekleyen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBekleyen.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBekleyen.Location = new System.Drawing.Point(70, 346);
            this.lblBekleyen.Name = "lblBekleyen";
            this.lblBekleyen.Size = new System.Drawing.Size(295, 49);
            this.lblBekleyen.TabIndex = 1;
            this.lblBekleyen.Text = "Bekleyen Kişi Sayısı:";
            // 
            // lstSon5
            // 
            this.lstSon5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lstSon5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lstSon5.FormattingEnabled = true;
            this.lstSon5.ItemHeight = 16;
            this.lstSon5.Location = new System.Drawing.Point(435, 27);
            this.lstSon5.Name = "lstSon5";
            this.lstSon5.Size = new System.Drawing.Size(295, 260);
            this.lstSon5.TabIndex = 2;
            this.lstSon5.SelectedIndexChanged += new System.EventHandler(this.lstSon5_SelectedIndexChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::Final_Ödevi_Dilara_BOZ.Properties.Resources.Фон_холст;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(482, 293);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(205, 164);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // FormBekleme
            // 
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BackgroundImage = global::Final_Ödevi_Dilara_BOZ.Properties.Resources.Фон_холст;
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblCagri);
            this.Controls.Add(this.lblBekleyen);
            this.Controls.Add(this.lstSon5);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormBekleme";
            this.Text = "BEKLEME SALONU";
            this.Load += new System.EventHandler(this.FormBekleme_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
