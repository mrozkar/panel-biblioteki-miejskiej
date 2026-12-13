namespace Biblioteka.Formularze
{
    partial class Form_Wypozyczenia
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
            grpNowe = new GroupBox();
            lblCzytelnik = new Label();
            cmbCzytelnik = new ComboBox();
            lblEgzemplarz = new Label();
            cmbEgzemplarz = new ComboBox();
            btnWypozycz = new Button();
            chkTylkoAktywne = new CheckBox();
            lblLegenda = new Label();
            dgvWypozyczenia = new DataGridView();
            btnZwroc = new Button();
            btnPrzedluz = new Button();
            btnZamknij = new Button();
            grpNowe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWypozyczenia).BeginInit();
            SuspendLayout();
            // 
            // grpNowe
            // 
            grpNowe.Controls.Add(lblCzytelnik);
            grpNowe.Controls.Add(cmbCzytelnik);
            grpNowe.Controls.Add(lblEgzemplarz);
            grpNowe.Controls.Add(cmbEgzemplarz);
            grpNowe.Controls.Add(btnWypozycz);
            grpNowe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpNowe.Location = new Point(12, 12);
            grpNowe.Name = "grpNowe";
            grpNowe.Size = new Size(926, 65);
            grpNowe.TabIndex = 0;
            grpNowe.TabStop = false;
            grpNowe.Text = "Nowe wypożyczenie";
            // 
            // lblCzytelnik
            // 
            lblCzytelnik.AutoSize = true;
            lblCzytelnik.Location = new Point(10, 28);
            lblCzytelnik.Name = "lblCzytelnik";
            lblCzytelnik.Size = new Size(65, 15);
            lblCzytelnik.TabIndex = 0;
            lblCzytelnik.Text = "Czytelnik:";
            // 
            // cmbCzytelnik
            // 
            cmbCzytelnik.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCzytelnik.FormattingEnabled = true;
            cmbCzytelnik.Location = new Point(80, 25);
            cmbCzytelnik.Name = "cmbCzytelnik";
            cmbCzytelnik.Size = new Size(300, 23);
            cmbCzytelnik.TabIndex = 1;
            // 
            // lblEgzemplarz
            // 
            lblEgzemplarz.AutoSize = true;
            lblEgzemplarz.Location = new Point(400, 28);
            lblEgzemplarz.Name = "lblEgzemplarz";
            lblEgzemplarz.Size = new Size(71, 15);
            lblEgzemplarz.TabIndex = 2;
            lblEgzemplarz.Text = "Egzemplarz:";
            // 
            // cmbEgzemplarz
            // 
            cmbEgzemplarz.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEgzemplarz.FormattingEnabled = true;
            cmbEgzemplarz.Location = new Point(480, 25);
            cmbEgzemplarz.Name = "cmbEgzemplarz";
            cmbEgzemplarz.Size = new Size(320, 23);
            cmbEgzemplarz.TabIndex = 3;
            // 
            // btnWypozycz
            // 
            btnWypozycz.Location = new Point(815, 22);
            btnWypozycz.Name = "btnWypozycz";
            btnWypozycz.Size = new Size(100, 30);
            btnWypozycz.TabIndex = 4;
            btnWypozycz.Text = "Wypożycz";
            btnWypozycz.UseVisualStyleBackColor = true;
            btnWypozycz.Click += btnWypozycz_Click;
            // 
            // chkTylkoAktywne
            // 
            chkTylkoAktywne.AutoSize = true;
            chkTylkoAktywne.CheckState = CheckState.Checked;
            chkTylkoAktywne.Checked = true;
            chkTylkoAktywne.Location = new Point(12, 88);
            chkTylkoAktywne.Name = "chkTylkoAktywne";
            chkTylkoAktywne.Size = new Size(144, 19);
            chkTylkoAktywne.TabIndex = 1;
            chkTylkoAktywne.Text = "Tylko niezwrócone";
            chkTylkoAktywne.UseVisualStyleBackColor = true;
            chkTylkoAktywne.CheckedChanged += chkTylkoAktywne_CheckedChanged;
            // 
            // lblLegenda
            // 
            lblLegenda.AutoSize = true;
            lblLegenda.Location = new Point(200, 90);
            lblLegenda.Name = "lblLegenda";
            lblLegenda.Size = new Size(162, 15);
            lblLegenda.TabIndex = 2;
            lblLegenda.Text = "Na czerwono: przetrzymane";
            // 
            // dgvWypozyczenia
            // 
            dgvWypozyczenia.AllowUserToAddRows = false;
            dgvWypozyczenia.AllowUserToDeleteRows = false;
            dgvWypozyczenia.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvWypozyczenia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWypozyczenia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWypozyczenia.Location = new Point(12, 115);
            dgvWypozyczenia.MultiSelect = false;
            dgvWypozyczenia.Name = "dgvWypozyczenia";
            dgvWypozyczenia.ReadOnly = true;
            dgvWypozyczenia.RowHeadersVisible = false;
            dgvWypozyczenia.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWypozyczenia.Size = new Size(926, 385);
            dgvWypozyczenia.TabIndex = 3;
            dgvWypozyczenia.CellFormatting += dgvWypozyczenia_CellFormatting;
            // 
            // btnZwroc
            // 
            btnZwroc.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnZwroc.Location = new Point(12, 515);
            btnZwroc.Name = "btnZwroc";
            btnZwroc.Size = new Size(100, 30);
            btnZwroc.TabIndex = 4;
            btnZwroc.Text = "Zwróć";
            btnZwroc.UseVisualStyleBackColor = true;
            btnZwroc.Click += btnZwroc_Click;
            // 
            // btnPrzedluz
            // 
            btnPrzedluz.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnPrzedluz.Location = new Point(118, 515);
            btnPrzedluz.Name = "btnPrzedluz";
            btnPrzedluz.Size = new Size(100, 30);
            btnPrzedluz.TabIndex = 5;
            btnPrzedluz.Text = "Przedłuż";
            btnPrzedluz.UseVisualStyleBackColor = true;
            btnPrzedluz.Click += btnPrzedluz_Click;
            // 
            // btnZamknij
            // 
            btnZamknij.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnZamknij.Location = new Point(838, 515);
            btnZamknij.Name = "btnZamknij";
            btnZamknij.Size = new Size(100, 30);
            btnZamknij.TabIndex = 6;
            btnZamknij.Text = "Zamknij";
            btnZamknij.UseVisualStyleBackColor = true;
            btnZamknij.Click += btnZamknij_Click;
            // 
            // Form_Wypozyczenia
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(950, 557);
            StartPosition = FormStartPosition.CenterParent;
            Controls.Add(btnZamknij);
            Controls.Add(btnPrzedluz);
            Controls.Add(btnZwroc);
            Controls.Add(dgvWypozyczenia);
            Controls.Add(lblLegenda);
            Controls.Add(chkTylkoAktywne);
            Controls.Add(grpNowe);
            Name = "Form_Wypozyczenia";
            Text = "Wypożyczenia i zwroty";
            Load += Form_Wypozyczenia_Load;
            grpNowe.ResumeLayout(false);
            grpNowe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWypozyczenia).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpNowe;
        private Label lblCzytelnik;
        private ComboBox cmbCzytelnik;
        private Label lblEgzemplarz;
        private ComboBox cmbEgzemplarz;
        private Button btnWypozycz;
        private CheckBox chkTylkoAktywne;
        private Label lblLegenda;
        private DataGridView dgvWypozyczenia;
        private Button btnZwroc;
        private Button btnPrzedluz;
        private Button btnZamknij;
    }
}
