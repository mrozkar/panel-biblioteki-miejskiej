using Biblioteka.Model;
using Microsoft.Data.Sqlite;

namespace Biblioteka.Dane
{
    class Czytelnicy_Repozytorium : Repozytorium
    {
        protected override string Nazwa_Tabeli { get { return "Czytelnicy"; } }
        protected override string Nazwa_Klucza { get { return "Id_Czytelnika"; } }

        public List<Czytelnik> Pobierz_Wszystkich()
        {
            List<Czytelnik> lista = new List<Czytelnik>();

            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = "SELECT * FROM Czytelnicy ORDER BY Nazwisko, Imie";

                using (SqliteDataReader czytnik = komenda.ExecuteReader())
                {
                    while (czytnik.Read())
                    {
                        lista.Add(Wczytaj_Czytelnika(czytnik));
                    }
                }
            }
            return lista;
        }

        public Czytelnik Pobierz(int id)
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = "SELECT * FROM Czytelnicy WHERE Id_Czytelnika = @id";
                komenda.Parameters.AddWithValue("@id", id);

                using (SqliteDataReader czytnik = komenda.ExecuteReader())
                {
                    if (czytnik.Read())
                    {
                        return Wczytaj_Czytelnika(czytnik);
                    }
                }
            }
            return null;
        }

        private Czytelnik Wczytaj_Czytelnika(SqliteDataReader czytnik)
        {
            return new Czytelnik(
                Convert.ToInt32(czytnik["Id_Czytelnika"]),
                czytnik["Imie"].ToString(),
                czytnik["Nazwisko"].ToString(),
                czytnik["Numer_Karty"].ToString(),
                Tekst_Lub_Null(czytnik["Email"]),
                Tekst_Lub_Null(czytnik["Telefon"]),
                Tekst_Na_Date(czytnik["Data_Waznosci_Karty"]));
        }

        public void Dodaj(Czytelnik czytelnik)
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText =
                    "INSERT INTO Czytelnicy (Imie, Nazwisko, Numer_Karty, Email, Telefon, Data_Waznosci_Karty) " +
                    "VALUES (@imie, @nazwisko, @karta, @email, @telefon, @waznosc)";
                Ustaw_Parametry(komenda, czytelnik);
                komenda.ExecuteNonQuery();
                czytelnik.Id = Pobierz_Ostatnie_Id(polaczenie);
            }
        }

        public void Edytuj(Czytelnik czytelnik)
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText =
                    "UPDATE Czytelnicy SET Imie = @imie, Nazwisko = @nazwisko, Numer_Karty = @karta, " +
                    "Email = @email, Telefon = @telefon, Data_Waznosci_Karty = @waznosc WHERE Id_Czytelnika = @id";
                Ustaw_Parametry(komenda, czytelnik);
                komenda.Parameters.AddWithValue("@id", czytelnik.Id);
                komenda.ExecuteNonQuery();
            }
        }

        // Funkcja do generowania kolejnego numeru karty
        public string Nastepny_Numer_Karty()
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = "SELECT IFNULL(MAX(Id_Czytelnika), 0) + 1 FROM Czytelnicy";
                int numer = Convert.ToInt32(komenda.ExecuteScalar());
                return "KC-" + numer.ToString("0000");
            }
        }

        private void Ustaw_Parametry(SqliteCommand komenda, Czytelnik czytelnik)
        {
            komenda.Parameters.AddWithValue("@imie", czytelnik.Imie);
            komenda.Parameters.AddWithValue("@nazwisko", czytelnik.Nazwisko);
            komenda.Parameters.AddWithValue("@karta", czytelnik.Numer_Karty);
            komenda.Parameters.AddWithValue("@email", Wartosc_Do_Bazy(czytelnik.Email));
            komenda.Parameters.AddWithValue("@telefon", Wartosc_Do_Bazy(czytelnik.Telefon));
            komenda.Parameters.AddWithValue("@waznosc", Data_Na_Tekst(czytelnik.Data_Waznosci_Karty));
        }
    }
}
