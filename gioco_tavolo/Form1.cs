using System.Windows.Forms;

namespace gioco_tavolo
{
    public partial class Form1 : Form
    {
        Random generatore = new Random();
        int passi = 1;
        int passi1 = 1;
        const int CasellePerRiga = 10;
        int turno = 1;

        Dictionary<int, int> scaleESerpenti = new Dictionary<int, int>()
    {
        // scale
        { 1, 38 },
        { 4, 14 },
        { 9, 31 },
        { 21, 42 },
        { 28, 84 },
        { 51, 67 },
        { 71, 91 },
        { 80, 100 },

        // serpenti
        { 17, 7 },
        { 54, 34 },
        { 62, 19 },
        { 64, 60 },
        { 87, 24 },
        { 93, 73 },
        { 95, 75 },
        { 98, 79 }
    };
        public Form1()
        {
            InitializeComponent();
        }



        private void btn_dado_Click_1(object sender, EventArgs e)
        {

            int numero = generatore.Next(1, 7);
            label1.Text = numero.ToString();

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

            if (turno == 1)
            {
                passi += numero;
                if (passi > 100) passi = 100;

                if (scaleESerpenti.ContainsKey(passi))
                {
                    passi = scaleESerpenti[passi];
                }

                PosizionaPedina(passi, pct_pedina);

                if (passi == 100)
                {
                    MessageBox.Show("Ha vinto il Giocatore 1!");
                    btn_dado.Enabled = false; // Blocca il bottone a fine partita
                }

                turno = 2; // Passa il turno al Giocatore 2
            }
            else
            {
                passi1 += numero;
                if (passi1 > 100) passi1 = 100;

                if (scaleESerpenti.ContainsKey(passi1))
                {
                    passi1 = scaleESerpenti[passi1];
                }

                PosizionaPedina(passi, pct_pedina1);

                if (passi1 == 100)
                {
                    MessageBox.Show("Ha vinto il Giocatore 2!");
                    btn_dado.Enabled = false; // Blocca il bottone a fine partita
                }

                turno = 1; // Torna al Giocatore 1
            }

            passi += numero;


            if (passi > 100)
            {
                passi = 100;
            }


            if (scaleESerpenti.ContainsKey(passi))
            {
                passi = scaleESerpenti[passi];
            }


            PosizionaPedina(passi);


            if (passi == 100)
            {
                MessageBox.Show("Hai vinto!");
            }
        }


        private void PosizionaPedina(int casella, PictureBox pedina)
        {
            int larghezzaCasella = pct_gioco.Width / CasellePerRiga;
            int altezzaCasella = pct_gioco.Height / CasellePerRiga;

            int indice = casella - 1;
            int riga = indice / CasellePerRiga;
            int colonna = indice % CasellePerRiga;

            if (riga % 2 == 1)
            {
                colonna = (CasellePerRiga - 1) - colonna;
            }

            int x = pct_gioco.Left + (colonna * larghezzaCasella) + (larghezzaCasella - pedina.Width) / 2;
            int y = pct_gioco.Top + ((CasellePerRiga - 1 - riga) * altezzaCasella) + (altezzaCasella - pedina.Height) / 2;

            pedina.Location = new Point(x, y);
            pedina.BringToFront();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
           
        }
    }
}
