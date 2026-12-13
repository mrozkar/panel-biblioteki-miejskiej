namespace Biblioteka.Formularze
{
    partial class Form_Slowniki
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
            tabSlowniki = new TabControl();
            tabKategorie = new TabPage();
            dgvKategorie = new DataGridView();
            lblNazwaKat = new Label();
            txtNazwaKat = new TextBox();
            btnDodajKat = new Button();
            btnZapiszKat = new Button();
            btnUsunKat = new Button();
            tabWydawnictwa = new TabPage();
            dgvWydawnictwa = new DataGridView();
            lblNazwaWyd = new Label();
            txtNazwaWyd = new TextBox();
            lblMiasto = new Label();
            txtMiasto = new TextBox();
            btnDodajWyd = new Button();
            btnZapiszWyd = new Button();
            btnUsunWyd = new Button();
            tabAutorzy = new TabPage();
            dgvAutorzy = new DataGridView();
            lblImie = new Label();
            txtImie = new TextBox();
            lblNazwisko = new Label();
            txtNazwisko = new TextBox();
            btnDodajAut = new Button();
            btnZapiszAut = new Button();
            btnUsunAut = new Button();
            tabSlowniki.SuspendLayout();
            tabKategorie.SuspendLayout();
            tabWydawnictwa.SuspendLayout();
            tabAutorzy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKategorie).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvWydawnictwa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAutorzy).BeginInit();
            SuspendLayout();
            // 
            // tabSlowniki
            // 
            tabSlowniki.Controls.Add(tabKategorie);
            tabSlowniki.Controls.Add(tabWydawnictwa);
            tabSlowniki.Controls.Add(tabAutorzy);
            tabSlowniki.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabSlowniki.Location = new Point(12, 12);
            tabSlowniki.Name = "tabSlowniki";
            tabSlowniki.Size = new Size(596, 426);
            tabSlowniki.TabIndex = 0;
            // 
            // tabKategorie
            // 
            tabKategorie.Controls.Add(dgvKategorie);
            tabKategorie.Controls.Add(lblNazwaKat);
            tabKategorie.Controls.Add(txtNazwaKat);
            tabKategorie.Controls.Add(btnDodajKat);
            tabKategorie.Controls.Add(btnZapiszKat);
            tabKategorie.Controls.Add(btnUsunKat);
            tabKategorie.Location = new Point(4, 24);
            tabKategorie.Name = "tabKategorie";
            tabKategorie.Padding = new Padding(3);
            tabKategorie.Size = new Size(588, 398);
            tabKategorie.TabIndex = 0;
            tabKategorie.Text = "Kategorie";
            tabKategorie.UseVisualStyleBackColor = true;
            // 
            // dgvKategorie
            // 
            dgvKategorie.AllowUserToAddRows = false;
            dgvKategorie.AllowUserToDeleteRows = false;
            dgvKategorie.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKategorie.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKategorie.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKategorie.Location = new Point(6, 6);
            dgvKategorie.MultiSelect = false;
            dgvKategorie.Name = "dgvKategorie";
            dgvKategorie.ReadOnly = true;
            dgvKategorie.RowHeadersVisible = false;
            dgvKategorie.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKategorie.Size = new Size(576, 290);
            dgvKategorie.TabIndex = 0;
            dgvKategorie.SelectionChanged += dgvKategorie_SelectionChanged;
            // 
            // lblNazwaKat
            // 
            lblNazwaKat.AutoSize = true;
            lblNazwaKat.Location = new Point(6, 315);
            lblNazwaKat.Name = "lblNazwaKat";
            lblNazwaKat.Size = new Size(39, 15);
            lblNazwaKat.TabIndex = 1;
            lblNazwaKat.Text = "Nazwa:";
            // 
            // txtNazwaKat
            // 
            txtNazwaKat.Location = new Point(53, 312);
            txtNazwaKat.Name = "txtNazwaKat";
            txtNazwaKat.Size = new Size(250, 23);
            txtNazwaKat.TabIndex = 2;
            // 
            // btnDodajKat
            // 
            btnDodajKat.Location = new Point(6, 350);
            btnDodajKat.Name = "btnDodajKat";
            btnDodajKat.Size = new Size(100, 30);
            btnDodajKat.TabIndex = 3;
            btnDodajKat.Text = "Dodaj";
            btnDodajKat.UseVisualStyleBackColor = true;
            btnDodajKat.Click += btnDodajKat_Click;
            // 
            // btnZapiszKat
            // 
            btnZapiszKat.Location = new Point(112, 350);
            btnZapiszKat.Name = "btnZapiszKat";
            btnZapiszKat.Size = new Size(110, 30);
            btnZapiszKat.TabIndex = 4;
            btnZapiszKat.Text = "Zapisz zmiany";
            btnZapiszKat.UseVisualStyleBackColor = true;
            btnZapiszKat.Click += btnZapiszKat_Click;
            // 
            // btnUsunKat
            // 
            btnUsunKat.Location = new Point(228, 350);
            btnUsunKat.Name = "btnUsunKat";
            btnUsunKat.Size = new Size(100, 30);
            btnUsunKat.TabIndex = 5;
            btnUsunKat.Text = "Usuń";
            btnUsunKat.UseVisualStyleBackColor = true;
            btnUsunKat.Click += btnUsunKat_Click;
            // 
            // tabWydawnictwa
            // 
            tabWydawnictwa.Controls.Add(dgvWydawnictwa);
            tabWydawnictwa.Controls.Add(lblNazwaWyd);
            tabWydawnictwa.Controls.Add(txtNazwaWyd);
            tabWydawnictwa.Controls.Add(lblMiasto);
            tabWydawnictwa.Controls.Add(txtMiasto);
            tabWydawnictwa.Controls.Add(btnDodajWyd);
            tabWydawnictwa.Controls.Add(btnZapiszWyd);
            tabWydawnictwa.Controls.Add(btnUsunWyd);
            tabWydawnictwa.Location = new Point(4, 24);
            tabWydawnictwa.Name = "tabWydawnictwa";
            tabWydawnictwa.Padding = new Padding(3);
            tabWydawnictwa.Size = new Size(588, 398);
            tabWydawnictwa.TabIndex = 1;
            tabWydawnictwa.Text = "Wydawnictwa";
            tabWydawnictwa.UseVisualStyleBackColor = true;
            // 
            // dgvWydawnictwa
            // 
            dgvWydawnictwa.AllowUserToAddRows = false;
            dgvWydawnictwa.AllowUserToDeleteRows = false;
            dgvWydawnictwa.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvWydawnictwa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWydawnictwa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWydawnictwa.Location = new Point(6, 6);
            dgvWydawnictwa.MultiSelect = false;
            dgvWydawnictwa.Name = "dgvWydawnictwa";
            dgvWydawnictwa.ReadOnly = true;
            dgvWydawnictwa.RowHeadersVisible = false;
            dgvWydawnictwa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWydawnictwa.Size = new Size(576, 290);
            dgvWydawnictwa.TabIndex = 0;
            dgvWydawnictwa.SelectionChanged += dgvWydawnictwa_SelectionChanged;
            // 
            // lblNazwaWyd
            // 
            lblNazwaWyd.AutoSize = true;
            lblNazwaWyd.Location = new Point(6, 315);
            lblNazwaWyd.Name = "lblNazwaWyd";
            lblNazwaWyd.Size = new Size(39, 15);
            lblNazwaWyd.TabIndex = 1;
            lblNazwaWyd.Text = "Nazwa:";
            // 
            // txtNazwaWyd
            // 
            txtNazwaWyd.Location = new Point(53, 312);
            txtNazwaWyd.Name = "txtNazwaWyd";
            txtNazwaWyd.Size = new Size(220, 23);
            txtNazwaWyd.TabIndex = 2;
            // 
            // lblMiasto
            // 
            lblMiasto.AutoSize = true;
            lblMiasto.Location = new Point(288, 315);
            lblMiasto.Name = "lblMiasto";
            lblMiasto.Size = new Size(45, 15);
            lblMiasto.TabIndex = 3;
            lblMiasto.Text = "Miasto:";
            // 
            // txtMiasto
            // 
            txtMiasto.Location = new Point(341, 312);
            txtMiasto.Name = "txtMiasto";
            txtMiasto.Size = new Size(180, 23);
            txtMiasto.TabIndex = 4;
            // 
            // btnDodajWyd
            // 
            btnDodajWyd.Location = new Point(6, 350);
            btnDodajWyd.Name = "btnDodajWyd";
            btnDodajWyd.Size = new Size(100, 30);
            btnDodajWyd.TabIndex = 5;
            btnDodajWyd.Text = "Dodaj";
            btnDodajWyd.UseVisualStyleBackColor = true;
            btnDodajWyd.Click += btnDodajWyd_Click;
            // 
            // btnZapiszWyd
            // 
            btnZapiszWyd.Location = new Point(112, 350);
            btnZapiszWyd.Name = "btnZapiszWyd";
            btnZapiszWyd.Size = new Size(110, 30);
            btnZapiszWyd.TabIndex = 6;
            btnZapiszWyd.Text = "Zapisz zmiany";
            btnZapiszWyd.UseVisualStyleBackColor = true;
            btnZapiszWyd.Click += btnZapiszWyd_Click;
            // 
            // btnUsunWyd
            // 
            btnUsunWyd.Location = new Point(228, 350);
            btnUsunWyd.Name = "btnUsunWyd";
            btnUsunWyd.Size = new Size(100, 30);
            btnUsunWyd.TabIndex = 7;
            btnUsunWyd.Text = "Usuń";
            btnUsunWyd.UseVisualStyleBackColor = true;
            btnUsunWyd.Click += btnUsunWyd_Click;
            // 
            // tabAutorzy
            // 
            tabAutorzy.Controls.Add(dgvAutorzy);
            tabAutorzy.Controls.Add(lblImie);
            tabAutorzy.Controls.Add(txtImie);
            tabAutorzy.Controls.Add(lblNazwisko);
            tabAutorzy.Controls.Add(txtNazwisko);
            tabAutorzy.Controls.Add(btnDodajAut);
            tabAutorzy.Controls.Add(btnZapiszAut);
            tabAutorzy.Controls.Add(btnUsunAut);
            tabAutorzy.Location = new Point(4, 24);
            tabAutorzy.Name = "tabAutorzy";
            tabAutorzy.Padding = new Padding(3);
            tabAutorzy.Size = new Size(588, 398);
            tabAutorzy.TabIndex = 2;
            tabAutorzy.Text = "Autorzy";
            tabAutorzy.UseVisualStyleBackColor = true;
            // 
            // dgvAutorzy
            // 
            dgvAutorzy.AllowUserToAddRows = false;
            dgvAutorzy.AllowUserToDeleteRows = false;
            dgvAutorzy.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAutorzy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAutorzy.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAutorzy.Location = new Point(6, 6);
            dgvAutorzy.MultiSelect = false;
            dgvAutorzy.Name = "dgvAutorzy";
            dgvAutorzy.ReadOnly = true;
            dgvAutorzy.RowHeadersVisible = false;
            dgvAutorzy.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAutorzy.Size = new Size(576, 290);
            dgvAutorzy.TabIndex = 0;
            dgvAutorzy.SelectionChanged += dgvAutorzy_SelectionChanged;
            // 
            // lblImie
            // 
            lblImie.AutoSize = true;
            lblImie.Location = new Point(6, 315);
            lblImie.Name = "lblImie";
            lblImie.Size = new Size(32, 15);
            lblImie.TabIndex = 1;
            lblImie.Text = "Imię:";
            // 
            // txtImie
            // 
            txtImie.Location = new Point(46, 312);
            txtImie.Name = "txtImie";
            txtImie.Size = new Size(180, 23);
            txtImie.TabIndex = 2;
            // 
            // lblNazwisko
            // 
            lblNazwisko.AutoSize = true;
            lblNazwisko.Location = new Point(241, 315);
            lblNazwisko.Name = "lblNazwisko";
            lblNazwisko.Size = new Size(58, 15);
            lblNazwisko.TabIndex = 3;
            lblNazwisko.Text = "Nazwisko:";
            // 
            // txtNazwisko
            // 
            txtNazwisko.Location = new Point(307, 312);
            txtNazwisko.Name = "txtNazwisko";
            txtNazwisko.Size = new Size(200, 23);
            txtNazwisko.TabIndex = 4;
            // 
            // btnDodajAut
            // 
            btnDodajAut.Location = new Point(6, 350);
            btnDodajAut.Name = "btnDodajAut";
            btnDodajAut.Size = new Size(100, 30);
            btnDodajAut.TabIndex = 5;
            btnDodajAut.Text = "Dodaj";
            btnDodajAut.UseVisualStyleBackColor = true;
            btnDodajAut.Click += btnDodajAut_Click;
            // 
            // btnZapiszAut
            // 
            btnZapiszAut.Location = new Point(112, 350);
            btnZapiszAut.Name = "btnZapiszAut";
            btnZapiszAut.Size = new Size(110, 30);
            btnZapiszAut.TabIndex = 6;
            btnZapiszAut.Text = "Zapisz zmiany";
            btnZapiszAut.UseVisualStyleBackColor = true;
            btnZapiszAut.Click += btnZapiszAut_Click;
            // 
            // btnUsunAut
            // 
            btnUsunAut.Location = new Point(228, 350);
            btnUsunAut.Name = "btnUsunAut";
            btnUsunAut.Size = new Size(100, 30);
            btnUsunAut.TabIndex = 7;
            btnUsunAut.Text = "Usuń";
            btnUsunAut.UseVisualStyleBackColor = true;
            btnUsunAut.Click += btnUsunAut_Click;
            // 
            // Form_Slowniki
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(620, 450);
            StartPosition = FormStartPosition.CenterParent;
            Controls.Add(tabSlowniki);
            Name = "Form_Slowniki";
            Text = "Kategorie, wydawnictwa i autorzy";
            Load += Form_Slowniki_Load;
            tabSlowniki.ResumeLayout(false);
            tabKategorie.ResumeLayout(false);
            tabKategorie.PerformLayout();
            tabWydawnictwa.ResumeLayout(false);
            tabWydawnictwa.PerformLayout();
            tabAutorzy.ResumeLayout(false);
            tabAutorzy.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKategorie).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvWydawnictwa).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAutorzy).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabSlowniki;
        private TabPage tabKategorie;
        private DataGridView dgvKategorie;
        private Label lblNazwaKat;
        private TextBox txtNazwaKat;
        private Button btnDodajKat;
        private Button btnZapiszKat;
        private Button btnUsunKat;
        private TabPage tabWydawnictwa;
        private DataGridView dgvWydawnictwa;
        private Label lblNazwaWyd;
        private TextBox txtNazwaWyd;
        private Label lblMiasto;
        private TextBox txtMiasto;
        private Button btnDodajWyd;
        private Button btnZapiszWyd;
        private Button btnUsunWyd;
        private TabPage tabAutorzy;
        private DataGridView dgvAutorzy;
        private Label lblImie;
        private TextBox txtImie;
        private Label lblNazwisko;
        private TextBox txtNazwisko;
        private Button btnDodajAut;
        private Button btnZapiszAut;
        private Button btnUsunAut;
    }
}
