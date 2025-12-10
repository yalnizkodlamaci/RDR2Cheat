using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace UI
{
    public partial class Buy : UserControl
    {
        private int _mesajHakkı;
        public int MesajHakkıDeğeri { get { return _mesajHakkı;  } }
        public Buy()
        {
            InitializeComponent();

            this.SetStyle(ControlStyles.DoubleBuffer |
                      ControlStyles.UserPaint |
                      ControlStyles.AllPaintingInWmPaint,
                      true);
            this.UpdateStyles();
        }

        private T FindControlRecursive<T>(Control parent) where T : Control
        {
            foreach (Control control in parent.Controls)
            {
                if (control is T t)
                {
                    return t;
                }
                T found = FindControlRecursive<T>(control);
                if (found != null)
                {
                    return found;
                }
            }
            return null;
        }

        private async void SatınAl_Click(object sender, EventArgs e)
        {
            HttpClient httpClient = new HttpClient();
            string apiUrl = "http://localhost:5006";
            string cashText = label1.Text.Trim();
            var content = new StringContent(cashText, Encoding.UTF8, "text/plain");
            var response = await httpClient.PatchAsync($"{apiUrl}/SatınAl", content);
            var result = await response.Content.ReadAsStringAsync();
            string[] veriler = result.Split(',');
            int cash = int.Parse(veriler[0].Trim());
            int mesajHakkı = int.Parse(veriler[1].Trim());
            label1.Text = $"CASH = {result}";

            SatınAl.Enabled = false;
            ParaEkle.BackColor = Color.FromArgb(100, 0, 0, 0);
            Form1 anaForm = this.FindForm() as Form1;
            anaForm.GuncelMesajHakkı = mesajHakkı;
        }

        private async void ParaEkle_Click(object sender, EventArgs e)
        {
            HttpClient httpClient = new HttpClient();
            string apiUrl = "http://localhost:5006";
            string cashText = label1.Text.Trim();
            var content = new StringContent(cashText, Encoding.UTF8, "text/plain");
            var response = await httpClient.PatchAsync($"{apiUrl}/ParaEkle", content);
            var result = await response.Content.ReadAsStringAsync();
            label1.Text = $"CASH = {result}";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
