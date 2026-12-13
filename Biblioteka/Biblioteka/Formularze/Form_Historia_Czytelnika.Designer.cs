namespace Biblioteka.Formularze
{
    partial class Form_Historia_Czytelnika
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
            lblCzytelnik = new Label();
            dgvHistoria = new DataGridView();
            lblKary = new Label();
            btnZamknij = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvHistoria).BeginInit();
            SuspendLayout();
            // 
            // lblCzytelnik
            // 
            lblCzytelnik.AutoSize = true;
            lblCzytelnik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCzytelnik.Location = new Point(12, 12);
            lblCzytelnik.Name = "lblCzytelnik";
            lblCzytelnik.Size = new Size(58, 15);
            lblCzytelnik.TabIndex = 0;
            lblCzytelnik.Text = "Czytelnik";
            // 
            // dgvHistoria
            // 
            dgvHistoria.AllowUserToAddRows = false;
            dgvHistoria.AllowUserToDeleteRows = false;
            dgvHistoria.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvHistoria.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistoria.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistoria.Location = new Point(12, 40);
            dgvHistoria.MultiSelect = false;
            dgvHistoria.Name = "dgvHistoria";
            dgvHistoria.ReadOnly = true;
            dgvHistoria.RowHeadersVisible = false;
            dgvHistoria.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistoria.Size = new Size(736, 320);
            dgvHistoria.TabIndex = 1;
            // 
            // lblKary
            // 
            lblKary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblKary.AutoSize = true;
            lblKary.Location = new Point(12, 380);
            lblKary.Name = "lblKary";
            lblKary.Size = new Size(117, 15);
            lblKary.TabIndex = 2;
            lblKary.Text = "Niezapłacone kary:";
            // 
            // btnZamknij
            // 
            btnZamknij.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnZamknij.Location = new Point(648, 372);
            btnZamknij.Name = "btnZamknij";
            btnZamknij.Size = new Size(100, 30);
            btnZamknij.TabIndex = 3;
            btnZamknij.Text = "Zamknij";
            btnZamknij.UseVisualStyleBackColor = true;
            btnZamknij.Click += btnZamknij_Click;
            // 
            // Form_Historia_Czytelnika
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 414);
            StartPosition = FormStartPosition.CenterParent;
            Controls.Add(btnZamknij);
            Controls.Add(lblKary);
            Controls.Add(dgvHistoria);
            Controls.Add(lblCzytelnik);
            Name = "Form_Historia_Czytelnika";
            Text = "Historia wypożyczeń";
            Load += Form_Historia_Czytelnika_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHistoria).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCzytelnik;
        private DataGridView dgvHistoria;
        private Label lblKary;
        private Button btnZamknij;
    }
}
