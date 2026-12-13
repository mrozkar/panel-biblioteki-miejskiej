using Biblioteka.Dane;
using Biblioteka.Model;
using Microsoft.Data.Sqlite;

namespace Biblioteka.Formularze
{
    partial class Form_Katalog : Form
    {
        private Pozycje_Repozytorium _repozytorium = new Pozycje_Repozytorium();
        private List<Pozycja> _pozycje = new List<Pozycja>();

        public Form_Katalog()
        {
            InitializeComponent();
        }

        private void Form_Katalog_Load(object sender, EventArgs e)
        {
            cmbTyp.Items.Add("Wszystkie");
            cmbTyp.Items.Add("Książka");
            cmbTyp.Items.Add("Czasopismo");
            cmbTyp.Items.Add("Audiobook");
            cmbTyp.SelectedIndex = 0;

            Wczytaj_Pozycje();
        }

        private void Wczytaj_Pozycje()
        {
            try
            {
                _pozycje = _repozytorium.Pobierz_Wszystkie();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nie udało się wczytać katalogu:\n" + ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Pokaz_Pozycje();
        }

        // Funkcja do filtrowania pozycji po tekscie i typie
        private void Pokaz_Pozycje()
        {
            string szukaj = txtSzukaj.Text.Trim().ToLower();
            string typ = cmbTyp.Text;
            List<Pozycja> wynik = new List<Pozycja>();

            foreach (Pozycja pozycja in _pozycje)
            {
                if (typ != "Wszystkie" && pozycja.Typ != typ)
                {
                    continue;
                }
                if (szukaj != "" && !pozycja.Tytul.ToLower().Contains(szukaj) && !pozycja.Autorzy.ToLower().Contains(szukaj))
                {
                    continue;
                }
                wynik.Add(pozycja);
            }

            dgvPozycje.DataSource = null;
            dgvPozycje.DataSource = wynik;
            Tabela_Pomocnik.Ustaw_Kolumny(dgvPozycje, "Id", "Id_Kategorii", "Id_Wydawnictwa", "Id_Autorow");
            dgvPozycje.Columns["Tytul"].FillWeight = 160;
            dgvPozycje.Columns["Szczegoly"].FillWeight = 200;
            dgvPozycje.Columns["Rok_Wydania"].FillWeight = 50;
            dgvPozycje.Columns["Dostepne"].FillWeight = 70;
        }

        private void txtSzukaj_TextChanged(object sender, EventArgs e)
        {
            Pokaz_Pozycje();
        }

        private void cmbTyp_SelectedIndexChanged(object sender, EventArgs e)
        {
            Pokaz_Pozycje();
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            Form_Pozycja_Edycja okno = new Form_Pozycja_Edycja(null);
            if (okno.ShowDialog(this) == DialogResult.OK)
            {
                Wczytaj_Pozycje();
            }
        }

        private void btnEdytuj_Click(object sender, EventArgs e)
        {
            Pozycja zaznaczona = Tabela_Pomocnik.Zaznaczony<Pozycja>(dgvPozycje);
            if (zaznaczona == null)
            {
                MessageBox.Show("Zaznacz pozycję na liście.");
                return;
            }

            // pobieramy jeszcze raz zeby miec liste autorow
            Pozycja pozycja = _repozytorium.Pobierz(zaznaczona.Id);
            Form_Pozycja_Edycja okno = new Form_Pozycja_Edycja(pozycja);
            if (okno.ShowDialog(this) == DialogResult.OK)
            {
                Wczytaj_Pozycje();
            }
        }

        private void dgvPozycje_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEdytuj_Click(sender, e);
            }
        }

        private void btnUsun_Click(object sender, EventArgs e)
        {
            Pozycja pozycja = Tabela_Pomocnik.Zaznaczony<Pozycja>(dgvPozycje);
            if (pozycja == null)
            {
                MessageBox.Show("Zaznacz pozycję na liście.");
                return;
            }

            if (MessageBox.Show("Usunąć pozycję \"" + pozycja.Tytul + "\"?", "Usuwanie", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _repozytorium.Usun(pozycja.Id);
                Wczytaj_Pozycje();
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                // 19 - naruszenie klucza obcego
                MessageBox.Show("Nie można usunąć pozycji, która ma egzemplarze lub rezerwacje.", "Uwaga", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEgzemplarze_Click(object sender, EventArgs e)
        {
            Pozycja pozycja = Tabela_Pomocnik.Zaznaczony<Pozycja>(dgvPozycje);
            if (pozycja == null)
            {
                MessageBox.Show("Zaznacz pozycję na liście.");
                return;
            }
            new Form_Egzemplarze(pozycja).ShowDialog(this);
        }

        private void btnZamknij_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
