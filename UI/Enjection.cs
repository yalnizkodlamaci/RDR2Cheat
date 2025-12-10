using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class Enjection : UserControl
    {
        public Enjection()
        {
            InitializeComponent();
        }


        private void EnjekteEt_Click(object sender, EventArgs e)
        {
            // İlerleme çubuğunu sıfırla
            progressBar1.Value = 0;

            // İlerleme çubuğunu doldurmaya başla
            timer1.Start();
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            // İlerleme çubuğu dolmadıysa
            if (progressBar1.Value < progressBar1.Maximum)
            {
                // Değeri 2 birim artır (Ne kadar hızlı dolacağını interval ve bu değer belirler)
                progressBar1.Value += 2;
            }
            else
            {
                // İlerleme çubuğu dolduğunda sayacı durdur
                timer1.Stop();

                MessageBox.Show("Enjeksiyon Tamamlandı");
            }
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

    }
}
