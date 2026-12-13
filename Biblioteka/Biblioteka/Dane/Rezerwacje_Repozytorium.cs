using Biblioteka.Model;
using Microsoft.Data.Sqlite;

namespace Biblioteka.Dane
{
    class Rezerwacje_Repozytorium : Repozytorium
    {
        protected override string Nazwa_Tabeli { get { return "Rezerwacje"; } }
        protected override string Nazwa_Klucza { get { return "Id_Rezerwacji"; } }

        public List<Rezerwacja> Pobierz_Wszystkie(bool tylko_aktywne)
        {
            List<Rezerwacja> lista = new List<Rezerwacja>();

            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText =
                    "SELECT r.*, p.Tytul, c.Imie || ' ' || c.Nazwisko AS Czytelnik " +
                    "FROM Rezerwacje r " +
                    "JOIN Pozycje p ON p.Id_Pozycji = r.Id_Pozycji " +
                    "JOIN Czytelnicy c ON c.Id_Czytelnika = r.Id_Czytelnika ";
                if (tylko_aktywne)
                {
                    komenda.CommandText += "WHERE r.Status = 'Aktywna' ";
                }
                komenda.CommandText += "ORDER BY r.Data_Rezerwacji";

                using (SqliteDataReader czytnik = komenda.ExecuteReader())
                {
                    while (czytnik.Read())
                    {
                        Rezerwacja rezerwacja = new Rezerwacja(
                            Convert.ToInt32(czytnik["Id_Rezerwacji"]),
                            Convert.ToInt32(czytnik["Id_Pozycji"]),
                            Convert.ToInt32(czytnik["Id_Czytelnika"]),
                            Tekst_Na_Date(czytnik["Data_Rezerwacji"]),
                            czytnik["Status"].ToString());
                        rezerwacja.Tytul = czytnik["Tytul"].ToString();
                        rezerwacja.Czytelnik = czytnik["Czytelnik"].ToString();
                        lista.Add(rezerwacja);
                    }
                }
            }
            return lista;
        }

        // Funkcja zwraca aktywne rezerwacje danej pozycji (od najstarszej)
        public List<Rezerwacja> Pobierz_Aktywne_Dla_Pozycji(int id_pozycji)
        {
            List<Rezerwacja> wynik = new List<Rezerwacja>();
            foreach (Rezerwacja rezerwacja in Pobierz_Wszystkie(true))
            {
                if (rezerwacja.Id_Pozycji == id_pozycji)
                {
                    wynik.Add(rezerwacja);
                }
            }
            return wynik;
        }

        public void Dodaj(Rezerwacja rezerwacja)
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText =
                    "INSERT INTO Rezerwacje (Id_Pozycji, Id_Czytelnika, Data_Rezerwacji, Status) " +
                    "VALUES (@pozycja, @czytelnik, @data, @status)";
                komenda.Parameters.AddWithValue("@pozycja", rezerwacja.Id_Pozycji);
                komenda.Parameters.AddWithValue("@czytelnik", rezerwacja.Id_Czytelnika);
                komenda.Parameters.AddWithValue("@data", Data_Na_Tekst(rezerwacja.Data_Rezerwacji));
                komenda.Parameters.AddWithValue("@status", rezerwacja.Status);
                komenda.ExecuteNonQuery();
                rezerwacja.Id = Pobierz_Ostatnie_Id(polaczenie);
            }
        }

        public void Zapisz_Status(Rezerwacja rezerwacja)
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = "UPDATE Rezerwacje SET Status = @status WHERE Id_Rezerwacji = @id";
                komenda.Parameters.AddWithValue("@status", rezerwacja.Status);
                komenda.Parameters.AddWithValue("@id", rezerwacja.Id);
                komenda.ExecuteNonQuery();
            }
        }
    }
}
