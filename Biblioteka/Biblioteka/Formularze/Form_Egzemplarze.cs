using Biblioteka.Dane;
using Biblioteka.Model;
using Microsoft.Data.Sqlite;

namespace Biblioteka.Formularze
{
    partial class Form_Egzemplarze : Form
    {
        private Pozycja _pozycja;
        private Egzemplarze_Repozytorium _repozytorium = new Egzemplarze_Repozytorium();

        public Form_Egzemplarze(Pozycja pozycja)
        {
            InitializeComponent();
            _pozycja = pozycja;
        }

        private void Form_Egzemplarze_Load(object sender, EventArgs e)
        {
            lblPozycja.Text = _pozycja.ToString();
            Wczytaj_Egzemplarze();
        }

        private void Wczytaj_Egzemplarze()
        {
            try
            {
                List<Egzemplarz> egzemplarze = _repozytorium.Pobierz_Dla_Pozycji(_pozycja.Id);
                dgvEgzemplarze.DataSource = null;
                dgvEgzemplarze.DataSource = egzemplarze;
                Tabela_Pomocnik.Ustaw_Kolumny(dgvEgzemplarze, "Id", "Id_Pozycji", "Tytul");
                txtSygnatura.Text = Zaproponuj_Sygnature(egzemplarze.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Funkcja do proponowania sygnatury np. K-001-3
        private string Zaproponuj_Sygnature(int ile_jest)
        {
            string litera = "K";
            if (_pozycja is Czasopismo)
            {
                litera = "C";
            }
            else if (_pozycja is Audiobook)
            {
                litera = "A";
            }
            return litera + "-" + _pozycja.Id.ToString("000") + "-" + (ile_jest + 1);
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            if (txtSygnatura.Text.Trim() == "")
            {
                MessageBox.Show("Podaj sygnaturę egzemplarza.");
                return;
            }

            try
            {
                Egzemplarz egzemplarz = new Egzemplarz(0, _pozycja.Id, txtSygnatura.Text.Trim(), Egzemplarz.Dostepny);
                _repozytorium.Dodaj(egzemplarz);
                Wczytaj_Egzemplarze();
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                MessageBox.Show("Egzemplarz o takiej sygnaturze już istnieje.", "Uwaga", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnWycofaj_Click(object sender, EventArgs e)
        {
            Egzemplarz egzemplarz = Tabela_Pomocnik.Zaznaczony<Egzemplarz>(dgvEgzemplarze);
            if (egzemplarz == null)
            {
                MessageBox.Show("Zaznacz egzemplarz.");
                return;
            }
            if (egzemplarz.Status == Egzemplarz.Wypozyczony)
            {
                MessageBox.Show("Egzemplarz jest wypożyczony, najpierw musi wrócić do biblioteki.");
                return;
            }

            string nowy_status = Egzemplarz.Wycofany;
            if (egzemplarz.Status == Egzemplarz.Wycofany)
            {
                nowy_status = Egzemplarz.Dostepny;
            }

            _repozytorium.Zmien_Status(egzemplarz.Id, nowy_status);
            Wczytaj_Egzemplarze();
        }

        private void btnUsun_Click(object sender, EventArgs e)
        {
            Egzemplarz egzemplarz = Tabela_Pomocnik.Zaznaczony<Egzemplarz>(dgvEgzemplarze);
            if (egzemplarz == null)
            {
                MessageBox.Show("Zaznacz egzemplarz.");
                return;
            }

            if (MessageBox.Show("Usunąć egzemplarz " + egzemplarz.Sygnatura + "?", "Usuwanie", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _repozytorium.Usun(egzemplarz.Id);
                Wczytaj_Egzemplarze();
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                MessageBox.Show("Egzemplarz był już wypożyczany, można go tylko wycofać.", "Uwaga", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnZamknij_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
