using System.Drawing.Drawing2D;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace UI
{
    
    public partial class Form1 : Form
    {

        private bool isDragging = false;
        private Point lastCursor;
        private Point lastFormLocation;
        public int GuncelMesajHakký { get; set; } = 0;


        private void icerikYukle(UserControl page)
        {
            panel4.Controls.Clear();

            page.Dock = DockStyle.Fill;
            // KRÝTÝK KONTROL: Eðer Contact kontrolü yüklüyorsa, güncel hakký hemen aktar.
            if (page is Contact contactPage)
            {
                contactPage.MesajHakkýText = $"Mesaj Hakký = {GuncelMesajHakký}";

            }
            panel4.Controls.Add(page);

        }
        public Form1()
        {
            InitializeComponent();

            this.SetStyle(ControlStyles.DoubleBuffer |
                      ControlStyles.UserPaint |
                      ControlStyles.AllPaintingInWmPaint,
                      true);
            this.UpdateStyles();

            SetDoubleBuffered(this.panel4, true);
            SetDoubleBuffered(this.panel1, true);
            SetDoubleBuffered(this.panel2, true);
            
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

            Color renk1 = Color.FromArgb(255, 30, 15, 5);  // Koyu Baþlangýç Rengi
            Color renk2 = Color.FromArgb(255, 120, 45, 10); // Açýk Bitiþ Rengi

            using (LinearGradientBrush brush = new LinearGradientBrush(
                panel1.ClientRectangle,
                renk1,
                renk2,
                LinearGradientMode.Vertical
            ))
            {

                e.Graphics.FillRectangle(brush, panel1.ClientRectangle);
            }
        }

        private void panel1_MouseDown_Drag(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;

                lastCursor = Cursor.Position;
                lastFormLocation = this.Location;
            }
        }

        private void panel1_MouseMove_Drag(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {

                int deltaX = Cursor.Position.X - lastCursor.X;
                int deltaY = Cursor.Position.Y - lastCursor.Y;


                this.Location = new Point(lastFormLocation.X + deltaX, lastFormLocation.Y + deltaY);

            }
        }


        private void panel1_MouseUp_Drag(object sender, MouseEventArgs e)
        {
            isDragging = false;

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            Color renk1 = Color.FromArgb(255, 30, 15, 5);
            Color renk2 = Color.FromArgb(255, 120, 45, 10);

            using (LinearGradientBrush brush = new LinearGradientBrush(panel2.ClientRectangle, renk1, renk2, LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(brush, panel2.ClientRectangle);
            }
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            icerikYukle(new Enjection());
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {
            icerikYukle(new Buy());
        }

        private void pictureBox16_Click(object sender, EventArgs e)
        {
            icerikYukle(new DefenderBlocker());
        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {
            icerikYukle(new UserDetail());
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            icerikYukle(new Contact());
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        public static void SetDoubleBuffered(System.Windows.Forms.Control c, bool value)
        {
            // Yansýtma (Reflection) kullanarak gizli DoubleBuffered özelliðini ayarlar.
            System.Reflection.PropertyInfo pi = typeof(System.Windows.Forms.Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

            if (pi != null)
            {
                pi.SetValue(c, value, null);
            }
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
