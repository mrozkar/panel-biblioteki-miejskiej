using Biblioteka.Dane;
using Biblioteka.Logika;
using Biblioteka.Model;

namespace Biblioteka.Formularze
{
    partial class Form_Rezerwacje : Form
    {
        private Biblioteka_Serwis _serwis = new Biblioteka_Serwis();
        private Rezerwacje_Repozytorium _repozytorium = new Rezerwacje_Repozytorium();

        public Form_Rezerwacje()
        {
            InitializeComponent();
        }

        private void Form_Rezerwacje_Load(object sender, EventArgs e)
        {
            try
            {
                cmbCzytelnik.DataSource = new Czytelnicy_Repozytorium().Pobierz_Wszystkich();
                // rezerwowac mozna tylko pozycje bez wolnych egzemplarzy
                List<Pozycja> niedostepne = new List<Pozycja>();
                foreach (Pozycja pozycja in new Pozycje_Repozytorium().Pobierz_Wszystkie())
                {
                    if (pozycja.Dostepne == 0)
                    {
                        niedostepne.Add(pozycja);
                    }
                }
                cmbPozycja.DataSource = niedostepne;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Wczytaj_Rezerwacje();
        }

        private void Wczytaj_Rezerwacje()
        {
            try
            {
                dgvRezerwacje.DataSource = null;
                dgvRezerwacje.DataSource = _repozytorium.Pobierz_Wszystkie(chkTylkoAktywne.Checked);
                Tabela_Pomocnik.Ustaw_Kolumny(dgvRezerwacje, "Id", "Id_Pozycji", "Id_Czytelnika");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkTylkoAktywne_CheckedChanged(object sender, EventArgs e)
        {
            Wczytaj_Rezerwacje();
        }

        private void btnZarezerwuj_Click(object sender, EventArgs e)
        {
            Czytelnik czytelnik = cmbCzytelnik.SelectedItem as Czytelnik;
            Pozycja pozycja = cmbPozycja.SelectedItem as Pozycja;

            if (czytelnik == null || pozycja == null)
            {
                MessageBox.Show("Wybierz czytelnika i pozycję.");
                return;
            }

            try
            {
                _serwis.Zarezerwuj(czytelnik.Id, pozycja.Id);
                MessageBox.Show("Dodano rezerwację.", "Rezerwacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Wczytaj_Rezerwacje();
            }
            catch (Blad_Biblioteki ex)
            {
                MessageBox.Show(ex.Message, "Nie można zarezerwować", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnulujRezerwacje_Click(object sender, EventArgs e)
        {
            Rezerwacja rezerwacja = Tabela_Pomocnik.Zaznaczony<Rezerwacja>(dgvRezerwacje);
            if (rezerwacja == null)
            {
                MessageBox.Show("Zaznacz rezerwację na liście.");
                return;
            }

            try
            {
                _serwis.Anuluj_Rezerwacje(rezerwacja);
                Wczytaj_Rezerwacje();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Uwaga", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnZamknij_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
