using Biblioteka.Dane;
using Biblioteka.Logika;
using Biblioteka.Model;

namespace Biblioteka.Formularze
{
    partial class Form_Kary : Form
    {
        private Biblioteka_Serwis _serwis = new Biblioteka_Serwis();
        private Kary_Repozytorium _repozytorium = new Kary_Repozytorium();

        public Form_Kary()
        {
            InitializeComponent();
        }

        private void Form_Kary_Load(object sender, EventArgs e)
        {
            Wczytaj_Kary();
        }

        private void Wczytaj_Kary()
        {
            try
            {
                List<Kara> kary = _repozytorium.Pobierz_Wszystkie(chkTylkoNiezaplacone.Checked);
                dgvKary.DataSource = null;
                dgvKary.DataSource = kary;
                Tabela_Pomocnik.Ustaw_Kolumny(dgvKary, "Id", "Id_Wypozyczenia");

                decimal suma = 0;
                foreach (Kara kara in kary)
                {
                    if (!kara.Czy_Zaplacona)
                    {
                        suma += kara.Kwota;
                    }
                }
                lblSuma.Text = "Suma niezapłaconych: " + suma.ToString("0.00") + " zł";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkTylkoNiezaplacone_CheckedChanged(object sender, EventArgs e)
        {
            Wczytaj_Kary();
        }

        private void btnZaplac_Click(object sender, EventArgs e)
        {
            Kara kara = Tabela_Pomocnik.Zaznaczony<Kara>(dgvKary);
            if (kara == null)
            {
                MessageBox.Show("Zaznacz karę na liście.");
                return;
            }

            string pytanie = "Czy " + kara.Czytelnik + " zapłacił(a) " + kara.Kwota.ToString("0.00") + " zł?";
            if (MessageBox.Show(pytanie, "Zapłata", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _serwis.Zaplac_Kare(kara);
                Wczytaj_Kary();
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
