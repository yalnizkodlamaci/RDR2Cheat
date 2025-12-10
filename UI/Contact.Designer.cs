namespace UI
{
    partial class Contact
    {
        /// <summary> 
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Bileşen Tasarımcısı üretimi kod

        /// <summary> 
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            EnjekteEt = new Button();
            textBox1 = new TextBox();
            panel1 = new Panel();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources._20250730_0145_Şık_Y_Logo_simple_compose_01k1c5q78bfq999zbs951ket0z;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(435, 526);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(136, 96);
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // EnjekteEt
            // 
            EnjekteEt.BackColor = Color.Black;
            EnjekteEt.FlatStyle = FlatStyle.Popup;
            EnjekteEt.Font = new Font("Monocraft", 8.999999F, FontStyle.Regular, GraphicsUnit.Point, 162);
            EnjekteEt.Image = Properties.Resources.body;
            EnjekteEt.Location = new Point(355, 427);
            EnjekteEt.Name = "EnjekteEt";
            EnjekteEt.Size = new Size(286, 45);
            EnjekteEt.TabIndex = 12;
            EnjekteEt.Text = "Mesajı Gönder";
            EnjekteEt.UseVisualStyleBackColor = false;
            EnjekteEt.Click += EnjekteEt_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(221, 361);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(533, 23);
            textBox1.TabIndex = 13;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Location = new Point(385, 120);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 213);
            panel1.TabIndex = 15;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sylfaen", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Image = Properties.Resources.body;
            label1.ImageAlign = ContentAlignment.MiddleLeft;
            label1.Location = new Point(798, 21);
            label1.Name = "label1";
            label1.Size = new Size(151, 25);
            label1.TabIndex = 15;
            label1.Text = "Mesaj Hakkı : 0";
            label1.Click += label1_Click;
            // 
            // Contact
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(textBox1);
            Controls.Add(EnjekteEt);
            Controls.Add(pictureBox1);
            Name = "Contact";
            Size = new Size(1011, 659);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button EnjekteEt;
        private TextBox textBox1;
        private Panel panel1;
        private Label label1;
    }
}
