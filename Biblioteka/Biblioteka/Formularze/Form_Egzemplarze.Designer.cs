namespace Biblioteka.Formularze
{
    partial class Form_Egzemplarze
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
            lblPozycja = new Label();
            dgvEgzemplarze = new DataGridView();
            lblSygnatura = new Label();
            txtSygnatura = new TextBox();
            btnDodaj = new Button();
            btnWycofaj = new Button();
            btnUsun = new Button();
            btnZamknij = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEgzemplarze).BeginInit();
            SuspendLayout();
            // 
            // lblPozycja
            // 
            lblPozycja.AutoSize = true;
            lblPozycja.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPozycja.Location = new Point(12, 12);
            lblPozycja.Name = "lblPozycja";
            lblPozycja.Size = new Size(45, 15);
            lblPozycja.TabIndex = 0;
            lblPozycja.Text = "Pozycja";
            // 
            // dgvEgzemplarze
            // 
            dgvEgzemplarze.AllowUserToAddRows = false;
            dgvEgzemplarze.AllowUserToDeleteRows = false;
            dgvEgzemplarze.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEgzemplarze.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEgzemplarze.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEgzemplarze.Location = new Point(12, 40);
            dgvEgzemplarze.MultiSelect = false;
            dgvEgzemplarze.Name = "dgvEgzemplarze";
            dgvEgzemplarze.ReadOnly = true;
            dgvEgzemplarze.RowHeadersVisible = false;
            dgvEgzemplarze.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEgzemplarze.Size = new Size(496, 280);
            dgvEgzemplarze.TabIndex = 1;
            // 
            // lblSygnatura
            // 
            lblSygnatura.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSygnatura.AutoSize = true;
            lblSygnatura.Location = new Point(12, 337);
            lblSygnatura.Name = "lblSygnatura";
            lblSygnatura.Size = new Size(65, 15);
            lblSygnatura.TabIndex = 2;
            lblSygnatura.Text = "Sygnatura:";
            // 
            // txtSygnatura
            // 
            txtSygnatura.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtSygnatura.Location = new Point(85, 334);
            txtSygnatura.Name = "txtSygnatura";
            txtSygnatura.Size = new Size(120, 23);
            txtSygnatura.TabIndex = 3;
            // 
            // btnDodaj
            // 
            btnDodaj.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDodaj.Location = new Point(215, 330);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(100, 30);
            btnDodaj.TabIndex = 4;
            btnDodaj.Text = "Dodaj";
            btnDodaj.UseVisualStyleBackColor = true;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // btnWycofaj
            // 
            btnWycofaj.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnWycofaj.Location = new Point(12, 372);
            btnWycofaj.Name = "btnWycofaj";
            btnWycofaj.Size = new Size(140, 30);
            btnWycofaj.TabIndex = 5;
            btnWycofaj.Text = "Wycofaj / przywróć";
            btnWycofaj.UseVisualStyleBackColor = true;
            btnWycofaj.Click += btnWycofaj_Click;
            // 
            // btnUsun
            // 
            btnUsun.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnUsun.Location = new Point(160, 372);
            btnUsun.Name = "btnUsun";
            btnUsun.Size = new Size(100, 30);
            btnUsun.TabIndex = 6;
            btnUsun.Text = "Usuń";
            btnUsun.UseVisualStyleBackColor = true;
            btnUsun.Click += btnUsun_Click;
            // 
            // btnZamknij
            // 
            btnZamknij.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnZamknij.Location = new Point(408, 372);
            btnZamknij.Name = "btnZamknij";
            btnZamknij.Size = new Size(100, 30);
            btnZamknij.TabIndex = 7;
            btnZamknij.Text = "Zamknij";
            btnZamknij.UseVisualStyleBackColor = true;
            btnZamknij.Click += btnZamknij_Click;
            // 
            // Form_Egzemplarze
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 414);
            StartPosition = FormStartPosition.CenterParent;
            Controls.Add(btnZamknij);
            Controls.Add(btnUsun);
            Controls.Add(btnWycofaj);
            Controls.Add(btnDodaj);
            Controls.Add(txtSygnatura);
            Controls.Add(lblSygnatura);
            Controls.Add(dgvEgzemplarze);
            Controls.Add(lblPozycja);
            Name = "Form_Egzemplarze";
            Text = "Egzemplarze";
            Load += Form_Egzemplarze_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEgzemplarze).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPozycja;
        private DataGridView dgvEgzemplarze;
        private Label lblSygnatura;
        private TextBox txtSygnatura;
        private Button btnDodaj;
        private Button btnWycofaj;
        private Button btnUsun;
        private Button btnZamknij;
    }
}
