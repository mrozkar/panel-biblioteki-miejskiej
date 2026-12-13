using Biblioteka.Dane;
using Biblioteka.Model;

namespace Biblioteka.Formularze
{
    partial class Form_Historia_Czytelnika : Form
    {
        private Czytelnik _czytelnik;

        public Form_Historia_Czytelnika(Czytelnik czytelnik)
        {
            InitializeComponent();
            _czytelnik = czytelnik;
        }

        private void Form_Historia_Czytelnika_Load(object sender, EventArgs e)
        {
            lblCzytelnik.Text = _czytelnik.Pobierz_Opis();

            try
            {
                dgvHistoria.DataSource = new Wypozyczenia_Repozytorium().Pobierz_Dla_Czytelnika(_czytelnik.Id);
                Tabela_Pomocnik.Ustaw_Kolumny(dgvHistoria, "Id", "Id_Egzemplarza", "Id_Czytelnika", "Czytelnik");

                decimal kary = new Kary_Repozytorium().Suma_Niezaplaconych(_czytelnik.Id);
                lblKary.Text = "Niezapłacone kary: " + kary.ToString("0.00") + " zł";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnZamknij_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
