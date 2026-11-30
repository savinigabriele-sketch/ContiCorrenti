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
                lst_nomi.Items.Add(nome[i]);
                lst_nConto.Items.Add(numeroConto[i]);
                lst_Saldo.Items.Add(saldo[i]);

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
            }

        }

        private void btn_punto2_Click(object sender, EventArgs e)
        {
            int nome = Convert.ToInt32(txt_punto2.Text);
            bool trovato = false;

            for (int i = 0; i < nome.Length; i ++ )
            { 
                if (txt_punto2 = nome[i])
                {
                    lbl_risultato2.Text = numeroConto[i] + ", " + saldo[i];
                    trovato = true;
                }
            }

        }
    }
}

