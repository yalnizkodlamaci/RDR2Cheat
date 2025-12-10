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
    public partial class Contact : UserControl
    {
        public Contact()
        {
            InitializeComponent();
        }

        public string MesajHakkıText { get { return label1.Text; } set { label1.Text = value; } }
        private async void EnjekteEt_Click(object sender, EventArgs e)
        {

            const string apıKey = "https://localhost:5006";
            string sendMessage = textBox1.Text;

            HttpClient connection = new HttpClient();


            //Dataya Mesaj Kaydetmek
            var content = new StringContent(sendMessage, Encoding.UTF8, "text/plain");
            var response = await connection.PostAsync($"{apıKey}/Mesaj", content);
            

            //Kullanıcının Satın Alıp - Almadığını Kontrol Etmek.
            var purchaseResponse = await connection.GetAsync($"{apıKey}/PurchaseStatus");
            var purchaseResult = await purchaseResponse.Content.ReadAsStringAsync();
            bool isPurchase = bool.Parse(purchaseResult);



            Label label = new Label();
            label.Location = new Point(10, 10);

            if (isPurchase == true)
            {
                label.Text = "Mesaj Başarıyla Gönderildi.";
                label.Controls.Add(label);


            }
            else
            {
                label.Text = "Satın Almadan Mesaj Gönderemezsiniz.";
                label.Controls.Add(label);
            }






        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
