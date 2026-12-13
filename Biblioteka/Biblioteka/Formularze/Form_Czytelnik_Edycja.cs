using Biblioteka.Dane;
using Biblioteka.Model;
using Microsoft.Data.Sqlite;

namespace Biblioteka.Formularze
{
    partial class Form_Czytelnik_Edycja : Form
    {
        private Czytelnik _czytelnik;
        private Czytelnicy_Repozytorium _repozytorium = new Czytelnicy_Repozytorium();

        // czytelnik == null oznacza dodawanie nowego
        public Form_Czytelnik_Edycja(Czytelnik czytelnik)
        {
            InitializeComponent();
            _czytelnik = czytelnik;
        }

        private void Form_Czytelnik_Edycja_Load(object sender, EventArgs e)
        {
            if (_czytelnik == null)
            {
                Text = "Nowy czytelnik";
                txtKarta.Text = _repozytorium.Nastepny_Numer_Karty();
                dtpWaznosc.Value = DateTime.Today.AddYears(1);
                return;
            }

            Text = "Edycja czytelnika";
            txtImie.Text = _czytelnik.Imie;
            txtNazwisko.Text = _czytelnik.Nazwisko;
            txtKarta.Text = _czytelnik.Numer_Karty;
            txtEmail.Text = _czytelnik.Email;
            txtTelefon.Text = _czytelnik.Telefon;
            dtpWaznosc.Value = _czytelnik.Data_Waznosci_Karty;
        }

        private void btnPrzedluz_Click(object sender, EventArgs e)
        {
            // zmieniamy tylko pole w oknie, zapis dopiero po kliknieciu Zapisz
            dtpWaznosc.Value = Czytelnik.Data_Po_Przedluzeniu(dtpWaznosc.Value, 12);
        }

        private void btnZapisz_Click(object sender, EventArgs e)
        {
            if (txtEmail.Text.Trim() != "" && !txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Niepoprawny adres e-mail.");
                return;
            }

            int id = 0;
            if (_czytelnik != null)
            {
                id = _czytelnik.Id;
            }

            try
            {
                Czytelnik czytelnik = new Czytelnik(id, txtImie.Text, txtNazwisko.Text, txtKarta.Text,
                    txtEmail.Text.Trim(), txtTelefon.Text.Trim(), dtpWaznosc.Value.Date);

                if (_czytelnik == null)
                {
                    _repozytorium.Dodaj(czytelnik);
                }
                else
                {
                    _repozytorium.Edytuj(czytelnik);
                }

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Niepoprawne dane", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                MessageBox.Show("Czytelnik z takim numerem karty już istnieje.", "Uwaga", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nie udało się zapisać czytelnika:\n" + ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
