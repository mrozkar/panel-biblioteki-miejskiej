namespace Biblioteka.Formularze
{
    partial class Form_Katalog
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
            lblSzukaj = new Label();
            txtSzukaj = new TextBox();
            lblTyp = new Label();
            cmbTyp = new ComboBox();
            dgvPozycje = new DataGridView();
            btnDodaj = new Button();
            btnEdytuj = new Button();
            btnUsun = new Button();
            btnEgzemplarze = new Button();
            btnZamknij = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPozycje).BeginInit();
            SuspendLayout();
            // 
            // lblSzukaj
            // 
            lblSzukaj.AutoSize = true;
            lblSzukaj.Location = new Point(12, 15);
            lblSzukaj.Name = "lblSzukaj";
            lblSzukaj.Size = new Size(45, 15);
            lblSzukaj.TabIndex = 0;
            lblSzukaj.Text = "Szukaj:";
            // 
            // txtSzukaj
            // 
            txtSzukaj.Location = new Point(65, 12);
            txtSzukaj.Name = "txtSzukaj";
            txtSzukaj.Size = new Size(250, 23);
            txtSzukaj.TabIndex = 1;
            txtSzukaj.TextChanged += txtSzukaj_TextChanged;
            // 
            // lblTyp
            // 
            lblTyp.AutoSize = true;
            lblTyp.Location = new Point(335, 15);
            lblTyp.Name = "lblTyp";
            lblTyp.Size = new Size(30, 15);
            lblTyp.TabIndex = 2;
            lblTyp.Text = "Typ:";
            // 
            // cmbTyp
            // 
            cmbTyp.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTyp.FormattingEnabled = true;
            cmbTyp.Location = new Point(370, 12);
            cmbTyp.Name = "cmbTyp";
            cmbTyp.Size = new Size(150, 23);
            cmbTyp.TabIndex = 3;
            cmbTyp.SelectedIndexChanged += cmbTyp_SelectedIndexChanged;
            // 
            // dgvPozycje
            // 
            dgvPozycje.AllowUserToAddRows = false;
            dgvPozycje.AllowUserToDeleteRows = false;
            dgvPozycje.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPozycje.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPozycje.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPozycje.Location = new Point(12, 45);
            dgvPozycje.MultiSelect = false;
            dgvPozycje.Name = "dgvPozycje";
            dgvPozycje.ReadOnly = true;
            dgvPozycje.RowHeadersVisible = false;
            dgvPozycje.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPozycje.Size = new Size(876, 420);
            dgvPozycje.TabIndex = 4;
            dgvPozycje.CellDoubleClick += dgvPozycje_CellDoubleClick;
            // 
            // btnDodaj
            // 
            btnDodaj.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDodaj.Location = new Point(12, 477);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(100, 30);
            btnDodaj.TabIndex = 5;
            btnDodaj.Text = "Dodaj";
            btnDodaj.UseVisualStyleBackColor = true;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // btnEdytuj
            // 
            btnEdytuj.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEdytuj.Location = new Point(118, 477);
            btnEdytuj.Name = "btnEdytuj";
            btnEdytuj.Size = new Size(100, 30);
            btnEdytuj.TabIndex = 6;
            btnEdytuj.Text = "Edytuj";
            btnEdytuj.UseVisualStyleBackColor = true;
            btnEdytuj.Click += btnEdytuj_Click;
            // 
            // btnUsun
            // 
            btnUsun.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnUsun.Location = new Point(224, 477);
            btnUsun.Name = "btnUsun";
            btnUsun.Size = new Size(100, 30);
            btnUsun.TabIndex = 7;
            btnUsun.Text = "Usuń";
            btnUsun.UseVisualStyleBackColor = true;
            btnUsun.Click += btnUsun_Click;
            // 
            // btnEgzemplarze
            // 
            btnEgzemplarze.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEgzemplarze.Location = new Point(330, 477);
            btnEgzemplarze.Name = "btnEgzemplarze";
            btnEgzemplarze.Size = new Size(120, 30);
            btnEgzemplarze.TabIndex = 8;
            btnEgzemplarze.Text = "Egzemplarze";
            btnEgzemplarze.UseVisualStyleBackColor = true;
            btnEgzemplarze.Click += btnEgzemplarze_Click;
            // 
            // btnZamknij
            // 
            btnZamknij.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnZamknij.Location = new Point(788, 477);
            btnZamknij.Name = "btnZamknij";
            btnZamknij.Size = new Size(100, 30);
            btnZamknij.TabIndex = 9;
            btnZamknij.Text = "Zamknij";
            btnZamknij.UseVisualStyleBackColor = true;
            btnZamknij.Click += btnZamknij_Click;
            // 
            // Form_Katalog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 520);
            StartPosition = FormStartPosition.CenterParent;
            Controls.Add(btnZamknij);
            Controls.Add(btnEgzemplarze);
            Controls.Add(btnUsun);
            Controls.Add(btnEdytuj);
            Controls.Add(btnDodaj);
            Controls.Add(dgvPozycje);
            Controls.Add(cmbTyp);
            Controls.Add(lblTyp);
            Controls.Add(txtSzukaj);
            Controls.Add(lblSzukaj);
            Name = "Form_Katalog";
            Text = "Katalog zbiorów";
            Load += Form_Katalog_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPozycje).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSzukaj;
        private TextBox txtSzukaj;
        private Label lblTyp;
        private ComboBox cmbTyp;
        private DataGridView dgvPozycje;
        private Button btnDodaj;
        private Button btnEdytuj;
        private Button btnUsun;
        private Button btnEgzemplarze;
        private Button btnZamknij;
    }
}
