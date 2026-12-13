using Biblioteka.Model;
using Microsoft.Data.Sqlite;

namespace Biblioteka.Dane
{
    class Autorzy_Repozytorium : Repozytorium
    {
        protected override string Nazwa_Tabeli { get { return "Autorzy"; } }
        protected override string Nazwa_Klucza { get { return "Id_Autora"; } }

        public List<Autor> Pobierz_Wszystkich()
        {
            List<Autor> lista = new List<Autor>();

            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = "SELECT Id_Autora, Imie, Nazwisko FROM Autorzy ORDER BY Nazwisko, Imie";

                using (SqliteDataReader czytnik = komenda.ExecuteReader())
                {
                    while (czytnik.Read())
                    {
                        lista.Add(new Autor(
                            Convert.ToInt32(czytnik["Id_Autora"]),
                            czytnik["Imie"].ToString(),
                            czytnik["Nazwisko"].ToString()));
                    }
                }
            }
            return lista;
        }

        public void Dodaj(Autor autor)
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = "INSERT INTO Autorzy (Imie, Nazwisko) VALUES (@imie, @nazwisko)";
                komenda.Parameters.AddWithValue("@imie", autor.Imie);
                komenda.Parameters.AddWithValue("@nazwisko", autor.Nazwisko);
                komenda.ExecuteNonQuery();
                autor.Id = Pobierz_Ostatnie_Id(polaczenie);
            }
        }

        public void Edytuj(Autor autor)
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = "UPDATE Autorzy SET Imie = @imie, Nazwisko = @nazwisko WHERE Id_Autora = @id";
                komenda.Parameters.AddWithValue("@imie", autor.Imie);
                komenda.Parameters.AddWithValue("@nazwisko", autor.Nazwisko);
                komenda.Parameters.AddWithValue("@id", autor.Id);
                komenda.ExecuteNonQuery();
            }
        }
    }
}
