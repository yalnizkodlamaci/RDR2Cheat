namespace UI
{
    partial class Enjection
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
            components = new System.ComponentModel.Container();
            timer1 = new System.Windows.Forms.Timer(components);
            EnjekteEt = new Button();
            progressBar1 = new ProgressBar();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // EnjekteEt
            // 
            EnjekteEt.BackColor = Color.Black;
            EnjekteEt.FlatStyle = FlatStyle.Popup;
            EnjekteEt.Font = new Font("Monocraft", 8.999999F, FontStyle.Regular, GraphicsUnit.Point, 162);
            EnjekteEt.Image = Properties.Resources.body;
            EnjekteEt.Location = new Point(339, 251);
            EnjekteEt.Name = "EnjekteEt";
            EnjekteEt.Size = new Size(286, 45);
            EnjekteEt.TabIndex = 8;
            EnjekteEt.Text = "Enjekte Et";
            EnjekteEt.UseVisualStyleBackColor = false;
            EnjekteEt.Click += EnjekteEt_Click;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(66, 367);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(802, 24);
            progressBar1.TabIndex = 9;
            progressBar1.Click += progressBar1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources._20250730_0145_Şık_Y_Logo_simple_compose_01k1c5q78bfq999zbs951ket0z;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(435, 526);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(136, 96);
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // Enjection
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            Controls.Add(pictureBox1);
            Controls.Add(progressBar1);
            Controls.Add(EnjekteEt);
            Name = "Enjection";
            Size = new Size(1011, 659);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        private Button EnjekteEt;
        private ProgressBar progressBar1;
        private PictureBox pictureBox1;
    }
}
