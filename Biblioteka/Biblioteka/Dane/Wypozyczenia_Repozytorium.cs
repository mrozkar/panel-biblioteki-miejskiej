using Biblioteka.Model;
using Microsoft.Data.Sqlite;

namespace Biblioteka.Dane
{
    class Wypozyczenia_Repozytorium : Repozytorium
    {
        protected override string Nazwa_Tabeli { get { return "Wypozyczenia"; } }
        protected override string Nazwa_Klucza { get { return "Id_Wypozyczenia"; } }

        private const string Zapytanie_Wypozyczen =
            "SELECT w.*, e.Sygnatura, p.Tytul, c.Imie || ' ' || c.Nazwisko AS Czytelnik " +
            "FROM Wypozyczenia w " +
            "JOIN Egzemplarze e ON e.Id_Egzemplarza = w.Id_Egzemplarza " +
            "JOIN Pozycje p ON p.Id_Pozycji = e.Id_Pozycji " +
            "JOIN Czytelnicy c ON c.Id_Czytelnika = w.Id_Czytelnika ";

        public List<Wypozyczenie> Pobierz_Wszystkie(bool tylko_aktywne)
        {
            string warunek = "";
            if (tylko_aktywne)
            {
                warunek = "WHERE w.Data_Zwrotu IS NULL ";
            }
            return Pobierz_Liste(warunek + "ORDER BY w.Data_Wypozyczenia DESC", 0);
        }

        public List<Wypozyczenie> Pobierz_Dla_Czytelnika(int id_czytelnika)
        {
            return Pobierz_Liste("WHERE w.Id_Czytelnika = @id ORDER BY w.Data_Wypozyczenia DESC", id_czytelnika);
        }

        public Wypozyczenie Pobierz(int id)
        {
            List<Wypozyczenie> lista = Pobierz_Liste("WHERE w.Id_Wypozyczenia = @id", id);
            if (lista.Count == 0)
            {
                return null;
            }
            return lista[0];
        }

        private List<Wypozyczenie> Pobierz_Liste(string reszta_zapytania, int id)
        {
            List<Wypozyczenie> lista = new List<Wypozyczenie>();

            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = Zapytanie_Wypozyczen + reszta_zapytania;
                komenda.Parameters.AddWithValue("@id", id);

                using (SqliteDataReader czytnik = komenda.ExecuteReader())
                {
                    while (czytnik.Read())
                    {
                        Wypozyczenie wypozyczenie = new Wypozyczenie(
                            Convert.ToInt32(czytnik["Id_Wypozyczenia"]),
                            Convert.ToInt32(czytnik["Id_Egzemplarza"]),
                            Convert.ToInt32(czytnik["Id_Czytelnika"]),
                            Tekst_Na_Date(czytnik["Data_Wypozyczenia"]),
                            Tekst_Na_Date(czytnik["Termin_Zwrotu"]),
                            Tekst_Na_Date_Lub_Null(czytnik["Data_Zwrotu"]));
                        wypozyczenie.Sygnatura = czytnik["Sygnatura"].ToString();
                        wypozyczenie.Tytul = czytnik["Tytul"].ToString();
                        wypozyczenie.Czytelnik = czytnik["Czytelnik"].ToString();
                        lista.Add(wypozyczenie);
                    }
                }
            }
            return lista;
        }

        public int Ile_Aktywnych(int id_czytelnika)
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = "SELECT COUNT(*) FROM Wypozyczenia WHERE Id_Czytelnika = @id AND Data_Zwrotu IS NULL";
                komenda.Parameters.AddWithValue("@id", id_czytelnika);
                return Convert.ToInt32(komenda.ExecuteScalar());
            }
        }

        public void Dodaj(Wypozyczenie wypozyczenie)
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText =
                    "INSERT INTO Wypozyczenia (Id_Egzemplarza, Id_Czytelnika, Data_Wypozyczenia, Termin_Zwrotu) " +
                    "VALUES (@egzemplarz, @czytelnik, @data, @termin)";
                komenda.Parameters.AddWithValue("@egzemplarz", wypozyczenie.Id_Egzemplarza);
                komenda.Parameters.AddWithValue("@czytelnik", wypozyczenie.Id_Czytelnika);
                komenda.Parameters.AddWithValue("@data", Data_Na_Tekst(wypozyczenie.Data_Wypozyczenia));
                komenda.Parameters.AddWithValue("@termin", Data_Na_Tekst(wypozyczenie.Termin_Zwrotu));
                komenda.ExecuteNonQuery();
                wypozyczenie.Id = Pobierz_Ostatnie_Id(polaczenie);
            }
        }

        public void Zapisz_Zwrot(Wypozyczenie wypozyczenie)
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = "UPDATE Wypozyczenia SET Data_Zwrotu = @data WHERE Id_Wypozyczenia = @id";
                komenda.Parameters.AddWithValue("@data", Data_Na_Tekst(wypozyczenie.Data_Zwrotu.Value));
                komenda.Parameters.AddWithValue("@id", wypozyczenie.Id);
                komenda.ExecuteNonQuery();
            }
        }

        public void Przedluz(Wypozyczenie wypozyczenie)
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = "UPDATE Wypozyczenia SET Termin_Zwrotu = @termin WHERE Id_Wypozyczenia = @id";
                komenda.Parameters.AddWithValue("@termin", Data_Na_Tekst(wypozyczenie.Termin_Zwrotu));
                komenda.Parameters.AddWithValue("@id", wypozyczenie.Id);
                komenda.ExecuteNonQuery();
            }
        }
    }
}
