using System.Drawing.Drawing2D;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace esercizio_array
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int[] saldo = { 11534, -2345, 3451, 127, 45673, -13, 3452 };
        string[] nomi = { "Rossi Mario", "Bianchi Luigi ", "Belli Giulia", "Dotti Fabio", "Merli Gianna", "Zeri Giulio", "Botti Maria" };
        int[] numero = { 11264, 99780, 00342, 03419, 34562, 09887, 02341 };

        private void btn_n1_Click(object sender, EventArgs e)
        {
            lst_nomi.Items.Clear();
            lst_numero.Items.Clear();
            lst_saldo.Items.Clear();
            for (int i = 0; i < nomi.Length; i++)
            {
                lst_nomi.Items.Add(nomi[i]);
                lst_numero.Items.Add(numero[i]);
                lst_saldo.Items.Add(saldo[i]);
            }
        }

        private void btn_n2_Click(object sender, EventArgs e)
        {
            if (lst_nomi.SelectedIndex == -1)
            {
                MessageBox.Show("Seleziona prima un cliente dalla lista.");
                return;
            }

            int i = lst_nomi.SelectedIndex;
            MessageBox.Show(nomi[i] + ": " + numero[i] + ", " + saldo[i]);
        }

        private void btn_n3_Click(object sender, EventArgs e)
        {
            string elenco = "";

            for (int i = 0; i < saldo.Length; i++)
            {
                if (saldo[i] < 0)
                {
                    elenco += nomi[i];
                }
            }

            if (elenco == "")
            {
                MessageBox.Show("Nessun cliente ha il conto in rosso.");
            }
            else
            {
                MessageBox.Show("Clienti con il conto in rosso:" + elenco);
            }
        }

        private void btn_n4_Click(object sender, EventArgs e)
        {
            if (saldo.Length == 0) return;

            double max = saldo[0];
            int posMax = 0;

            for (int i = 1; i < saldo.Length; i++)
            {
                if (saldo[i] > max)
                {
                    max = saldo[i];
                    posMax = i;
                }
            }

            MessageBox.Show("Il cliente con il saldo massimo è: " + nomi[posMax]);
        }

        private void btn_n5_Click(object sender, EventArgs e)
        {
            if (saldo.Length == 0) return;

            double somma = 0;

            for (int i = 0; i < saldo.Length; i++)
            {
                somma = somma + saldo[i];
            }

            double media = somma / saldo.Length;

            MessageBox.Show("La media dei saldi è: " + media.ToString("F2") + " €");
        }

        private void btn_n6_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < saldo.Length - 1; i++)
            {
                for (int j = 0; j < saldo.Length - 1 - i; j++)
                {
                    if (saldo[j] > saldo[j + 1])
                    {

                        double tempSaldo = saldo[j];
                        saldo[j] = saldo[j + 1];
                        saldo[j + 1] = saldo[j];


                        string tempNome = nomi[j];
                        nomi[j] = nomi[j + 1];
                        nomi[j + 1] = tempNome;
                    }
                }
            }


            string elenco = "";
            for (int i = 0; i < nomi.Length; i++)
            {
                elenco += nomi[i] + " (" + saldo[i] + ")\n";
            }

            MessageBox.Show(elenco, "Ordinati per saldo");

        }

        private void button1_Click(object sender, EventArgs e)
        {
            lst_nomi.Items.Clear();
            lst_numero.Items.Clear();
            lst_saldo.Items.Clear();
            for (int i = 0; i < nomi.Length; i++)
            {
                lst_nomi.Items.Add(nomi[i]);
                lst_numero.Items.Add(numero[i]);
                lst_saldo.Items.Add(saldo[i]);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_frecciasu_Click(object sender, EventArgs e)
        {
            if (lst_nomi.SelectedIndex > 0)
            {
                lst_nomi.SelectedIndex--;
            }
        }

        private void btn_frecciagiu_Click(object sender, EventArgs e)
        {
            if (lst_nomi.SelectedIndex < lst_nomi.Items.Count - 1)
            {
                lst_nomi.SelectedIndex++;
            }
        }

        private void btn_conferma_Click(object sender, EventArgs e)
        {
           
        }
    }
}
