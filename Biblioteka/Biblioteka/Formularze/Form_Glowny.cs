using Biblioteka.Dane;
using Biblioteka.Model;

namespace Biblioteka.Formularze
{
    partial class Form_Glowny : Form
    {
        public Form_Glowny()
        {
            InitializeComponent();
        }

        private void btnKatalog_Click(object sender, EventArgs e)
        {
            new Form_Katalog().ShowDialog(this);
        }

        private void btnCzytelnicy_Click(object sender, EventArgs e)
        {
            new Form_Czytelnicy().ShowDialog(this);
        }

        private void btnWypozyczenia_Click(object sender, EventArgs e)
        {
            new Form_Wypozyczenia().ShowDialog(this);
        }

        private void btnRezerwacje_Click(object sender, EventArgs e)
        {
            new Form_Rezerwacje().ShowDialog(this);
        }

        private void btnKary_Click(object sender, EventArgs e)
        {
            new Form_Kary().ShowDialog(this);
        }

        private void btnSlowniki_Click(object sender, EventArgs e)
        {
            new Form_Slowniki().ShowDialog(this);
        }

        // Funkcja do odswiezania statystyk na glownym oknie
        private void Form_Glowny_Activated(object sender, EventArgs e)
        {
            try
            {
                List<Wypozyczenie> aktywne = new Wypozyczenia_Repozytorium().Pobierz_Wszystkie(true);
                int przetrzymane = 0;
                foreach (Wypozyczenie wypozyczenie in aktywne)
                {
                    if (wypozyczenie.Dni_Opoznienia() > 0)
                    {
                        przetrzymane++;
                    }
                }

                decimal suma_kar = 0;
                foreach (Kara kara in new Kary_Repozytorium().Pobierz_Wszystkie(true))
                {
                    suma_kar += kara.Kwota;
                }

                lblStatystyki.Text = "Aktywne wypożyczenia: " + aktywne.Count + "\n" +
                                     "Przetrzymane: " + przetrzymane + "\n" +
                                     "Niezapłacone kary: " + suma_kar.ToString("0.00") + " zł";
            }
            catch (Exception ex)
            {
                lblStatystyki.Text = "Błąd odczytu bazy: " + ex.Message;
            }
        }
    }
}
