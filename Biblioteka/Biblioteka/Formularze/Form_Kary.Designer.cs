namespace Biblioteka.Formularze
{
    partial class Form_Kary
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
            chkTylkoNiezaplacone = new CheckBox();
            dgvKary = new DataGridView();
            lblSuma = new Label();
            btnZaplac = new Button();
            btnZamknij = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvKary).BeginInit();
            SuspendLayout();
            // 
            // chkTylkoNiezaplacone
            // 
            chkTylkoNiezaplacone.AutoSize = true;
            chkTylkoNiezaplacone.CheckState = CheckState.Checked;
            chkTylkoNiezaplacone.Checked = true;
            chkTylkoNiezaplacone.Location = new Point(12, 12);
            chkTylkoNiezaplacone.Name = "chkTylkoNiezaplacone";
            chkTylkoNiezaplacone.Size = new Size(151, 19);
            chkTylkoNiezaplacone.TabIndex = 0;
            chkTylkoNiezaplacone.Text = "Tylko niezapłacone";
            chkTylkoNiezaplacone.UseVisualStyleBackColor = true;
            chkTylkoNiezaplacone.CheckedChanged += chkTylkoNiezaplacone_CheckedChanged;
            // 
            // dgvKary
            // 
            dgvKary.AllowUserToAddRows = false;
            dgvKary.AllowUserToDeleteRows = false;
            dgvKary.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKary.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKary.Location = new Point(12, 40);
            dgvKary.MultiSelect = false;
            dgvKary.Name = "dgvKary";
            dgvKary.ReadOnly = true;
            dgvKary.RowHeadersVisible = false;
            dgvKary.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKary.Size = new Size(776, 380);
            dgvKary.TabIndex = 1;
            // 
            // lblSuma
            // 
            lblSuma.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSuma.AutoSize = true;
            lblSuma.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSuma.Location = new Point(12, 442);
            lblSuma.Name = "lblSuma";
            lblSuma.Size = new Size(32, 15);
            lblSuma.TabIndex = 2;
            lblSuma.Text = "Suma:";
            // 
            // btnZaplac
            // 
            btnZaplac.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnZaplac.Location = new Point(582, 435);
            btnZaplac.Name = "btnZaplac";
            btnZaplac.Size = new Size(100, 30);
            btnZaplac.TabIndex = 3;
            btnZaplac.Text = "Zapłać";
            btnZaplac.UseVisualStyleBackColor = true;
            btnZaplac.Click += btnZaplac_Click;
            // 
            // btnZamknij
            // 
            btnZamknij.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnZamknij.Location = new Point(688, 435);
            btnZamknij.Name = "btnZamknij";
            btnZamknij.Size = new Size(100, 30);
            btnZamknij.TabIndex = 4;
            btnZamknij.Text = "Zamknij";
            btnZamknij.UseVisualStyleBackColor = true;
            btnZamknij.Click += btnZamknij_Click;
            // 
            // Form_Kary
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 477);
            StartPosition = FormStartPosition.CenterParent;
            Controls.Add(btnZamknij);
            Controls.Add(btnZaplac);
            Controls.Add(lblSuma);
            Controls.Add(dgvKary);
            Controls.Add(chkTylkoNiezaplacone);
            Name = "Form_Kary";
            Text = "Kary za przetrzymanie";
            Load += Form_Kary_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKary).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkTylkoNiezaplacone;
        private DataGridView dgvKary;
        private Label lblSuma;
        private Button btnZaplac;
        private Button btnZamknij;
    }
}
