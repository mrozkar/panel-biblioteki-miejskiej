namespace Biblioteka.Formularze
{
    partial class Form_Glowny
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
            lblTytul = new Label();
            btnKatalog = new Button();
            btnCzytelnicy = new Button();
            btnWypozyczenia = new Button();
            btnRezerwacje = new Button();
            btnKary = new Button();
            btnSlowniki = new Button();
            lblStatystyki = new Label();
            SuspendLayout();
            // 
            // lblTytul
            // 
            lblTytul.AutoSize = true;
            lblTytul.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTytul.Location = new Point(20, 20);
            lblTytul.Name = "lblTytul";
            lblTytul.Size = new Size(234, 15);
            lblTytul.TabIndex = 0;
            lblTytul.Text = "Panel zarządzania biblioteką miejską";
            // 
            // btnKatalog
            // 
            btnKatalog.Location = new Point(20, 60);
            btnKatalog.Name = "btnKatalog";
            btnKatalog.Size = new Size(320, 40);
            btnKatalog.TabIndex = 1;
            btnKatalog.Text = "Katalog zbiorów";
            btnKatalog.UseVisualStyleBackColor = true;
            btnKatalog.Click += btnKatalog_Click;
            // 
            // btnCzytelnicy
            // 
            btnCzytelnicy.Location = new Point(20, 106);
            btnCzytelnicy.Name = "btnCzytelnicy";
            btnCzytelnicy.Size = new Size(320, 40);
            btnCzytelnicy.TabIndex = 2;
            btnCzytelnicy.Text = "Czytelnicy";
            btnCzytelnicy.UseVisualStyleBackColor = true;
            btnCzytelnicy.Click += btnCzytelnicy_Click;
            // 
            // btnWypozyczenia
            // 
            btnWypozyczenia.Location = new Point(20, 152);
            btnWypozyczenia.Name = "btnWypozyczenia";
            btnWypozyczenia.Size = new Size(320, 40);
            btnWypozyczenia.TabIndex = 3;
            btnWypozyczenia.Text = "Wypożyczenia i zwroty";
            btnWypozyczenia.UseVisualStyleBackColor = true;
            btnWypozyczenia.Click += btnWypozyczenia_Click;
            // 
            // btnRezerwacje
            // 
            btnRezerwacje.Location = new Point(20, 198);
            btnRezerwacje.Name = "btnRezerwacje";
            btnRezerwacje.Size = new Size(320, 40);
            btnRezerwacje.TabIndex = 4;
            btnRezerwacje.Text = "Rezerwacje";
            btnRezerwacje.UseVisualStyleBackColor = true;
            btnRezerwacje.Click += btnRezerwacje_Click;
            // 
            // btnKary
            // 
            btnKary.Location = new Point(20, 244);
            btnKary.Name = "btnKary";
            btnKary.Size = new Size(320, 40);
            btnKary.TabIndex = 5;
            btnKary.Text = "Kary za przetrzymanie";
            btnKary.UseVisualStyleBackColor = true;
            btnKary.Click += btnKary_Click;
            // 
            // btnSlowniki
            // 
            btnSlowniki.Location = new Point(20, 290);
            btnSlowniki.Name = "btnSlowniki";
            btnSlowniki.Size = new Size(320, 40);
            btnSlowniki.TabIndex = 6;
            btnSlowniki.Text = "Kategorie, wydawnictwa, autorzy";
            btnSlowniki.UseVisualStyleBackColor = true;
            btnSlowniki.Click += btnSlowniki_Click;
            // 
            // lblStatystyki
            // 
            lblStatystyki.Location = new Point(20, 346);
            lblStatystyki.Name = "lblStatystyki";
            lblStatystyki.Size = new Size(320, 50);
            lblStatystyki.TabIndex = 7;
            lblStatystyki.Text = "";
            // 
            // Form_Glowny
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(360, 406);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Controls.Add(lblStatystyki);
            Controls.Add(btnSlowniki);
            Controls.Add(btnKary);
            Controls.Add(btnRezerwacje);
            Controls.Add(btnWypozyczenia);
            Controls.Add(btnCzytelnicy);
            Controls.Add(btnKatalog);
            Controls.Add(lblTytul);
            Name = "Form_Glowny";
            Text = "Biblioteka miejska";
            Activated += Form_Glowny_Activated;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTytul;
        private Button btnKatalog;
        private Button btnCzytelnicy;
        private Button btnWypozyczenia;
        private Button btnRezerwacje;
        private Button btnKary;
        private Button btnSlowniki;
        private Label lblStatystyki;
    }
}
