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


        //RIEMPIMENTO ARRAY\\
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
            // Inserisco i dati degli array nelle ListBox\\
            for (int i = 0; i < nome.Length; i++)
            {
                lst_nomi.Items.Add((i) + ". " + nome[i]);
                lst_nConto.Items.Add((i) + ". " + numeroConto[i]);
                lst_Saldo.Items.Add((i) + ". " + saldo[i]);
            }
            
        }

        
        private void btn_punto1_Click(object sender, EventArgs e)
        {
            // Prende il numero inserito dall'utente\\
            int numero = Convert.ToInt32(txt_punto1.Text);

            bool trovato = false;

            // Cerca il numero di conto nell'array\\
            for (int i = 0; i < numeroConto.Length; i++)
            {
                if (numero == numeroConto[i])
                {
                   //Scrivo il nome e il saldo corrispondente al conto nella label del risultato\\
                    lbl_risultato1.Text = nome[i] + ", " + saldo[i];
                    trovato = true;
                }
            }

            // Se non trova il conto mostra un messagge box\\
            if (trovato == false)
            {
                MessageBox.Show("Numero di conto inesistente!");
                txt_punto1.Clear();
            }

            txt_punto1.Clear();
        }
        
        private void btn_punto2_Click(object sender, EventArgs e)
        {
            // Prende il nome inserito dall'utente\\
            string nomeCliente = txt_punto2.Text;

            //Creo una variabile d'appoggio per verificare se trovo il nome\\
            bool trovato = false;

            // Scorro l'array cercandoci il nome\\ 
            for (int i = 0; i < nome.Length; i++)
            {
                if (nomeCliente == nome[i])
                {
                    //Quando trovo la corrispondenza scrivo nella label del risultato il numero del conto  eil saldo corrispondente al nome usando la posizione.\\
                    lbl_risultato2.Text = numeroConto[i] + ", " + saldo[i];
                    trovato = true;
                }
            }

            // Se non trova il cliente mostra un messagge box\\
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

            // CScorro l'array e verifico se il saldo in posizione i è negativo\\
            for (int i = 0; i < saldo.Length; i++)
            {
                if (saldo[i] < 0)
                {
                    lbl_risultato3.Text += nome[i] + "\n";
                    trovato = true;
                }
            }

            // Se non ci sono saldi negativi mostra un messagge box\\
            if (trovato == false)
            {
                MessageBox.Show("Non ci sono propietari di conti in rosso");
            }
        }
        
        private void btn_punto4_Click(object sender, EventArgs e)
        {
            string contestatarioMax = "";
            int saldoMassimo = 0;

            //Scorro l'array dei saldi e cerco il massimo\\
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

            // Mostra il proprietario con il saldo massimo\\
            lbl__risultato4.Text = "Propietario saldo massimmo \n" + contestatarioMax;
        }
        
        private void btn_punto5_Click(object sender, EventArgs e)
        {   
            int somma = 0;

            //Calcola la somma di tutti i saldi\\
            for (int i = 0; i < saldo.Length; i++)
            {
                somma += saldo[i];
            }

            // Calcola la media dei saldi\\
            float media = somma / saldo.Length;

            lbl_risultato5.Text = "Media saldi:\n" + media;
        }
        


        private void btn_punto6_Click(object sender, EventArgs e)
        {



        }


        private void btn_modficaDati_Click(object sender, EventArgs e)
        {
            // CONTROLLO CHE SIANO STATI COMPILATI TUTTI I CAMPI \\
            if (txt_posizioneNome.Text == "" ||
                txt_nomeInserito.Text == "" ||
                txt_posizioneNumeroConto.Text == "" ||
                txt_numeroContoInserito.Text == "" ||
                txt_posizioneSaldo.Text == "" ||
                txt_saldoInserito.Text == "")
            {
                MessageBox.Show("Compila tutti i campi prima di procedere!");
            }

            int posizioneModificata1 = Convert.ToInt32(txt_posizioneNome.Text);
            int posizioneModificata2 = Convert.ToInt32(txt_posizioneNumeroConto.Text);
            int posizioneModificata3 = Convert.ToInt32(txt_posizioneSaldo.Text);

            int numeroContoNuovo = Convert.ToInt32(txt_numeroContoInserito.Text);
            int saldoNuovo = Convert.ToInt32(txt_saldoInserito.Text);
            string nomeNuovo = txt_nomeInserito.Text;

            // CONTROLLO CHE LE POSIZIONI INSERITE NON SIANO NEGATIVE E CHE NON SIANO MAGGIORI DELLA LUNGHEZZA DEGLLI ARRAY\\
            if (posizioneModificata1 < 0 || posizioneModificata1 > nome.Length ||
                posizioneModificata2 < 0 || posizioneModificata2 > numeroConto.Length ||
                posizioneModificata3 < 0 || posizioneModificata3 > saldo.Length)
            {
                MessageBox.Show("Una delle posizioni inserite è inesistente");            
            }

            // MODIFICO L'ARRAY DEI NOMI\\
            nome[posizioneModificata1] = nomeNuovo;
            lst_nomi.Items[posizioneModificata1] = posizioneModificata1 + ". " + nomeNuovo;

            // MODIFICO L'ARRAY DEI NUMERI DEL CONTO\\
            numeroConto[posizioneModificata2] = numeroContoNuovo;
            lst_nConto.Items[posizioneModificata2] = posizioneModificata2 + ". " + numeroContoNuovo;

            // MODIFICO L'ARRAY DEI SALDI\\
            saldo[posizioneModificata3] = saldoNuovo;
            lst_Saldo.Items[posizioneModificata3] = posizioneModificata3 + ". " + saldoNuovo;

            // SVUOTO LE TEXTBOX\\
            txt_nomeInserito.Clear();
            txt_saldoInserito.Clear();
            txt_numeroContoInserito.Clear();
            txt_posizioneNome.Clear();
            txt_posizioneNumeroConto.Clear();
            txt_posizioneSaldo.Clear();
        }

    }

}

