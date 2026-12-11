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

            int passi = 0;
            int distanza = 64;
            Random dado = new Random();

            int numeroDado = dado.Next(1, 7); 

           
            for (int i = 0; i < numeroDado; i++)
            {
                passi++;

                if (passi <= 7)
                {
                    pct_pedina.Left += distanza;
                }

                else if (passi <= 14)
                {
                    pct_pedina.Top -= distanza; 
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        int passi = 0;
        int casellePerRiga = 8;
        int direzione = 1;
        int distanza = 63;

        private void btn_avanza_Click(object sender, EventArgs e)
        {
            passi++;

            if (passi <= 7)
            {
                // Primi 7 clic: va a destra
                pct_pedina.Left += distanza;
            }
            else if (passi <= 14)
            {
                // Dal 8° al 14° clic (altri 7 passi): continua a salire verso l'alto
                pct_pedina.Top -= distanza;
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
