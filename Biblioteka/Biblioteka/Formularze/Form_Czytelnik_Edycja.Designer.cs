namespace Biblioteka.Formularze
{
    partial class Form_Czytelnik_Edycja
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
            lblImie = new Label();
            txtImie = new TextBox();
            lblNazwisko = new Label();
            txtNazwisko = new TextBox();
            lblKarta = new Label();
            txtKarta = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblTelefon = new Label();
            txtTelefon = new TextBox();
            lblWaznosc = new Label();
            dtpWaznosc = new DateTimePicker();
            btnPrzedluz = new Button();
            btnZapisz = new Button();
            btnAnuluj = new Button();
            SuspendLayout();
            // 
            // lblImie
            // 
            lblImie.AutoSize = true;
            lblImie.Location = new Point(12, 15);
            lblImie.Name = "lblImie";
            lblImie.Size = new Size(32, 15);
            lblImie.TabIndex = 0;
            lblImie.Text = "Imię:";
            // 
            // txtImie
            // 
            txtImie.Location = new Point(130, 12);
            txtImie.Name = "txtImie";
            txtImie.Size = new Size(240, 23);
            txtImie.TabIndex = 1;
            // 
            // lblNazwisko
            // 
            lblNazwisko.AutoSize = true;
            lblNazwisko.Location = new Point(12, 47);
            lblNazwisko.Name = "lblNazwisko";
            lblNazwisko.Size = new Size(58, 15);
            lblNazwisko.TabIndex = 2;
            lblNazwisko.Text = "Nazwisko:";
            // 
            // txtNazwisko
            // 
            txtNazwisko.Location = new Point(130, 44);
            txtNazwisko.Name = "txtNazwisko";
            txtNazwisko.Size = new Size(240, 23);
            txtNazwisko.TabIndex = 3;
            // 
            // lblKarta
            // 
            lblKarta.AutoSize = true;
            lblKarta.Location = new Point(12, 79);
            lblKarta.Name = "lblKarta";
            lblKarta.Size = new Size(78, 15);
            lblKarta.TabIndex = 4;
            lblKarta.Text = "Numer karty:";
            // 
            // txtKarta
            // 
            txtKarta.Location = new Point(130, 76);
            txtKarta.Name = "txtKarta";
            txtKarta.Size = new Size(240, 23);
            txtKarta.TabIndex = 5;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(12, 111);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(45, 15);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "E-mail:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(130, 108);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(240, 23);
            txtEmail.TabIndex = 7;
            // 
            // lblTelefon
            // 
            lblTelefon.AutoSize = true;
            lblTelefon.Location = new Point(12, 143);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Size = new Size(52, 15);
            lblTelefon.TabIndex = 8;
            lblTelefon.Text = "Telefon:";
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(130, 140);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(240, 23);
            txtTelefon.TabIndex = 9;
            // 
            // lblWaznosc
            // 
            lblWaznosc.AutoSize = true;
            lblWaznosc.Location = new Point(12, 175);
            lblWaznosc.Name = "lblWaznosc";
            lblWaznosc.Size = new Size(97, 15);
            lblWaznosc.TabIndex = 10;
            lblWaznosc.Text = "Karta ważna do:";
            // 
            // dtpWaznosc
            // 
            dtpWaznosc.Format = DateTimePickerFormat.Short;
            dtpWaznosc.Location = new Point(130, 172);
            dtpWaznosc.Name = "dtpWaznosc";
            dtpWaznosc.Size = new Size(120, 23);
            dtpWaznosc.TabIndex = 11;
            // 
            // btnPrzedluz
            // 
            btnPrzedluz.Location = new Point(260, 170);
            btnPrzedluz.Name = "btnPrzedluz";
            btnPrzedluz.Size = new Size(110, 30);
            btnPrzedluz.TabIndex = 12;
            btnPrzedluz.Text = "Przedłuż o rok";
            btnPrzedluz.UseVisualStyleBackColor = true;
            btnPrzedluz.Click += btnPrzedluz_Click;
            // 
            // btnZapisz
            // 
            btnZapisz.Location = new Point(164, 220);
            btnZapisz.Name = "btnZapisz";
            btnZapisz.Size = new Size(100, 30);
            btnZapisz.TabIndex = 13;
            btnZapisz.Text = "Zapisz";
            btnZapisz.UseVisualStyleBackColor = true;
            btnZapisz.Click += btnZapisz_Click;
            // 
            // btnAnuluj
            // 
            btnAnuluj.DialogResult = DialogResult.Cancel;
            btnAnuluj.Location = new Point(270, 220);
            btnAnuluj.Name = "btnAnuluj";
            btnAnuluj.Size = new Size(100, 30);
            btnAnuluj.TabIndex = 14;
            btnAnuluj.Text = "Anuluj";
            btnAnuluj.UseVisualStyleBackColor = true;
            // 
            // Form_Czytelnik_Edycja
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(385, 265);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            AcceptButton = btnZapisz;
            CancelButton = btnAnuluj;
            Controls.Add(btnAnuluj);
            Controls.Add(btnZapisz);
            Controls.Add(btnPrzedluz);
            Controls.Add(dtpWaznosc);
            Controls.Add(lblWaznosc);
            Controls.Add(txtTelefon);
            Controls.Add(lblTelefon);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtKarta);
            Controls.Add(lblKarta);
            Controls.Add(txtNazwisko);
            Controls.Add(lblNazwisko);
            Controls.Add(txtImie);
            Controls.Add(lblImie);
            Name = "Form_Czytelnik_Edycja";
            Text = "Czytelnik";
            Load += Form_Czytelnik_Edycja_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblImie;
        private TextBox txtImie;
        private Label lblNazwisko;
        private TextBox txtNazwisko;
        private Label lblKarta;
        private TextBox txtKarta;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblTelefon;
        private TextBox txtTelefon;
        private Label lblWaznosc;
        private DateTimePicker dtpWaznosc;
        private Button btnPrzedluz;
        private Button btnZapisz;
        private Button btnAnuluj;
    }
}
