namespace UI
{
    partial class Buy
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
            panel4 = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            ParaEkle = new Button();
            SatınAl = new Button();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel4
            // 
            panel4.BackColor = Color.Black;
            panel4.BackgroundImageLayout = ImageLayout.Stretch;
            panel4.Controls.Add(pictureBox1);
            panel4.Controls.Add(label1);
            panel4.Controls.Add(ParaEkle);
            panel4.Controls.Add(SatınAl);
            panel4.Location = new Point(-7, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(1025, 659);
            panel4.TabIndex = 12;
            panel4.Paint += panel4_Paint;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources._20250730_0145_Şık_Y_Logo_simple_compose_01k1c5q78bfq999zbs951ket0z;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(442, 526);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(136, 96);
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Image = Properties.Resources.body;
            label1.Location = new Point(458, 159);
            label1.Name = "label1";
            label1.Size = new Size(93, 22);
            label1.TabIndex = 14;
            label1.Text = "CASH : 0";
            label1.Click += label1_Click;
            // 
            // ParaEkle
            // 
            ParaEkle.BackColor = Color.Black;
            ParaEkle.FlatStyle = FlatStyle.Popup;
            ParaEkle.Font = new Font("Monocraft", 8.999999F, FontStyle.Regular, GraphicsUnit.Point, 162);
            ParaEkle.Image = Properties.Resources.body;
            ParaEkle.Location = new Point(573, 475);
            ParaEkle.Name = "ParaEkle";
            ParaEkle.Size = new Size(173, 45);
            ParaEkle.TabIndex = 13;
            ParaEkle.Text = "Para Ekle";
            ParaEkle.UseVisualStyleBackColor = false;
            ParaEkle.Click += ParaEkle_Click;
            // 
            // SatınAl
            // 
            SatınAl.BackColor = Color.Black;
            SatınAl.FlatStyle = FlatStyle.Popup;
            SatınAl.Font = new Font("Monocraft", 8.999999F, FontStyle.Regular, GraphicsUnit.Point, 162);
            SatınAl.Image = Properties.Resources.body;
            SatınAl.Location = new Point(285, 475);
            SatınAl.Name = "SatınAl";
            SatınAl.Size = new Size(173, 45);
            SatınAl.TabIndex = 3;
            SatınAl.Text = "Satın Al";
            SatınAl.UseVisualStyleBackColor = false;
            SatınAl.Click += SatınAl_Click;
            // 
            // Buy
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel4);
            Name = "Buy";
            Size = new Size(1011, 659);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel4;
        private Button SatınAl;
        private Button ParaEkle;
        private Label label1;
        private PictureBox pictureBox1;
    }
}
