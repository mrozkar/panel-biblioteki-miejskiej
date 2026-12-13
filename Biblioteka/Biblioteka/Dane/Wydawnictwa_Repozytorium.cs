using Biblioteka.Model;
using Microsoft.Data.Sqlite;

namespace Biblioteka.Dane
{
    class Wydawnictwa_Repozytorium : Repozytorium
    {
        protected override string Nazwa_Tabeli { get { return "Wydawnictwa"; } }
        protected override string Nazwa_Klucza { get { return "Id_Wydawnictwa"; } }

        public List<Wydawnictwo> Pobierz_Wszystkie()
        {
            List<Wydawnictwo> lista = new List<Wydawnictwo>();

            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = "SELECT Id_Wydawnictwa, Nazwa, Miasto FROM Wydawnictwa ORDER BY Nazwa";

                using (SqliteDataReader czytnik = komenda.ExecuteReader())
                {
                    while (czytnik.Read())
                    {
                        lista.Add(new Wydawnictwo(
                            Convert.ToInt32(czytnik["Id_Wydawnictwa"]),
                            czytnik["Nazwa"].ToString(),
                            Tekst_Lub_Null(czytnik["Miasto"])));
                    }
                }
            }
            return lista;
        }

        public void Dodaj(Wydawnictwo wydawnictwo)
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = "INSERT INTO Wydawnictwa (Nazwa, Miasto) VALUES (@nazwa, @miasto)";
                komenda.Parameters.AddWithValue("@nazwa", wydawnictwo.Nazwa);
                komenda.Parameters.AddWithValue("@miasto", Wartosc_Do_Bazy(wydawnictwo.Miasto));
                komenda.ExecuteNonQuery();
                wydawnictwo.Id = Pobierz_Ostatnie_Id(polaczenie);
            }
        }

        public void Edytuj(Wydawnictwo wydawnictwo)
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = "UPDATE Wydawnictwa SET Nazwa = @nazwa, Miasto = @miasto WHERE Id_Wydawnictwa = @id";
                komenda.Parameters.AddWithValue("@nazwa", wydawnictwo.Nazwa);
                komenda.Parameters.AddWithValue("@miasto", Wartosc_Do_Bazy(wydawnictwo.Miasto));
                komenda.Parameters.AddWithValue("@id", wydawnictwo.Id);
                komenda.ExecuteNonQuery();
            }
        }
    }
}
