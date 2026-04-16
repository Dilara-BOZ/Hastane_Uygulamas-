using System.Drawing;
// Projenin bulunduğu namespace
namespace Final_Ödevi_Dilara_BOZ
{
    // Form1 sınıfının tasarım kısmı
    partial class Form1
    {
        // Form üzerindeki bileşenleri tutan değişken
        private System.ComponentModel.IContainer components = null;

        // Kullanıcıdan ad bilgisini almak için textbox
        private System.Windows.Forms.TextBox txtAd;

        // Kullanıcıdan soyad bilgisini almak için textbox
        private System.Windows.Forms.TextBox txtSoyad;

        // Kullanıcıdan TCKN bilgisini almak için textbox
        private System.Windows.Forms.TextBox txtTCKN;

        // Doğum tarihi seçimi için DateTimePicker
        private System.Windows.Forms.DateTimePicker dtpDogum;

        // Hastanın sıra alması için buton
        private System.Windows.Forms.Button btnSiraAl;

        // Ad alanının açıklaması için label
        private System.Windows.Forms.Label lblAd;

        // Soyad alanının açıklaması için label
        private System.Windows.Forms.Label lblSoyad;

        // TCKN alanının açıklaması için label
        private System.Windows.Forms.Label lblTCKN;

        // Doğum tarihi alanının açıklaması için label
        private System.Windows.Forms.Label lblDogum;

        // Bellek temizleme metodu
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // Form üzerindeki tüm kontrollerin oluşturulduğu metot
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.txtAd = new System.Windows.Forms.TextBox();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.txtTCKN = new System.Windows.Forms.TextBox();
            this.dtpDogum = new System.Windows.Forms.DateTimePicker();
            this.btnSiraAl = new System.Windows.Forms.Button();
            this.lblAd = new System.Windows.Forms.Label();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.lblTCKN = new System.Windows.Forms.Label();
            this.lblDogum = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtAd
            // 
            this.txtAd.BackColor = System.Drawing.Color.White;
            this.txtAd.Location = new System.Drawing.Point(381, 135);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(200, 20);
            this.txtAd.TabIndex = 0;
            // 
            // txtSoyad
            // 
            this.txtSoyad.BackColor = System.Drawing.Color.White;
            this.txtSoyad.Location = new System.Drawing.Point(381, 185);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(200, 20);
            this.txtSoyad.TabIndex = 1;
            // 
            // txtTCKN
            // 
            this.txtTCKN.BackColor = System.Drawing.Color.White;
            this.txtTCKN.Location = new System.Drawing.Point(381, 235);
            this.txtTCKN.Name = "txtTCKN";
            this.txtTCKN.Size = new System.Drawing.Size(200, 20);
            this.txtTCKN.TabIndex = 2;
            // 
            // dtpDogum
            // 
            this.dtpDogum.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dtpDogum.CalendarTitleBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dtpDogum.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtpDogum.Location = new System.Drawing.Point(381, 285);
            this.dtpDogum.Name = "dtpDogum";
            this.dtpDogum.Size = new System.Drawing.Size(200, 20);
            this.dtpDogum.TabIndex = 3;
            this.dtpDogum.ValueChanged += new System.EventHandler(this.dtpDogum_ValueChanged);
            // 
            // btnSiraAl
            // 
            this.btnSiraAl.BackColor = System.Drawing.Color.White;
            this.btnSiraAl.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSiraAl.Location = new System.Drawing.Point(244, 380);
            this.btnSiraAl.Name = "btnSiraAl";
            this.btnSiraAl.Size = new System.Drawing.Size(300, 35);
            this.btnSiraAl.TabIndex = 4;
            this.btnSiraAl.Text = "Sıra Al";
            this.btnSiraAl.UseVisualStyleBackColor = false;
            this.btnSiraAl.Click += new System.EventHandler(this.btnSiraAl_Click);
            // 
            // lblAd
            // 
            this.lblAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblAd.Image = ((System.Drawing.Image)(resources.GetObject("lblAd.Image")));
            this.lblAd.Location = new System.Drawing.Point(218, 135);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(100, 23);
            this.lblAd.TabIndex = 5;
            this.lblAd.Text = "ADINIZ:";
            // 
            // lblSoyad
            // 
            this.lblSoyad.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSoyad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblSoyad.Image = ((System.Drawing.Image)(resources.GetObject("lblSoyad.Image")));
            this.lblSoyad.Location = new System.Drawing.Point(218, 185);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(100, 23);
            this.lblSoyad.TabIndex = 6;
            this.lblSoyad.Text = "SOYADINIZ:";
            this.lblSoyad.Click += new System.EventHandler(this.lblSoyad_Click);
            // 
            // lblTCKN
            // 
            this.lblTCKN.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTCKN.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblTCKN.Image = ((System.Drawing.Image)(resources.GetObject("lblTCKN.Image")));
            this.lblTCKN.Location = new System.Drawing.Point(218, 235);
            this.lblTCKN.Name = "lblTCKN";
            this.lblTCKN.Size = new System.Drawing.Size(100, 23);
            this.lblTCKN.TabIndex = 7;
            this.lblTCKN.Text = "TCKN:";
            // 
            // lblDogum
            // 
            this.lblDogum.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDogum.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblDogum.Image = ((System.Drawing.Image)(resources.GetObject("lblDogum.Image")));
            this.lblDogum.Location = new System.Drawing.Point(218, 285);
            this.lblDogum.Name = "lblDogum";
            this.lblDogum.Size = new System.Drawing.Size(157, 38);
            this.lblDogum.TabIndex = 8;
            this.lblDogum.Text = "DOĞUM TARİHİNİZ:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label1.Image = ((System.Drawing.Image)(resources.GetObject("label1.Image")));
            this.label1.Location = new System.Drawing.Point(273, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(251, 39);
            this.label1.TabIndex = 9;
            this.label1.Text = "HASTA KAYIT";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::Final_Ödevi_Dilara_BOZ.Properties.Resources.Фон_холст;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(200, 175);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BackgroundImage = global::Final_Ödevi_Dilara_BOZ.Properties.Resources.Фон_холст;
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.txtSoyad);
            this.Controls.Add(this.txtTCKN);
            this.Controls.Add(this.dtpDogum);
            this.Controls.Add(this.btnSiraAl);
            this.Controls.Add(this.lblAd);
            this.Controls.Add(this.lblSoyad);
            this.Controls.Add(this.lblTCKN);
            this.Controls.Add(this.lblDogum);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "HASTA SIRA ALMA";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
