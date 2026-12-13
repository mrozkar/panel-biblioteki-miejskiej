namespace Biblioteka.Formularze
{
    partial class Form_Czytelnicy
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
            dgvCzytelnicy = new DataGridView();
            btnDodaj = new Button();
            btnEdytuj = new Button();
            btnUsun = new Button();
            btnHistoria = new Button();
            lblLegenda = new Label();
            btnZamknij = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCzytelnicy).BeginInit();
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
            // dgvCzytelnicy
            // 
            dgvCzytelnicy.AllowUserToAddRows = false;
            dgvCzytelnicy.AllowUserToDeleteRows = false;
            dgvCzytelnicy.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCzytelnicy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCzytelnicy.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCzytelnicy.Location = new Point(12, 45);
            dgvCzytelnicy.MultiSelect = false;
            dgvCzytelnicy.Name = "dgvCzytelnicy";
            dgvCzytelnicy.ReadOnly = true;
            dgvCzytelnicy.RowHeadersVisible = false;
            dgvCzytelnicy.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCzytelnicy.Size = new Size(876, 420);
            dgvCzytelnicy.TabIndex = 2;
            dgvCzytelnicy.CellDoubleClick += dgvCzytelnicy_CellDoubleClick;
            dgvCzytelnicy.CellFormatting += dgvCzytelnicy_CellFormatting;
            // 
            // btnDodaj
            // 
            btnDodaj.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDodaj.Location = new Point(12, 477);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(100, 30);
            btnDodaj.TabIndex = 3;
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
            btnEdytuj.TabIndex = 4;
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
            btnUsun.TabIndex = 5;
            btnUsun.Text = "Usuń";
            btnUsun.UseVisualStyleBackColor = true;
            btnUsun.Click += btnUsun_Click;
            // 
            // btnHistoria
            // 
            btnHistoria.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnHistoria.Location = new Point(330, 477);
            btnHistoria.Name = "btnHistoria";
            btnHistoria.Size = new Size(150, 30);
            btnHistoria.TabIndex = 6;
            btnHistoria.Text = "Historia wypożyczeń";
            btnHistoria.UseVisualStyleBackColor = true;
            btnHistoria.Click += btnHistoria_Click;
            // 
            // lblLegenda
            // 
            lblLegenda.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblLegenda.AutoSize = true;
            lblLegenda.Location = new Point(500, 485);
            lblLegenda.Name = "lblLegenda";
            lblLegenda.Size = new Size(227, 15);
            lblLegenda.TabIndex = 7;
            lblLegenda.Text = "Na czerwono: karta straciła ważność";
            // 
            // btnZamknij
            // 
            btnZamknij.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnZamknij.Location = new Point(788, 477);
            btnZamknij.Name = "btnZamknij";
            btnZamknij.Size = new Size(100, 30);
            btnZamknij.TabIndex = 8;
            btnZamknij.Text = "Zamknij";
            btnZamknij.UseVisualStyleBackColor = true;
            btnZamknij.Click += btnZamknij_Click;
            // 
            // Form_Czytelnicy
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 520);
            StartPosition = FormStartPosition.CenterParent;
            Controls.Add(btnZamknij);
            Controls.Add(lblLegenda);
            Controls.Add(btnHistoria);
            Controls.Add(btnUsun);
            Controls.Add(btnEdytuj);
            Controls.Add(btnDodaj);
            Controls.Add(dgvCzytelnicy);
            Controls.Add(txtSzukaj);
            Controls.Add(lblSzukaj);
            Name = "Form_Czytelnicy";
            Text = "Czytelnicy";
            Load += Form_Czytelnicy_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCzytelnicy).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSzukaj;
        private TextBox txtSzukaj;
        private DataGridView dgvCzytelnicy;
        private Button btnDodaj;
        private Button btnEdytuj;
        private Button btnUsun;
        private Button btnHistoria;
        private Label lblLegenda;
        private Button btnZamknij;
    }
}
