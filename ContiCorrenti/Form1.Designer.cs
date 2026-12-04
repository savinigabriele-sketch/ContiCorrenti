namespace ContiCorrenti
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_invioDati = new System.Windows.Forms.Button();
            this.lst_nomi = new System.Windows.Forms.ListBox();
            this.lst_nConto = new System.Windows.Forms.ListBox();
            this.lst_Saldo = new System.Windows.Forms.ListBox();
            this.lbl_nomi = new System.Windows.Forms.Label();
            this.lbl_numeriConto = new System.Windows.Forms.Label();
            this.lbl_saldi = new System.Windows.Forms.Label();
            this.lbl_titolo = new System.Windows.Forms.Label();
            this.btn_punto1 = new System.Windows.Forms.Button();
            this.btn_punto2 = new System.Windows.Forms.Button();
            this.btn_punto3 = new System.Windows.Forms.Button();
            this.btn_punto4 = new System.Windows.Forms.Button();
            this.btn_punto5 = new System.Windows.Forms.Button();
            this.btn_punto6 = new System.Windows.Forms.Button();
            this.lbl_punto2 = new System.Windows.Forms.Label();
            this.lbl_punto3 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lbl_punto1 = new System.Windows.Forms.Label();
            this.txt_punto1 = new System.Windows.Forms.TextBox();
            this.lbl_risultato1 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txt_punto2 = new System.Windows.Forms.TextBox();
            this.lbl_risultato2 = new System.Windows.Forms.Label();
            this.lbl_risultato3 = new System.Windows.Forms.Label();
            this.lbl__risultato4 = new System.Windows.Forms.Label();
            this.lbl_risultato5 = new System.Windows.Forms.Label();
            this.lbl_risultato6 = new System.Windows.Forms.Label();
            this.btn_modficaDati = new System.Windows.Forms.Button();
            this.txt_posizioneNumeroConto = new System.Windows.Forms.TextBox();
            this.txt_posizioneSaldo = new System.Windows.Forms.TextBox();
            this.lbl_inserisciNumeroConto = new System.Windows.Forms.Label();
            this.lbl_inserisciSaldo = new System.Windows.Forms.Label();
            this.txt_posizioneNome = new System.Windows.Forms.TextBox();
            this.lbl_inserisciNome = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_nomeInserito = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_numeroContoInserito = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_saldoInserito = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btn_invioDati
            // 
            this.btn_invioDati.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_invioDati.Font = new System.Drawing.Font("Perpetua Titling MT", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_invioDati.Location = new System.Drawing.Point(833, 109);
            this.btn_invioDati.Name = "btn_invioDati";
            this.btn_invioDati.Size = new System.Drawing.Size(228, 83);
            this.btn_invioDati.TabIndex = 0;
            this.btn_invioDati.Text = "VIUSALIIZA DATI INIZIALI";
            this.btn_invioDati.UseVisualStyleBackColor = false;
            this.btn_invioDati.Click += new System.EventHandler(this.btn_invioDati_Click_1);
            // 
            // lst_nomi
            // 
            this.lst_nomi.BackColor = System.Drawing.Color.SkyBlue;
            this.lst_nomi.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lst_nomi.FormattingEnabled = true;
            this.lst_nomi.Location = new System.Drawing.Point(105, 109);
            this.lst_nomi.Name = "lst_nomi";
            this.lst_nomi.Size = new System.Drawing.Size(129, 95);
            this.lst_nomi.TabIndex = 1;
            // 
            // lst_nConto
            // 
            this.lst_nConto.BackColor = System.Drawing.Color.SkyBlue;
            this.lst_nConto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lst_nConto.FormattingEnabled = true;
            this.lst_nConto.Location = new System.Drawing.Point(358, 109);
            this.lst_nConto.Name = "lst_nConto";
            this.lst_nConto.Size = new System.Drawing.Size(134, 95);
            this.lst_nConto.TabIndex = 2;
            // 
            // lst_Saldo
            // 
            this.lst_Saldo.BackColor = System.Drawing.Color.SkyBlue;
            this.lst_Saldo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lst_Saldo.FormattingEnabled = true;
            this.lst_Saldo.Location = new System.Drawing.Point(626, 109);
            this.lst_Saldo.Name = "lst_Saldo";
            this.lst_Saldo.Size = new System.Drawing.Size(126, 95);
            this.lst_Saldo.TabIndex = 3;
            // 
            // lbl_nomi
            // 
            this.lbl_nomi.AutoSize = true;
            this.lbl_nomi.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.lbl_nomi.Location = new System.Drawing.Point(140, 70);
            this.lbl_nomi.Name = "lbl_nomi";
            this.lbl_nomi.Size = new System.Drawing.Size(75, 24);
            this.lbl_nomi.TabIndex = 4;
            this.lbl_nomi.Text = "NOMI[]";
            // 
            // lbl_numeriConto
            // 
            this.lbl_numeriConto.AutoSize = true;
            this.lbl_numeriConto.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.lbl_numeriConto.Location = new System.Drawing.Point(364, 70);
            this.lbl_numeriConto.Name = "lbl_numeriConto";
            this.lbl_numeriConto.Size = new System.Drawing.Size(181, 24);
            this.lbl_numeriConto.TabIndex = 5;
            this.lbl_numeriConto.Text = "NUMERI CONTO[]";
            // 
            // lbl_saldi
            // 
            this.lbl_saldi.AutoSize = true;
            this.lbl_saldi.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_saldi.Location = new System.Drawing.Point(653, 70);
            this.lbl_saldi.Name = "lbl_saldi";
            this.lbl_saldi.Size = new System.Drawing.Size(90, 24);
            this.lbl_saldi.TabIndex = 6;
            this.lbl_saldi.Text = "SALDO[]";
            // 
            // lbl_titolo
            // 
            this.lbl_titolo.AutoSize = true;
            this.lbl_titolo.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_titolo.Location = new System.Drawing.Point(361, 9);
            this.lbl_titolo.Name = "lbl_titolo";
            this.lbl_titolo.Size = new System.Drawing.Size(321, 42);
            this.lbl_titolo.TabIndex = 7;
            this.lbl_titolo.Text = "CONTI BANCARI";
            // 
            // btn_punto1
            // 
            this.btn_punto1.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_punto1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_punto1.Location = new System.Drawing.Point(83, 360);
            this.btn_punto1.Name = "btn_punto1";
            this.btn_punto1.Size = new System.Drawing.Size(140, 66);
            this.btn_punto1.TabIndex = 16;
            this.btn_punto1.Text = "Clicca per visualizzare nome e saldo";
            this.btn_punto1.UseVisualStyleBackColor = false;
            this.btn_punto1.Click += new System.EventHandler(this.btn_punto1_Click);
            // 
            // btn_punto2
            // 
            this.btn_punto2.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_punto2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_punto2.Location = new System.Drawing.Point(258, 360);
            this.btn_punto2.Name = "btn_punto2";
            this.btn_punto2.Size = new System.Drawing.Size(116, 66);
            this.btn_punto2.TabIndex = 17;
            this.btn_punto2.Text = "Clicca per visualizzare saldo e numero del conto";
            this.btn_punto2.UseVisualStyleBackColor = false;
            this.btn_punto2.Click += new System.EventHandler(this.btn_punto2_Click);
            // 
            // btn_punto3
            // 
            this.btn_punto3.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_punto3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_punto3.Location = new System.Drawing.Point(426, 330);
            this.btn_punto3.Name = "btn_punto3";
            this.btn_punto3.Size = new System.Drawing.Size(107, 70);
            this.btn_punto3.TabIndex = 18;
            this.btn_punto3.Text = "Clicca per visualizzare chi ha il conto in rosso";
            this.btn_punto3.UseVisualStyleBackColor = false;
            this.btn_punto3.Click += new System.EventHandler(this.btn_punto3_Click);
            // 
            // btn_punto4
            // 
            this.btn_punto4.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_punto4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_punto4.Location = new System.Drawing.Point(570, 328);
            this.btn_punto4.Name = "btn_punto4";
            this.btn_punto4.Size = new System.Drawing.Size(121, 72);
            this.btn_punto4.TabIndex = 19;
            this.btn_punto4.Text = "Clicca per visualizzare il contestatario del saldo massimo";
            this.btn_punto4.UseVisualStyleBackColor = false;
            this.btn_punto4.Click += new System.EventHandler(this.btn_punto4_Click);
            // 
            // btn_punto5
            // 
            this.btn_punto5.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_punto5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_punto5.Location = new System.Drawing.Point(738, 330);
            this.btn_punto5.Name = "btn_punto5";
            this.btn_punto5.Size = new System.Drawing.Size(114, 72);
            this.btn_punto5.TabIndex = 20;
            this.btn_punto5.Text = "Clicca per visualizzare la media dei saldi";
            this.btn_punto5.UseVisualStyleBackColor = false;
            this.btn_punto5.Click += new System.EventHandler(this.btn_punto5_Click);
            // 
            // btn_punto6
            // 
            this.btn_punto6.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_punto6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_punto6.Location = new System.Drawing.Point(905, 328);
            this.btn_punto6.Name = "btn_punto6";
            this.btn_punto6.Size = new System.Drawing.Size(133, 70);
            this.btn_punto6.TabIndex = 21;
            this.btn_punto6.Text = "Clicca per visualizzare i saldi in ordine crescente";
            this.btn_punto6.UseVisualStyleBackColor = false;
            this.btn_punto6.Click += new System.EventHandler(this.btn_punto6_Click);
            // 
            // lbl_punto2
            // 
            this.lbl_punto2.AutoSize = true;
            this.lbl_punto2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_punto2.Location = new System.Drawing.Point(255, 309);
            this.lbl_punto2.Name = "lbl_punto2";
            this.lbl_punto2.Size = new System.Drawing.Size(102, 13);
            this.lbl_punto2.TabIndex = 23;
            this.lbl_punto2.Text = "Inserisci il nome:";
            // 
            // lbl_punto3
            // 
            this.lbl_punto3.AutoSize = true;
            this.lbl_punto3.Location = new System.Drawing.Point(420, 309);
            this.lbl_punto3.Name = "lbl_punto3";
            this.lbl_punto3.Size = new System.Drawing.Size(0, 13);
            this.lbl_punto3.TabIndex = 24;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(165, 333);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(0, 13);
            this.label7.TabIndex = 28;
            // 
            // lbl_punto1
            // 
            this.lbl_punto1.AutoSize = true;
            this.lbl_punto1.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_punto1.Location = new System.Drawing.Point(81, 309);
            this.lbl_punto1.Name = "lbl_punto1";
            this.lbl_punto1.Size = new System.Drawing.Size(151, 12);
            this.lbl_punto1.TabIndex = 29;
            this.lbl_punto1.Text = "Inserisci il numero del conto:";
            // 
            // txt_punto1
            // 
            this.txt_punto1.BackColor = System.Drawing.Color.SkyBlue;
            this.txt_punto1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_punto1.Location = new System.Drawing.Point(83, 330);
            this.txt_punto1.Name = "txt_punto1";
            this.txt_punto1.Size = new System.Drawing.Size(100, 20);
            this.txt_punto1.TabIndex = 30;
            // 
            // lbl_risultato1
            // 
            this.lbl_risultato1.AutoSize = true;
            this.lbl_risultato1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_risultato1.Location = new System.Drawing.Point(80, 436);
            this.lbl_risultato1.Name = "lbl_risultato1";
            this.lbl_risultato1.Size = new System.Drawing.Size(88, 13);
            this.lbl_risultato1.TabIndex = 31;
            this.lbl_risultato1.Text = "Nome e saldo:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(229, 294);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(10, 169);
            this.label9.TabIndex = 32;
            this.label9.Text = "|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(404, 294);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(10, 169);
            this.label10.TabIndex = 33;
            this.label10.Text = "|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(555, 294);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(10, 169);
            this.label11.TabIndex = 34;
            this.label11.Text = "|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(722, 309);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(10, 169);
            this.label12.TabIndex = 35;
            this.label12.Text = "|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(862, 294);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(10, 169);
            this.label13.TabIndex = 36;
            this.label13.Text = "|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|\r\n|";
            // 
            // txt_punto2
            // 
            this.txt_punto2.BackColor = System.Drawing.Color.SkyBlue;
            this.txt_punto2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_punto2.Location = new System.Drawing.Point(258, 330);
            this.txt_punto2.Name = "txt_punto2";
            this.txt_punto2.Size = new System.Drawing.Size(100, 20);
            this.txt_punto2.TabIndex = 37;
            // 
            // lbl_risultato2
            // 
            this.lbl_risultato2.AutoSize = true;
            this.lbl_risultato2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_risultato2.Location = new System.Drawing.Point(255, 436);
            this.lbl_risultato2.Name = "lbl_risultato2";
            this.lbl_risultato2.Size = new System.Drawing.Size(135, 13);
            this.lbl_risultato2.TabIndex = 42;
            this.lbl_risultato2.Text = "Numero conto e saldo:";
            // 
            // lbl_risultato3
            // 
            this.lbl_risultato3.AutoSize = true;
            this.lbl_risultato3.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_risultato3.Location = new System.Drawing.Point(413, 414);
            this.lbl_risultato3.Name = "lbl_risultato3";
            this.lbl_risultato3.Size = new System.Drawing.Size(141, 12);
            this.lbl_risultato3.TabIndex = 43;
            this.lbl_risultato3.Text = "Propietari di conti in rosso:";
            // 
            // lbl__risultato4
            // 
            this.lbl__risultato4.AutoSize = true;
            this.lbl__risultato4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl__risultato4.Location = new System.Drawing.Point(567, 413);
            this.lbl__risultato4.Name = "lbl__risultato4";
            this.lbl__risultato4.Size = new System.Drawing.Size(157, 13);
            this.lbl__risultato4.TabIndex = 44;
            this.lbl__risultato4.Text = "Propietario saldo massimo:";
            // 
            // lbl_risultato5
            // 
            this.lbl_risultato5.AutoSize = true;
            this.lbl_risultato5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_risultato5.Location = new System.Drawing.Point(735, 413);
            this.lbl_risultato5.Name = "lbl_risultato5";
            this.lbl_risultato5.Size = new System.Drawing.Size(75, 13);
            this.lbl_risultato5.TabIndex = 45;
            this.lbl_risultato5.Text = "Media saldi:";
            // 
            // lbl_risultato6
            // 
            this.lbl_risultato6.AutoSize = true;
            this.lbl_risultato6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_risultato6.Location = new System.Drawing.Point(879, 413);
            this.lbl_risultato6.Name = "lbl_risultato6";
            this.lbl_risultato6.Size = new System.Drawing.Size(159, 13);
            this.lbl_risultato6.TabIndex = 46;
            this.lbl_risultato6.Text = "Ordine crescente dei saldi:";
            // 
            // btn_modficaDati
            // 
            this.btn_modficaDati.BackColor = System.Drawing.Color.SkyBlue;
            this.btn_modficaDati.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_modficaDati.Location = new System.Drawing.Point(939, 211);
            this.btn_modficaDati.Name = "btn_modficaDati";
            this.btn_modficaDati.Size = new System.Drawing.Size(171, 64);
            this.btn_modficaDati.TabIndex = 47;
            this.btn_modficaDati.Text = "MODIFICA DATI";
            this.btn_modficaDati.UseVisualStyleBackColor = false;
            this.btn_modficaDati.Click += new System.EventHandler(this.btn_modficaDati_Click);
            // 
            // txt_posizioneNumeroConto
            // 
            this.txt_posizioneNumeroConto.BackColor = System.Drawing.Color.SkyBlue;
            this.txt_posizioneNumeroConto.Location = new System.Drawing.Point(518, 222);
            this.txt_posizioneNumeroConto.Name = "txt_posizioneNumeroConto";
            this.txt_posizioneNumeroConto.Size = new System.Drawing.Size(61, 20);
            this.txt_posizioneNumeroConto.TabIndex = 49;
            // 
            // txt_posizioneSaldo
            // 
            this.txt_posizioneSaldo.BackColor = System.Drawing.Color.SkyBlue;
            this.txt_posizioneSaldo.Location = new System.Drawing.Point(833, 223);
            this.txt_posizioneSaldo.Name = "txt_posizioneSaldo";
            this.txt_posizioneSaldo.Size = new System.Drawing.Size(54, 20);
            this.txt_posizioneSaldo.TabIndex = 50;
            // 
            // lbl_inserisciNumeroConto
            // 
            this.lbl_inserisciNumeroConto.AutoSize = true;
            this.lbl_inserisciNumeroConto.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_inserisciNumeroConto.Location = new System.Drawing.Point(325, 226);
            this.lbl_inserisciNumeroConto.Name = "lbl_inserisciNumeroConto";
            this.lbl_inserisciNumeroConto.Size = new System.Drawing.Size(187, 12);
            this.lbl_inserisciNumeroConto.TabIndex = 52;
            this.lbl_inserisciNumeroConto.Text = "Inserisci la posizione da modificare:";
            // 
            // lbl_inserisciSaldo
            // 
            this.lbl_inserisciSaldo.AutoSize = true;
            this.lbl_inserisciSaldo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_inserisciSaldo.Location = new System.Drawing.Point(623, 226);
            this.lbl_inserisciSaldo.Name = "lbl_inserisciSaldo";
            this.lbl_inserisciSaldo.Size = new System.Drawing.Size(209, 13);
            this.lbl_inserisciSaldo.TabIndex = 53;
            this.lbl_inserisciSaldo.Text = "Inserisci la posizione da modificare:";
            // 
            // txt_posizioneNome
            // 
            this.txt_posizioneNome.BackColor = System.Drawing.Color.SkyBlue;
            this.txt_posizioneNome.Location = new System.Drawing.Point(217, 222);
            this.txt_posizioneNome.Name = "txt_posizioneNome";
            this.txt_posizioneNome.Size = new System.Drawing.Size(64, 20);
            this.txt_posizioneNome.TabIndex = 48;
            // 
            // lbl_inserisciNome
            // 
            this.lbl_inserisciNome.AutoSize = true;
            this.lbl_inserisciNome.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_inserisciNome.Location = new System.Drawing.Point(2, 223);
            this.lbl_inserisciNome.Name = "lbl_inserisciNome";
            this.lbl_inserisciNome.Size = new System.Drawing.Size(209, 13);
            this.lbl_inserisciNome.TabIndex = 51;
            this.lbl_inserisciNome.Text = "Inserisci la posizione da modificare:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(2, 262);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(182, 13);
            this.label1.TabIndex = 55;
            this.label1.Text = "Inserisci il nome da modificare:";
            // 
            // txt_nomeInserito
            // 
            this.txt_nomeInserito.BackColor = System.Drawing.Color.SkyBlue;
            this.txt_nomeInserito.Location = new System.Drawing.Point(190, 258);
            this.txt_nomeInserito.Name = "txt_nomeInserito";
            this.txt_nomeInserito.Size = new System.Drawing.Size(129, 20);
            this.txt_nomeInserito.TabIndex = 54;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(325, 266);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(154, 12);
            this.label2.TabIndex = 57;
            this.label2.Text = "Inserisci il numero del conto: ";
            // 
            // txt_numeroContoInserito
            // 
            this.txt_numeroContoInserito.BackColor = System.Drawing.Color.SkyBlue;
            this.txt_numeroContoInserito.Location = new System.Drawing.Point(485, 262);
            this.txt_numeroContoInserito.Name = "txt_numeroContoInserito";
            this.txt_numeroContoInserito.Size = new System.Drawing.Size(107, 20);
            this.txt_numeroContoInserito.TabIndex = 56;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(623, 262);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(172, 13);
            this.label3.TabIndex = 59;
            this.label3.Text = "Inserisci il saldo da inseririre:";
            // 
            // txt_saldoInserito
            // 
            this.txt_saldoInserito.BackColor = System.Drawing.Color.SkyBlue;
            this.txt_saldoInserito.Location = new System.Drawing.Point(801, 258);
            this.txt_saldoInserito.Name = "txt_saldoInserito";
            this.txt_saldoInserito.Size = new System.Drawing.Size(120, 20);
            this.txt_saldoInserito.TabIndex = 58;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkOrange;
            this.ClientSize = new System.Drawing.Size(1122, 521);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_saldoInserito);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_numeroContoInserito);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_nomeInserito);
            this.Controls.Add(this.lbl_inserisciSaldo);
            this.Controls.Add(this.lbl_inserisciNumeroConto);
            this.Controls.Add(this.lbl_inserisciNome);
            this.Controls.Add(this.txt_posizioneSaldo);
            this.Controls.Add(this.txt_posizioneNumeroConto);
            this.Controls.Add(this.txt_posizioneNome);
            this.Controls.Add(this.btn_modficaDati);
            this.Controls.Add(this.lbl_risultato6);
            this.Controls.Add(this.lbl_risultato5);
            this.Controls.Add(this.lbl__risultato4);
            this.Controls.Add(this.lbl_risultato3);
            this.Controls.Add(this.lbl_risultato2);
            this.Controls.Add(this.txt_punto2);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.lbl_risultato1);
            this.Controls.Add(this.txt_punto1);
            this.Controls.Add(this.lbl_punto1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.lbl_punto3);
            this.Controls.Add(this.lbl_punto2);
            this.Controls.Add(this.btn_punto6);
            this.Controls.Add(this.btn_punto5);
            this.Controls.Add(this.btn_punto4);
            this.Controls.Add(this.btn_punto3);
            this.Controls.Add(this.btn_punto2);
            this.Controls.Add(this.btn_punto1);
            this.Controls.Add(this.lbl_titolo);
            this.Controls.Add(this.lbl_saldi);
            this.Controls.Add(this.lbl_numeriConto);
            this.Controls.Add(this.lbl_nomi);
            this.Controls.Add(this.lst_Saldo);
            this.Controls.Add(this.lst_nConto);
            this.Controls.Add(this.lst_nomi);
            this.Controls.Add(this.btn_invioDati);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_invioDati;
        private System.Windows.Forms.ListBox lst_nomi;
        private System.Windows.Forms.ListBox lst_nConto;
        private System.Windows.Forms.ListBox lst_Saldo;
        private System.Windows.Forms.Label lbl_nomi;
        private System.Windows.Forms.Label lbl_numeriConto;
        private System.Windows.Forms.Label lbl_saldi;
        private System.Windows.Forms.Label lbl_titolo;
        private System.Windows.Forms.Button btn_punto1;
        private System.Windows.Forms.Button btn_punto2;
        private System.Windows.Forms.Button btn_punto3;
        private System.Windows.Forms.Button btn_punto4;
        private System.Windows.Forms.Button btn_punto5;
        private System.Windows.Forms.Button btn_punto6;
        private System.Windows.Forms.Label lbl_punto2;
        private System.Windows.Forms.Label lbl_punto3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lbl_punto1;
        private System.Windows.Forms.TextBox txt_punto1;
        private System.Windows.Forms.Label lbl_risultato1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txt_punto2;
        private System.Windows.Forms.Label lbl_risultato2;
        private System.Windows.Forms.Label lbl_risultato3;
        private System.Windows.Forms.Label lbl__risultato4;
        private System.Windows.Forms.Label lbl_risultato5;
        private System.Windows.Forms.Label lbl_risultato6;
        private System.Windows.Forms.Button btn_modficaDati;
        private System.Windows.Forms.TextBox txt_posizioneNumeroConto;
        private System.Windows.Forms.TextBox txt_posizioneSaldo;
        private System.Windows.Forms.Label lbl_inserisciNumeroConto;
        private System.Windows.Forms.Label lbl_inserisciSaldo;
        private System.Windows.Forms.TextBox txt_posizioneNome;
        private System.Windows.Forms.Label lbl_inserisciNome;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_nomeInserito;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_numeroContoInserito;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_saldoInserito;
    }
}

