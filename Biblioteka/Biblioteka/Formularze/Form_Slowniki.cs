using Biblioteka.Dane;
using Biblioteka.Model;
using Microsoft.Data.Sqlite;

namespace Biblioteka.Formularze
{
    partial class Form_Slowniki : Form
    {
        private Kategorie_Repozytorium _kategorie = new Kategorie_Repozytorium();
        private Wydawnictwa_Repozytorium _wydawnictwa = new Wydawnictwa_Repozytorium();
        private Autorzy_Repozytorium _autorzy = new Autorzy_Repozytorium();

        public Form_Slowniki()
        {
            InitializeComponent();
        }

        private void Form_Slowniki_Load(object sender, EventArgs e)
        {
            try
            {
                Wczytaj_Kategorie();
                Wczytaj_Wydawnictwa();
                Wczytaj_Autorow();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Pokaz_Blad_Usuwania(Exception ex)
        {
            if (ex is SqliteException blad && blad.SqliteErrorCode == 19)
            {
                MessageBox.Show("Nie można usunąć, bo ten wpis jest używany w katalogu.", "Uwaga", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show(ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- Kategorie ----------

        private void Wczytaj_Kategorie()
        {
            dgvKategorie.DataSource = null;
            dgvKategorie.DataSource = _kategorie.Pobierz_Wszystkie();
            Tabela_Pomocnik.Ustaw_Kolumny(dgvKategorie, "Id");
        }

        private void dgvKategorie_SelectionChanged(object sender, EventArgs e)
        {
            Kategoria kategoria = Tabela_Pomocnik.Zaznaczony<Kategoria>(dgvKategorie);
            if (kategoria != null)
            {
                txtNazwaKat.Text = kategoria.Nazwa;
            }
        }

        private void btnDodajKat_Click(object sender, EventArgs e)
        {
            if (txtNazwaKat.Text.Trim() == "")
            {
                MessageBox.Show("Podaj nazwę kategorii.");
                return;
            }
            try
            {
                _kategorie.Dodaj(new Kategoria(0, txtNazwaKat.Text.Trim()));
                Wczytaj_Kategorie();
            }
            catch (SqliteException)
            {
                MessageBox.Show("Taka kategoria już istnieje.");
            }
        }

        private void btnZapiszKat_Click(object sender, EventArgs e)
        {
            Kategoria kategoria = Tabela_Pomocnik.Zaznaczony<Kategoria>(dgvKategorie);
            if (kategoria == null || txtNazwaKat.Text.Trim() == "")
            {
                MessageBox.Show("Zaznacz kategorię i podaj nazwę.");
                return;
            }
            try
            {
                kategoria.Nazwa = txtNazwaKat.Text.Trim();
                _kategorie.Edytuj(kategoria);
                Wczytaj_Kategorie();
            }
            catch (SqliteException)
            {
                MessageBox.Show("Taka kategoria już istnieje.");
                Wczytaj_Kategorie();
            }
        }

        private void btnUsunKat_Click(object sender, EventArgs e)
        {
            Kategoria kategoria = Tabela_Pomocnik.Zaznaczony<Kategoria>(dgvKategorie);
            if (kategoria == null)
            {
                return;
            }
            try
            {
                _kategorie.Usun(kategoria.Id);
                Wczytaj_Kategorie();
            }
            catch (Exception ex)
            {
                Pokaz_Blad_Usuwania(ex);
            }
        }

        // ---------- Wydawnictwa ----------

        private void Wczytaj_Wydawnictwa()
        {
            dgvWydawnictwa.DataSource = null;
            dgvWydawnictwa.DataSource = _wydawnictwa.Pobierz_Wszystkie();
            Tabela_Pomocnik.Ustaw_Kolumny(dgvWydawnictwa, "Id");
        }

        private void dgvWydawnictwa_SelectionChanged(object sender, EventArgs e)
        {
            Wydawnictwo wydawnictwo = Tabela_Pomocnik.Zaznaczony<Wydawnictwo>(dgvWydawnictwa);
            if (wydawnictwo != null)
            {
                txtNazwaWyd.Text = wydawnictwo.Nazwa;
                txtMiasto.Text = wydawnictwo.Miasto;
            }
        }

        private void btnDodajWyd_Click(object sender, EventArgs e)
        {
            if (txtNazwaWyd.Text.Trim() == "")
            {
                MessageBox.Show("Podaj nazwę wydawnictwa.");
                return;
            }
            try
            {
                _wydawnictwa.Dodaj(new Wydawnictwo(0, txtNazwaWyd.Text.Trim(), txtMiasto.Text.Trim()));
                Wczytaj_Wydawnictwa();
            }
            catch (SqliteException)
            {
                MessageBox.Show("Takie wydawnictwo już istnieje.");
            }
        }

        private void btnZapiszWyd_Click(object sender, EventArgs e)
        {
            Wydawnictwo wydawnictwo = Tabela_Pomocnik.Zaznaczony<Wydawnictwo>(dgvWydawnictwa);
            if (wydawnictwo == null || txtNazwaWyd.Text.Trim() == "")
            {
                MessageBox.Show("Zaznacz wydawnictwo i podaj nazwę.");
                return;
            }
            try
            {
                wydawnictwo.Nazwa = txtNazwaWyd.Text.Trim();
                wydawnictwo.Miasto = txtMiasto.Text.Trim();
                _wydawnictwa.Edytuj(wydawnictwo);
                Wczytaj_Wydawnictwa();
            }
            catch (SqliteException)
            {
                MessageBox.Show("Takie wydawnictwo już istnieje.");
                Wczytaj_Wydawnictwa();
            }
        }

        private void btnUsunWyd_Click(object sender, EventArgs e)
        {
            Wydawnictwo wydawnictwo = Tabela_Pomocnik.Zaznaczony<Wydawnictwo>(dgvWydawnictwa);
            if (wydawnictwo == null)
            {
                return;
            }
            try
            {
                _wydawnictwa.Usun(wydawnictwo.Id);
                Wczytaj_Wydawnictwa();
            }
            catch (Exception ex)
            {
                Pokaz_Blad_Usuwania(ex);
            }
        }

        // ---------- Autorzy ----------

        private void Wczytaj_Autorow()
        {
            dgvAutorzy.DataSource = null;
            dgvAutorzy.DataSource = _autorzy.Pobierz_Wszystkich();
            Tabela_Pomocnik.Ustaw_Kolumny(dgvAutorzy, "Id");
        }

        private void dgvAutorzy_SelectionChanged(object sender, EventArgs e)
        {
            Autor autor = Tabela_Pomocnik.Zaznaczony<Autor>(dgvAutorzy);
            if (autor != null)
            {
                txtImie.Text = autor.Imie;
                txtNazwisko.Text = autor.Nazwisko;
            }
        }

        private void btnDodajAut_Click(object sender, EventArgs e)
        {
            try
            {
                _autorzy.Dodaj(new Autor(0, txtImie.Text, txtNazwisko.Text));
                Wczytaj_Autorow();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnZapiszAut_Click(object sender, EventArgs e)
        {
            Autor autor = Tabela_Pomocnik.Zaznaczony<Autor>(dgvAutorzy);
            if (autor == null)
            {
                MessageBox.Show("Zaznacz autora.");
                return;
            }
            try
            {
                autor.Imie = txtImie.Text;
                autor.Nazwisko = txtNazwisko.Text;
                _autorzy.Edytuj(autor);
                Wczytaj_Autorow();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
                Wczytaj_Autorow();
            }
        }

        private void btnUsunAut_Click(object sender, EventArgs e)
        {
            Autor autor = Tabela_Pomocnik.Zaznaczony<Autor>(dgvAutorzy);
            if (autor == null)
            {
                return;
            }
            try
            {
                _autorzy.Usun(autor.Id);
                Wczytaj_Autorow();
            }
            catch (Exception ex)
            {
                Pokaz_Blad_Usuwania(ex);
            }
        }
    }
}
