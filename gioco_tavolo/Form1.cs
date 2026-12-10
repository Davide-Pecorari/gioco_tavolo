using System.Windows.Forms;

namespace gioco_tavolo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        Random generatore = new Random();
        private void btn_dado_Click_1(object sender, EventArgs e)
        {

            int numero = generatore.Next(1, 7);
            label1.Text = numero.ToString();
            // Cambia l'immagine dentro pictureBox1 in base al numero uscito
            switch (numero)
            {
                case 1:
                    pictureBox2.Image = Properties.Resources.dice1;
                    break;
                case 2:
                    pictureBox2.Image = Properties.Resources.dice2;
                    break;
                case 3:
                    pictureBox2.Image = Properties.Resources.dice3;
                    break;
                case 4:
                    pictureBox2.Image = Properties.Resources.dice4;
                    break;
                case 5:
                    pictureBox2.Image = Properties.Resources.dice5;
                    break;
                case 6:
                    pictureBox2.Image = Properties.Resources.dice6;
                    break;
            }
        }

       
      


        /*<private void button2_Click(object sender, EventArgs e)
        {




            int passo = 10;


            if (pictureBox2.Right + passo <= button2.Right)
            {
                pictureBox2.Left += passo;
            }
            else
            {

                pictureBox2.Left = button2.Right - pictureBox2.Width;
                MessageBox.Show("Traguardo raggiunto!");
            }
        }*/
    }
}
