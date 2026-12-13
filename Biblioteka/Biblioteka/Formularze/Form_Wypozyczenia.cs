using Biblioteka.Dane;
using Biblioteka.Logika;
using Biblioteka.Model;

namespace Biblioteka.Formularze
{
    partial class Form_Wypozyczenia : Form
    {
        private Biblioteka_Serwis _serwis = new Biblioteka_Serwis();
        private Wypozyczenia_Repozytorium _repozytorium = new Wypozyczenia_Repozytorium();

        public Form_Wypozyczenia()
        {
            InitializeComponent();
        }

        private void Form_Wypozyczenia_Load(object sender, EventArgs e)
        {
            Wczytaj_Listy_Wyboru();
            Wczytaj_Wypozyczenia();
        }

        private void Wczytaj_Listy_Wyboru()
        {
            try
            {
                cmbCzytelnik.DataSource = new Czytelnicy_Repozytorium().Pobierz_Wszystkich();
                cmbEgzemplarz.DataSource = new Egzemplarze_Repozytorium().Pobierz_Dostepne();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Wczytaj_Wypozyczenia()
        {
            try
            {
                dgvWypozyczenia.DataSource = null;
                dgvWypozyczenia.DataSource = _repozytorium.Pobierz_Wszystkie(chkTylkoAktywne.Checked);
                Tabela_Pomocnik.Ustaw_Kolumny(dgvWypozyczenia, "Id", "Id_Egzemplarza", "Id_Czytelnika");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkTylkoAktywne_CheckedChanged(object sender, EventArgs e)
        {
            Wczytaj_Wypozyczenia();
        }

        // przetrzymane wypozyczenia na czerwono
        private void dgvWypozyczenia_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            Wypozyczenie wypozyczenie = dgvWypozyczenia.Rows[e.RowIndex].DataBoundItem as Wypozyczenie;
            if (wypozyczenie != null && !wypozyczenie.Czy_Zwrocone() && wypozyczenie.Dni_Opoznienia() > 0)
            {
                e.CellStyle.BackColor = Color.MistyRose;
            }
        }

        private void btnWypozycz_Click(object sender, EventArgs e)
        {
            Czytelnik czytelnik = cmbCzytelnik.SelectedItem as Czytelnik;
            Egzemplarz egzemplarz = cmbEgzemplarz.SelectedItem as Egzemplarz;

            if (czytelnik == null || egzemplarz == null)
            {
                MessageBox.Show("Wybierz czytelnika i egzemplarz.");
                return;
            }

            try
            {
                DateTime termin = _serwis.Wypozycz(czytelnik.Id, egzemplarz.Id);
                MessageBox.Show("Wypożyczono \"" + egzemplarz.Tytul + "\".\nTermin zwrotu: " + termin.ToString("dd.MM.yyyy"),
                    "Wypożyczenie", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Wczytaj_Listy_Wyboru();
                Wczytaj_Wypozyczenia();
            }
            catch (Blad_Biblioteki ex)
            {
                MessageBox.Show(ex.Message, "Nie można wypożyczyć", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnZwroc_Click(object sender, EventArgs e)
        {
            Wypozyczenie wypozyczenie = Tabela_Pomocnik.Zaznaczony<Wypozyczenie>(dgvWypozyczenia);
            if (wypozyczenie == null)
            {
                MessageBox.Show("Zaznacz wypożyczenie na liście.");
                return;
            }

            if (wypozyczenie.Czy_Zwrocone())
            {
                MessageBox.Show("To wypożyczenie zostało już zwrócone.");
                return;
            }

            try
            {
                // najpierw pytamy, zwrot zapisujemy dopiero po kliknieciu Tak
                decimal kara = _serwis.Oblicz_Kare_Przy_Zwrocie(wypozyczenie);
                string pytanie = "Zwrot: \"" + wypozyczenie.Tytul + "\" (" + wypozyczenie.Czytelnik + ")\n\n";

                if (kara > 0)
                {
                    pytanie += "Zwrot po terminie (" + wypozyczenie.Dni_Opoznienia() + " dni).\n" +
                               "Zostanie naliczona kara: " + kara.ToString("0.00") + " zł\n\n";
                }
                else
                {
                    pytanie += "Zwrot w terminie, bez kary.\n\n";
                }
                pytanie += "Czy zatwierdzić zwrot?";

                if (MessageBox.Show(pytanie, "Zwrot", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                _serwis.Zwroc(wypozyczenie.Id);

                Wczytaj_Listy_Wyboru();
                Wczytaj_Wypozyczenia();
            }
            catch (Blad_Biblioteki ex)
            {
                MessageBox.Show(ex.Message, "Uwaga", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrzedluz_Click(object sender, EventArgs e)
        {
            Wypozyczenie wypozyczenie = Tabela_Pomocnik.Zaznaczony<Wypozyczenie>(dgvWypozyczenia);
            if (wypozyczenie == null)
            {
                MessageBox.Show("Zaznacz wypożyczenie na liście.");
                return;
            }

            try
            {
                DateTime termin = _serwis.Przedluz(wypozyczenie.Id);
                MessageBox.Show("Nowy termin zwrotu: " + termin.ToString("dd.MM.yyyy"), "Przedłużenie", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Wczytaj_Wypozyczenia();
            }
            catch (Blad_Biblioteki ex)
            {
                MessageBox.Show(ex.Message, "Nie można przedłużyć", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnZamknij_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
