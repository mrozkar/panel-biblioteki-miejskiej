using Biblioteka.Dane;
using Biblioteka.Formularze;

namespace Biblioteka
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                Baza_Danych.Utworz_Baze_Jesli_Brak();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nie udało się utworzyć bazy danych:\n" + ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new Form_Glowny());
        }
    }
}
