using Biblioteka.Dane;
using Biblioteka.Model;
using Microsoft.Data.Sqlite;

namespace Biblioteka.Formularze
{
    partial class Form_Czytelnicy : Form
    {
        private Czytelnicy_Repozytorium _repozytorium = new Czytelnicy_Repozytorium();
        private List<Czytelnik> _czytelnicy = new List<Czytelnik>();

        public Form_Czytelnicy()
        {
            InitializeComponent();
        }

        private void Form_Czytelnicy_Load(object sender, EventArgs e)
        {
            Wczytaj_Czytelnikow();
        }

        private void Wczytaj_Czytelnikow()
        {
            try
            {
                _czytelnicy = _repozytorium.Pobierz_Wszystkich();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nie udało się wczytać czytelników:\n" + ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Pokaz_Czytelnikow();
        }

        // Funkcja do wyszukiwania po imieniu, nazwisku albo numerze karty
        private void Pokaz_Czytelnikow()
        {
            string szukaj = txtSzukaj.Text.Trim().ToLower();
            List<Czytelnik> wynik = new List<Czytelnik>();

            foreach (Czytelnik czytelnik in _czytelnicy)
            {
                string tekst = (czytelnik.Imie + " " + czytelnik.Nazwisko + " " + czytelnik.Numer_Karty).ToLower();
                if (szukaj == "" || tekst.Contains(szukaj))
                {
                    wynik.Add(czytelnik);
                }
            }

            dgvCzytelnicy.DataSource = null;
            dgvCzytelnicy.DataSource = wynik;
            Tabela_Pomocnik.Ustaw_Kolumny(dgvCzytelnicy, "Id");

            // imie i nazwisko sa w klasie Osoba, wiec przesuwamy je na poczatek
            dgvCzytelnicy.Columns["Imie"].DisplayIndex = 0;
            dgvCzytelnicy.Columns["Nazwisko"].DisplayIndex = 1;
        }

        private void txtSzukaj_TextChanged(object sender, EventArgs e)
        {
            Pokaz_Czytelnikow();
        }

        // czytelnicy z niewazna karta na czerwono
        private void dgvCzytelnicy_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            Czytelnik czytelnik = dgvCzytelnicy.Rows[e.RowIndex].DataBoundItem as Czytelnik;
            if (czytelnik != null && !czytelnik.Czy_Karta_Wazna())
            {
                e.CellStyle.BackColor = Color.MistyRose;
            }
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            Form_Czytelnik_Edycja okno = new Form_Czytelnik_Edycja(null);
            if (okno.ShowDialog(this) == DialogResult.OK)
            {
                Wczytaj_Czytelnikow();
            }
        }

        private void btnEdytuj_Click(object sender, EventArgs e)
        {
            Czytelnik czytelnik = Tabela_Pomocnik.Zaznaczony<Czytelnik>(dgvCzytelnicy);
            if (czytelnik == null)
            {
                MessageBox.Show("Zaznacz czytelnika na liście.");
                return;
            }

            Form_Czytelnik_Edycja okno = new Form_Czytelnik_Edycja(czytelnik);
            if (okno.ShowDialog(this) == DialogResult.OK)
            {
                Wczytaj_Czytelnikow();
            }
        }

        private void dgvCzytelnicy_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEdytuj_Click(sender, e);
            }
        }

        private void btnUsun_Click(object sender, EventArgs e)
        {
            Czytelnik czytelnik = Tabela_Pomocnik.Zaznaczony<Czytelnik>(dgvCzytelnicy);
            if (czytelnik == null)
            {
                MessageBox.Show("Zaznacz czytelnika na liście.");
                return;
            }

            if (MessageBox.Show("Usunąć czytelnika " + czytelnik.Pelne_Imie() + "?", "Usuwanie", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _repozytorium.Usun(czytelnik.Id);
                Wczytaj_Czytelnikow();
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                MessageBox.Show("Nie można usunąć czytelnika, który ma wypożyczenia lub rezerwacje.", "Uwaga", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnHistoria_Click(object sender, EventArgs e)
        {
            Czytelnik czytelnik = Tabela_Pomocnik.Zaznaczony<Czytelnik>(dgvCzytelnicy);
            if (czytelnik == null)
            {
                MessageBox.Show("Zaznacz czytelnika na liście.");
                return;
            }
            new Form_Historia_Czytelnika(czytelnik).ShowDialog(this);
        }

        private void btnZamknij_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
