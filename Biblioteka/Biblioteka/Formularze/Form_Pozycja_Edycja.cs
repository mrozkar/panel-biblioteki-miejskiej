using Biblioteka.Dane;
using Biblioteka.Model;

namespace Biblioteka.Formularze
{
    partial class Form_Pozycja_Edycja : Form
    {
        private Pozycja _pozycja;
        private Pozycje_Repozytorium _repozytorium = new Pozycje_Repozytorium();

        // pozycja == null oznacza dodawanie nowej
        public Form_Pozycja_Edycja(Pozycja pozycja)
        {
            InitializeComponent();
            _pozycja = pozycja;
        }

        private void Form_Pozycja_Edycja_Load(object sender, EventArgs e)
        {
            cmbTyp.Items.Add("Książka");
            cmbTyp.Items.Add("Czasopismo");
            cmbTyp.Items.Add("Audiobook");

            try
            {
                cmbKategoria.DataSource = new Kategorie_Repozytorium().Pobierz_Wszystkie();

                List<Wydawnictwo> wydawnictwa = new Wydawnictwa_Repozytorium().Pobierz_Wszystkie();
                wydawnictwa.Insert(0, new Wydawnictwo(0, "(brak)", null));
                cmbWydawnictwo.DataSource = wydawnictwa;

                foreach (Autor autor in new Autorzy_Repozytorium().Pobierz_Wszystkich())
                {
                    clbAutorzy.Items.Add(autor);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nie udało się wczytać danych:\n" + ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (_pozycja == null)
            {
                Text = "Nowa pozycja";
                numRok.Value = DateTime.Today.Year;
                cmbTyp.SelectedIndex = 0;
                return;
            }

            Text = "Edycja pozycji";
            Wypelnij_Pola();
        }

        // Funkcja do wpisania danych edytowanej pozycji do pol
        private void Wypelnij_Pola()
        {
            txtTytul.Text = _pozycja.Tytul;
            numRok.Value = _pozycja.Rok_Wydania;

            foreach (Kategoria kategoria in cmbKategoria.Items)
            {
                if (kategoria.Id == _pozycja.Id_Kategorii)
                {
                    cmbKategoria.SelectedItem = kategoria;
                }
            }
            foreach (Wydawnictwo wydawnictwo in cmbWydawnictwo.Items)
            {
                if (wydawnictwo.Id == _pozycja.Id_Wydawnictwa)
                {
                    cmbWydawnictwo.SelectedItem = wydawnictwo;
                }
            }
            for (int i = 0; i < clbAutorzy.Items.Count; i++)
            {
                Autor autor = (Autor)clbAutorzy.Items[i];
                if (_pozycja.Id_Autorow.Contains(autor.Id))
                {
                    clbAutorzy.SetItemChecked(i, true);
                }
            }

            if (_pozycja is Ksiazka ksiazka)
            {
                cmbTyp.SelectedIndex = 0;
                txtIsbn.Text = ksiazka.ISBN;
                numStrony.Value = Math.Max(1, ksiazka.Liczba_Stron);
            }
            else if (_pozycja is Czasopismo czasopismo)
            {
                cmbTyp.SelectedIndex = 1;
                txtIssn.Text = czasopismo.ISSN;
                numNumer.Value = Math.Max(1, czasopismo.Numer_Wydania);
            }
            else if (_pozycja is Audiobook audiobook)
            {
                cmbTyp.SelectedIndex = 2;
                numCzas.Value = Math.Max(1, audiobook.Czas_Trwania_Min);
                txtLektor.Text = audiobook.Lektor;
            }
        }

        // wlaczamy tylko pola pasujace do wybranego typu
        private void cmbTyp_SelectedIndexChanged(object sender, EventArgs e)
        {
            grpKsiazka.Enabled = cmbTyp.SelectedIndex == 0;
            grpCzasopismo.Enabled = cmbTyp.SelectedIndex == 1;
            grpAudiobook.Enabled = cmbTyp.SelectedIndex == 2;
        }

        private void btnZapisz_Click(object sender, EventArgs e)
        {
            if (cmbKategoria.SelectedItem == null)
            {
                MessageBox.Show("Wybierz kategorię.");
                return;
            }

            int id = 0;
            if (_pozycja != null)
            {
                id = _pozycja.Id;
            }

            try
            {
                Pozycja pozycja;
                string tytul = txtTytul.Text;
                int rok = (int)numRok.Value;

                if (cmbTyp.SelectedIndex == 0)
                {
                    pozycja = new Ksiazka(id, tytul, rok, txtIsbn.Text, (int)numStrony.Value);
                }
                else if (cmbTyp.SelectedIndex == 1)
                {
                    pozycja = new Czasopismo(id, tytul, rok, txtIssn.Text, (int)numNumer.Value);
                }
                else
                {
                    pozycja = new Audiobook(id, tytul, rok, (int)numCzas.Value, txtLektor.Text);
                }

                pozycja.Id_Kategorii = ((Kategoria)cmbKategoria.SelectedItem).Id;
                pozycja.Id_Wydawnictwa = ((Wydawnictwo)cmbWydawnictwo.SelectedItem).Id;
                foreach (Autor autor in clbAutorzy.CheckedItems)
                {
                    pozycja.Id_Autorow.Add(autor.Id);
                }

                if (_pozycja == null)
                {
                    _repozytorium.Dodaj(pozycja);
                }
                else
                {
                    _repozytorium.Edytuj(pozycja);
                }

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Niepoprawne dane", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nie udało się zapisać pozycji:\n" + ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
