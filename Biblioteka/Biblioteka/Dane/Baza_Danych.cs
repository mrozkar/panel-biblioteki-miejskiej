using Microsoft.Data.Sqlite;

namespace Biblioteka.Dane
{
    static class Baza_Danych
    {
        private static string _sciezka_bazy = Path.Combine(AppContext.BaseDirectory, "biblioteka.db");

        public static SqliteConnection Polacz()
        {
            SqliteConnection polaczenie = new SqliteConnection("Data Source=" + _sciezka_bazy + ";Foreign Keys=True");
            polaczenie.Open();
            return polaczenie;
        }

        // Funkcja do tworzenia bazy przy pierwszym uruchomieniu
        public static void Utworz_Baze_Jesli_Brak()
        {
            if (File.Exists(_sciezka_bazy))
            {
                return;
            }

            string schemat = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Baza", "schemat.sql"));
            string dane = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Baza", "dane.sql"));

            try
            {
                using (SqliteConnection polaczenie = Polacz())
                using (SqliteTransaction transakcja = polaczenie.BeginTransaction())
                {
                    SqliteCommand komenda = polaczenie.CreateCommand();
                    komenda.Transaction = transakcja;

                    komenda.CommandText = schemat;
                    komenda.ExecuteNonQuery();

                    komenda.CommandText = dane;
                    komenda.ExecuteNonQuery();

                    transakcja.Commit();
                }
            }
            catch
            {
                // jak sie nie uda to usuwamy niepelny plik bazy
                SqliteConnection.ClearAllPools();
                File.Delete(_sciezka_bazy);
                throw;
            }
        }
    }
}
