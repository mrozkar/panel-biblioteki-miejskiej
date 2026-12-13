namespace Biblioteka.Formularze
{
    partial class Form_Rezerwacje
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
            grpNowa = new GroupBox();
            lblCzytelnik = new Label();
            cmbCzytelnik = new ComboBox();
            lblPozycja = new Label();
            cmbPozycja = new ComboBox();
            btnZarezerwuj = new Button();
            chkTylkoAktywne = new CheckBox();
            dgvRezerwacje = new DataGridView();
            btnAnulujRezerwacje = new Button();
            btnZamknij = new Button();
            grpNowa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRezerwacje).BeginInit();
            SuspendLayout();
            // 
            // grpNowa
            // 
            grpNowa.Controls.Add(lblCzytelnik);
            grpNowa.Controls.Add(cmbCzytelnik);
            grpNowa.Controls.Add(lblPozycja);
            grpNowa.Controls.Add(cmbPozycja);
            grpNowa.Controls.Add(btnZarezerwuj);
            grpNowa.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpNowa.Location = new Point(12, 12);
            grpNowa.Name = "grpNowa";
            grpNowa.Size = new Size(826, 65);
            grpNowa.TabIndex = 0;
            grpNowa.TabStop = false;
            grpNowa.Text = "Nowa rezerwacja";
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
            cmbCzytelnik.Size = new Size(280, 23);
            cmbCzytelnik.TabIndex = 1;
            // 
            // lblPozycja
            // 
            lblPozycja.AutoSize = true;
            lblPozycja.Location = new Point(380, 28);
            lblPozycja.Name = "lblPozycja";
            lblPozycja.Size = new Size(52, 15);
            lblPozycja.TabIndex = 2;
            lblPozycja.Text = "Pozycja:";
            // 
            // cmbPozycja
            // 
            cmbPozycja.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPozycja.FormattingEnabled = true;
            cmbPozycja.Location = new Point(440, 25);
            cmbPozycja.Name = "cmbPozycja";
            cmbPozycja.Size = new Size(260, 23);
            cmbPozycja.TabIndex = 3;
            // 
            // btnZarezerwuj
            // 
            btnZarezerwuj.Location = new Point(715, 22);
            btnZarezerwuj.Name = "btnZarezerwuj";
            btnZarezerwuj.Size = new Size(100, 30);
            btnZarezerwuj.TabIndex = 4;
            btnZarezerwuj.Text = "Zarezerwuj";
            btnZarezerwuj.UseVisualStyleBackColor = true;
            btnZarezerwuj.Click += btnZarezerwuj_Click;
            // 
            // chkTylkoAktywne
            // 
            chkTylkoAktywne.AutoSize = true;
            chkTylkoAktywne.CheckState = CheckState.Checked;
            chkTylkoAktywne.Checked = true;
            chkTylkoAktywne.Location = new Point(12, 88);
            chkTylkoAktywne.Name = "chkTylkoAktywne";
            chkTylkoAktywne.Size = new Size(116, 19);
            chkTylkoAktywne.TabIndex = 1;
            chkTylkoAktywne.Text = "Tylko aktywne";
            chkTylkoAktywne.UseVisualStyleBackColor = true;
            chkTylkoAktywne.CheckedChanged += chkTylkoAktywne_CheckedChanged;
            // 
            // dgvRezerwacje
            // 
            dgvRezerwacje.AllowUserToAddRows = false;
            dgvRezerwacje.AllowUserToDeleteRows = false;
            dgvRezerwacje.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRezerwacje.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRezerwacje.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRezerwacje.Location = new Point(12, 115);
            dgvRezerwacje.MultiSelect = false;
            dgvRezerwacje.Name = "dgvRezerwacje";
            dgvRezerwacje.ReadOnly = true;
            dgvRezerwacje.RowHeadersVisible = false;
            dgvRezerwacje.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRezerwacje.Size = new Size(826, 345);
            dgvRezerwacje.TabIndex = 2;
            // 
            // btnAnulujRezerwacje
            // 
            btnAnulujRezerwacje.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAnulujRezerwacje.Location = new Point(12, 475);
            btnAnulujRezerwacje.Name = "btnAnulujRezerwacje";
            btnAnulujRezerwacje.Size = new Size(140, 30);
            btnAnulujRezerwacje.TabIndex = 3;
            btnAnulujRezerwacje.Text = "Anuluj rezerwację";
            btnAnulujRezerwacje.UseVisualStyleBackColor = true;
            btnAnulujRezerwacje.Click += btnAnulujRezerwacje_Click;
            // 
            // btnZamknij
            // 
            btnZamknij.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnZamknij.Location = new Point(738, 475);
            btnZamknij.Name = "btnZamknij";
            btnZamknij.Size = new Size(100, 30);
            btnZamknij.TabIndex = 4;
            btnZamknij.Text = "Zamknij";
            btnZamknij.UseVisualStyleBackColor = true;
            btnZamknij.Click += btnZamknij_Click;
            // 
            // Form_Rezerwacje
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(850, 517);
            StartPosition = FormStartPosition.CenterParent;
            Controls.Add(btnZamknij);
            Controls.Add(btnAnulujRezerwacje);
            Controls.Add(dgvRezerwacje);
            Controls.Add(chkTylkoAktywne);
            Controls.Add(grpNowa);
            Name = "Form_Rezerwacje";
            Text = "Rezerwacje";
            Load += Form_Rezerwacje_Load;
            grpNowa.ResumeLayout(false);
            grpNowa.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRezerwacje).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpNowa;
        private Label lblCzytelnik;
        private ComboBox cmbCzytelnik;
        private Label lblPozycja;
        private ComboBox cmbPozycja;
        private Button btnZarezerwuj;
        private CheckBox chkTylkoAktywne;
        private DataGridView dgvRezerwacje;
        private Button btnAnulujRezerwacje;
        private Button btnZamknij;
    }
}
