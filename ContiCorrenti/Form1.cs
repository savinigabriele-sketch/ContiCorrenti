using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ContiCorrenti
{
    public partial class Form1 : Form
    {
        string[] nome = new string[]
            {
        "Rossi Mario", "Bianchi Luigi", "Belli Giulia",
        "Dotti Fabio", "Merli Gianna", "Zeri Giulio", "Botti Maria"
            };

        int[] numeroConto = new int[]
        {
        11264, 99780, 00322, 03419, 34562, 09887, 02341
        };

        int[] saldo = new int[]
        {
        11524, -2345, 3451, 127, 45673, -13, 3452
        };

        //------------------------

        public Form1()
        {
            InitializeComponent();
        }

        private void btn_invioDati_Click_1(object sender, EventArgs e)
        {

            for (int i = 0; i < nome.Length; i++)
            {
               
                lst_nomi.Items.Add((i + 1) + ". " + nome[i]);
                lst_nConto.Items.Add((i + 1) + ". " + numeroConto[i]);
                lst_Saldo.Items.Add((i + 1) + ". " + saldo[i]);

            }

        }

        private void btn_punto1_Click(object sender, EventArgs e)
        {


            int numero = Convert.ToInt32(txt_punto1.Text);

            bool trovato = false;

            for (int i = 0; i < numeroConto.Length; i++)
            {
                if (numero == numeroConto[i])
                {

                    lbl_risultato1.Text = nome[i] + ", " + saldo[i];
                    trovato = true;

                }
            }

            if (trovato == false)
            {
                MessageBox.Show("Numero di conto inesistente!");
                txt_punto1.Clear();
            }
            txt_punto1.Clear();

        }

        private void btn_punto2_Click(object sender, EventArgs e)
        {
            string nomeCliente = txt_punto2.Text;

            bool trovato = false;

            for (int i = 0; i < nome.Length; i++)
            {
                if (nomeCliente == nome[i])
                {
                    lbl_risultato2.Text = numeroConto[i] + ", " + saldo[i];
                    trovato = true;
                }
            }

            if (trovato == false)
            {
                MessageBox.Show("Cliente inesistente!");
                txt_punto2.Clear();
            }
            txt_punto2.Clear();
        }

        private void btn_punto3_Click(object sender, EventArgs e)
        {
            lbl_risultato3.Text = "Proprietari di conti in rosso:\n";
            bool trovato = false;

            for (int i = 0; i < saldo.Length; i++)
            {
                if (saldo[i] < 0)
                {
                    lbl_risultato3.Text += nome[i] + "\n";
                    trovato = true;
                }
            }
            if (trovato == false)
            {

                MessageBox.Show("Non ci sono propietari di conti in rosso");

            }
        }

        private void btn_punto4_Click(object sender, EventArgs e)
        {
            string contestatarioMax = "";
            int saldoMassimo = 0;

            for (int i = 0; i < saldo.Length; i++)
            {
                if (i == 0)
                {
                    saldoMassimo = saldo[i];
                    contestatarioMax = nome[i];
                }
                else if (saldo[i] > saldoMassimo)
                {
                    saldoMassimo = saldo[i];
                    contestatarioMax = nome[i];
                }
            }

            lbl__risultato4.Text = "Propietario saldo massimmo \n" + contestatarioMax;
        }

        private void btn_punto5_Click(object sender, EventArgs e)
        {
            int somma = 0;

            for (int i = 0; i < saldo.Length; i++)
            {
                somma += saldo[i];
            }

            float media = somma / saldo.Length;

            lbl_risultato5.Text = "Media saldi:\n" + media;
        }

        private void btn_punto6_Click(object sender, EventArgs e)
        {



        }

        private void btn_modificaDati_Click(object sender, EventArgs e)
        {
            if (txt_inserisciNome.Text == "" ||
            txt_nomeInserito.Text == "" ||
            txt_inserisciNumeroConto.Text == "" ||
            txt_numeroContoInserito.Text == "" ||
            txt_inserisciSaldo.Text == "" ||
            txt_saldoInserito.Text == "")
            {
                MessageBox.Show("Compila tutti i campi prima di procedere!");
            }
            int posizione = -1;

            for (int i = 0; i < nome.Length; i++)
            {
                if (nome[i] == txt_inserisciNome.Text ||
                    numeroConto[i].ToString() == txt_inserisciNumeroConto.Text ||
                    saldo[i].ToString() == txt_inserisciSaldo.Text)
                {
                    posizione = i;
                }
            }

            if (posizione != -1)
            {
                if (txt_nomeInserito.Text != "")
                {
                    nome[posizione] = txt_nomeInserito.Text;
                }

                if (txt_numeroContoInserito.Text != "")
                {
                    numeroConto[posizione] = Convert.ToInt32(txt_numeroContoInserito.Text);
                }

                if (txt_saldoInserito.Text != "")
                {
                    saldo[posizione] = Convert.ToInt32(txt_saldoInserito.Text);
                }

                lst_nomi.Items.Clear();
                lst_nConto.Items.Clear();
                lst_Saldo.Items.Clear();

                for (int i = 0; i < nome.Length; i++)
                {
                    lst_nomi.Items.Add(nome[i]);
                    lst_nConto.Items.Add(numeroConto[i].ToString("D5"));
                    lst_Saldo.Items.Add(saldo[i]);
                }
            }
            else
            {
                MessageBox.Show("Cliente non trovato!");
            }
        }
    }

}

