namespace Biblioteka.Formularze
{
    partial class Form_Pozycja_Edycja
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTyp = new Label();
            cmbTyp = new ComboBox();
            lblTytul = new Label();
            txtTytul = new TextBox();
            lblRok = new Label();
            numRok = new NumericUpDown();
            lblKategoria = new Label();
            cmbKategoria = new ComboBox();
            lblWydawnictwo = new Label();
            cmbWydawnictwo = new ComboBox();
            lblAutorzy = new Label();
            clbAutorzy = new CheckedListBox();
            grpKsiazka = new GroupBox();
            lblIsbn = new Label();
            txtIsbn = new TextBox();
            lblStrony = new Label();
            numStrony = new NumericUpDown();
            grpCzasopismo = new GroupBox();
            lblIssn = new Label();
            txtIssn = new TextBox();
            lblNumer = new Label();
            numNumer = new NumericUpDown();
            grpAudiobook = new GroupBox();
            lblCzas = new Label();
            numCzas = new NumericUpDown();
            lblLektor = new Label();
            txtLektor = new TextBox();
            btnZapisz = new Button();
            btnAnuluj = new Button();
            grpKsiazka.SuspendLayout();
            grpCzasopismo.SuspendLayout();
            grpAudiobook.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numRok).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numStrony).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNumer).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCzas).BeginInit();
            SuspendLayout();
            // 
            // lblTyp
            // 
            lblTyp.AutoSize = true;
            lblTyp.Location = new Point(12, 15);
            lblTyp.Name = "lblTyp";
            lblTyp.Size = new Size(30, 15);
            lblTyp.TabIndex = 0;
            lblTyp.Text = "Typ:";
            // 
            // cmbTyp
            // 
            cmbTyp.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTyp.FormattingEnabled = true;
            cmbTyp.Location = new Point(120, 12);
            cmbTyp.Name = "cmbTyp";
            cmbTyp.Size = new Size(250, 23);
            cmbTyp.TabIndex = 1;
            cmbTyp.SelectedIndexChanged += cmbTyp_SelectedIndexChanged;
            // 
            // lblTytul
            // 
            lblTytul.AutoSize = true;
            lblTytul.Location = new Point(12, 47);
            lblTytul.Name = "lblTytul";
            lblTytul.Size = new Size(39, 15);
            lblTytul.TabIndex = 2;
            lblTytul.Text = "Tytuł:";
            // 
            // txtTytul
            // 
            txtTytul.Location = new Point(120, 44);
            txtTytul.Name = "txtTytul";
            txtTytul.Size = new Size(250, 23);
            txtTytul.TabIndex = 3;
            // 
            // lblRok
            // 
            lblRok.AutoSize = true;
            lblRok.Location = new Point(12, 79);
            lblRok.Name = "lblRok";
            lblRok.Size = new Size(78, 15);
            lblRok.TabIndex = 4;
            lblRok.Text = "Rok wydania:";
            // 
            // numRok
            // 
            numRok.Location = new Point(120, 76);
            numRok.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numRok.Minimum = new decimal(new int[] { 1450, 0, 0, 0 });
            numRok.Name = "numRok";
            numRok.Size = new Size(100, 23);
            numRok.TabIndex = 5;
            // 
            // lblKategoria
            // 
            lblKategoria.AutoSize = true;
            lblKategoria.Location = new Point(12, 111);
            lblKategoria.Name = "lblKategoria";
            lblKategoria.Size = new Size(65, 15);
            lblKategoria.TabIndex = 6;
            lblKategoria.Text = "Kategoria:";
            // 
            // cmbKategoria
            // 
            cmbKategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategoria.FormattingEnabled = true;
            cmbKategoria.Location = new Point(120, 108);
            cmbKategoria.Name = "cmbKategoria";
            cmbKategoria.Size = new Size(250, 23);
            cmbKategoria.TabIndex = 7;
            // 
            // lblWydawnictwo
            // 
            lblWydawnictwo.AutoSize = true;
            lblWydawnictwo.Location = new Point(12, 143);
            lblWydawnictwo.Name = "lblWydawnictwo";
            lblWydawnictwo.Size = new Size(78, 15);
            lblWydawnictwo.TabIndex = 8;
            lblWydawnictwo.Text = "Wydawnictwo:";
            // 
            // cmbWydawnictwo
            // 
            cmbWydawnictwo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWydawnictwo.FormattingEnabled = true;
            cmbWydawnictwo.Location = new Point(120, 140);
            cmbWydawnictwo.Name = "cmbWydawnictwo";
            cmbWydawnictwo.Size = new Size(250, 23);
            cmbWydawnictwo.TabIndex = 9;
            // 
            // lblAutorzy
            // 
            lblAutorzy.AutoSize = true;
            lblAutorzy.Location = new Point(390, 15);
            lblAutorzy.Name = "lblAutorzy";
            lblAutorzy.Size = new Size(52, 15);
            lblAutorzy.TabIndex = 10;
            lblAutorzy.Text = "Autorzy:";
            // 
            // clbAutorzy
            // 
            clbAutorzy.CheckOnClick = true;
            clbAutorzy.FormattingEnabled = true;
            clbAutorzy.Location = new Point(390, 35);
            clbAutorzy.Name = "clbAutorzy";
            clbAutorzy.Size = new Size(215, 130);
            clbAutorzy.TabIndex = 11;
            // 
            // grpKsiazka
            // 
            grpKsiazka.Controls.Add(lblIsbn);
            grpKsiazka.Controls.Add(txtIsbn);
            grpKsiazka.Controls.Add(lblStrony);
            grpKsiazka.Controls.Add(numStrony);
            grpKsiazka.Location = new Point(12, 180);
            grpKsiazka.Name = "grpKsiazka";
            grpKsiazka.Size = new Size(290, 95);
            grpKsiazka.TabIndex = 12;
            grpKsiazka.TabStop = false;
            grpKsiazka.Text = "Książka";
            // 
            // lblIsbn
            // 
            lblIsbn.AutoSize = true;
            lblIsbn.Location = new Point(10, 28);
            lblIsbn.Name = "lblIsbn";
            lblIsbn.Size = new Size(32, 15);
            lblIsbn.TabIndex = 0;
            lblIsbn.Text = "ISBN:";
            // 
            // txtIsbn
            // 
            txtIsbn.Location = new Point(110, 25);
            txtIsbn.Name = "txtIsbn";
            txtIsbn.Size = new Size(165, 23);
            txtIsbn.TabIndex = 1;
            // 
            // lblStrony
            // 
            lblStrony.AutoSize = true;
            lblStrony.Location = new Point(10, 60);
            lblStrony.Name = "lblStrony";
            lblStrony.Size = new Size(84, 15);
            lblStrony.TabIndex = 2;
            lblStrony.Text = "Liczba stron:";
            // 
            // numStrony
            // 
            numStrony.Location = new Point(110, 57);
            numStrony.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numStrony.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numStrony.Name = "numStrony";
            numStrony.Size = new Size(80, 23);
            numStrony.TabIndex = 3;
            // 
            // grpCzasopismo
            // 
            grpCzasopismo.Controls.Add(lblIssn);
            grpCzasopismo.Controls.Add(txtIssn);
            grpCzasopismo.Controls.Add(lblNumer);
            grpCzasopismo.Controls.Add(numNumer);
            grpCzasopismo.Location = new Point(315, 180);
            grpCzasopismo.Name = "grpCzasopismo";
            grpCzasopismo.Size = new Size(290, 95);
            grpCzasopismo.TabIndex = 13;
            grpCzasopismo.TabStop = false;
            grpCzasopismo.Text = "Czasopismo";
            // 
            // lblIssn
            // 
            lblIssn.AutoSize = true;
            lblIssn.Location = new Point(10, 28);
            lblIssn.Name = "lblIssn";
            lblIssn.Size = new Size(32, 15);
            lblIssn.TabIndex = 0;
            lblIssn.Text = "ISSN:";
            // 
            // txtIssn
            // 
            txtIssn.Location = new Point(110, 25);
            txtIssn.Name = "txtIssn";
            txtIssn.Size = new Size(165, 23);
            txtIssn.TabIndex = 1;
            // 
            // lblNumer
            // 
            lblNumer.AutoSize = true;
            lblNumer.Location = new Point(10, 60);
            lblNumer.Name = "lblNumer";
            lblNumer.Size = new Size(91, 15);
            lblNumer.TabIndex = 2;
            lblNumer.Text = "Numer wydania:";
            // 
            // numNumer
            // 
            numNumer.Location = new Point(110, 57);
            numNumer.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numNumer.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numNumer.Name = "numNumer";
            numNumer.Size = new Size(80, 23);
            numNumer.TabIndex = 3;
            // 
            // grpAudiobook
            // 
            grpAudiobook.Controls.Add(lblCzas);
            grpAudiobook.Controls.Add(numCzas);
            grpAudiobook.Controls.Add(lblLektor);
            grpAudiobook.Controls.Add(txtLektor);
            grpAudiobook.Location = new Point(12, 285);
            grpAudiobook.Name = "grpAudiobook";
            grpAudiobook.Size = new Size(290, 95);
            grpAudiobook.TabIndex = 14;
            grpAudiobook.TabStop = false;
            grpAudiobook.Text = "Audiobook";
            // 
            // lblCzas
            // 
            lblCzas.AutoSize = true;
            lblCzas.Location = new Point(10, 28);
            lblCzas.Name = "lblCzas";
            lblCzas.Size = new Size(71, 15);
            lblCzas.TabIndex = 0;
            lblCzas.Text = "Czas (min):";
            // 
            // numCzas
            // 
            numCzas.Location = new Point(110, 25);
            numCzas.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numCzas.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCzas.Name = "numCzas";
            numCzas.Size = new Size(80, 23);
            numCzas.TabIndex = 1;
            // 
            // lblLektor
            // 
            lblLektor.AutoSize = true;
            lblLektor.Location = new Point(10, 60);
            lblLektor.Name = "lblLektor";
            lblLektor.Size = new Size(45, 15);
            lblLektor.TabIndex = 2;
            lblLektor.Text = "Lektor:";
            // 
            // txtLektor
            // 
            txtLektor.Location = new Point(110, 57);
            txtLektor.Name = "txtLektor";
            txtLektor.Size = new Size(165, 23);
            txtLektor.TabIndex = 3;
            // 
            // btnZapisz
            // 
            btnZapisz.Location = new Point(399, 400);
            btnZapisz.Name = "btnZapisz";
            btnZapisz.Size = new Size(100, 30);
            btnZapisz.TabIndex = 15;
            btnZapisz.Text = "Zapisz";
            btnZapisz.UseVisualStyleBackColor = true;
            btnZapisz.Click += btnZapisz_Click;
            // 
            // btnAnuluj
            // 
            btnAnuluj.DialogResult = DialogResult.Cancel;
            btnAnuluj.Location = new Point(505, 400);
            btnAnuluj.Name = "btnAnuluj";
            btnAnuluj.Size = new Size(100, 30);
            btnAnuluj.TabIndex = 16;
            btnAnuluj.Text = "Anuluj";
            btnAnuluj.UseVisualStyleBackColor = true;
            // 
            // Form_Pozycja_Edycja
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(620, 445);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            AcceptButton = btnZapisz;
            CancelButton = btnAnuluj;
            Controls.Add(btnAnuluj);
            Controls.Add(btnZapisz);
            Controls.Add(grpAudiobook);
            Controls.Add(grpCzasopismo);
            Controls.Add(grpKsiazka);
            Controls.Add(clbAutorzy);
            Controls.Add(lblAutorzy);
            Controls.Add(cmbWydawnictwo);
            Controls.Add(lblWydawnictwo);
            Controls.Add(cmbKategoria);
            Controls.Add(lblKategoria);
            Controls.Add(numRok);
            Controls.Add(lblRok);
            Controls.Add(txtTytul);
            Controls.Add(lblTytul);
            Controls.Add(cmbTyp);
            Controls.Add(lblTyp);
            Name = "Form_Pozycja_Edycja";
            Text = "Pozycja";
            Load += Form_Pozycja_Edycja_Load;
            grpKsiazka.ResumeLayout(false);
            grpKsiazka.PerformLayout();
            grpCzasopismo.ResumeLayout(false);
            grpCzasopismo.PerformLayout();
            grpAudiobook.ResumeLayout(false);
            grpAudiobook.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numRok).EndInit();
            ((System.ComponentModel.ISupportInitialize)numStrony).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNumer).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCzas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTyp;
        private ComboBox cmbTyp;
        private Label lblTytul;
        private TextBox txtTytul;
        private Label lblRok;
        private NumericUpDown numRok;
        private Label lblKategoria;
        private ComboBox cmbKategoria;
        private Label lblWydawnictwo;
        private ComboBox cmbWydawnictwo;
        private Label lblAutorzy;
        private CheckedListBox clbAutorzy;
        private GroupBox grpKsiazka;
        private Label lblIsbn;
        private TextBox txtIsbn;
        private Label lblStrony;
        private NumericUpDown numStrony;
        private GroupBox grpCzasopismo;
        private Label lblIssn;
        private TextBox txtIssn;
        private Label lblNumer;
        private NumericUpDown numNumer;
        private GroupBox grpAudiobook;
        private Label lblCzas;
        private NumericUpDown numCzas;
        private Label lblLektor;
        private TextBox txtLektor;
        private Button btnZapisz;
        private Button btnAnuluj;
    }
}
