using Biblioteka.Model;
using Microsoft.Data.Sqlite;

namespace Biblioteka.Dane
{
    class Egzemplarze_Repozytorium : Repozytorium
    {
        protected override string Nazwa_Tabeli { get { return "Egzemplarze"; } }
        protected override string Nazwa_Klucza { get { return "Id_Egzemplarza"; } }

        public List<Egzemplarz> Pobierz_Dla_Pozycji(int id_pozycji)
        {
            return Pobierz_Liste("WHERE e.Id_Pozycji = @id", id_pozycji);
        }

        public List<Egzemplarz> Pobierz_Dostepne()
        {
            return Pobierz_Liste("WHERE e.Status = 'Dostepny'", 0);
        }

        public Egzemplarz Pobierz(int id)
        {
            List<Egzemplarz> lista = Pobierz_Liste("WHERE e.Id_Egzemplarza = @id", id);
            if (lista.Count == 0)
            {
                return null;
            }
            return lista[0];
        }

        private List<Egzemplarz> Pobierz_Liste(string warunek, int id)
        {
            List<Egzemplarz> lista = new List<Egzemplarz>();

            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText =
                    "SELECT e.Id_Egzemplarza, e.Id_Pozycji, e.Sygnatura, e.Status, p.Tytul " +
                    "FROM Egzemplarze e JOIN Pozycje p ON p.Id_Pozycji = e.Id_Pozycji " +
                    warunek + " ORDER BY e.Sygnatura";
                komenda.Parameters.AddWithValue("@id", id);

                using (SqliteDataReader czytnik = komenda.ExecuteReader())
                {
                    while (czytnik.Read())
                    {
                        Egzemplarz egzemplarz = new Egzemplarz(
                            Convert.ToInt32(czytnik["Id_Egzemplarza"]),
                            Convert.ToInt32(czytnik["Id_Pozycji"]),
                            czytnik["Sygnatura"].ToString(),
                            czytnik["Status"].ToString());
                        egzemplarz.Tytul = czytnik["Tytul"].ToString();
                        lista.Add(egzemplarz);
                    }
                }
            }
            return lista;
        }

        public int Ile_Dostepnych(int id_pozycji)
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = "SELECT COUNT(*) FROM Egzemplarze WHERE Id_Pozycji = @id AND Status = 'Dostepny'";
                komenda.Parameters.AddWithValue("@id", id_pozycji);
                return Convert.ToInt32(komenda.ExecuteScalar());
            }
        }

        public void Dodaj(Egzemplarz egzemplarz)
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = "INSERT INTO Egzemplarze (Id_Pozycji, Sygnatura, Status) VALUES (@pozycja, @sygnatura, @status)";
                komenda.Parameters.AddWithValue("@pozycja", egzemplarz.Id_Pozycji);
                komenda.Parameters.AddWithValue("@sygnatura", egzemplarz.Sygnatura);
                komenda.Parameters.AddWithValue("@status", egzemplarz.Status);
                komenda.ExecuteNonQuery();
                egzemplarz.Id = Pobierz_Ostatnie_Id(polaczenie);
            }
        }

        public void Zmien_Status(int id_egzemplarza, string status)
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = "UPDATE Egzemplarze SET Status = @status WHERE Id_Egzemplarza = @id";
                komenda.Parameters.AddWithValue("@status", status);
                komenda.Parameters.AddWithValue("@id", id_egzemplarza);
                komenda.ExecuteNonQuery();
            }
        }
    }
}
