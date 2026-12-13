using Biblioteka.Model;
using Microsoft.Data.Sqlite;

namespace Biblioteka.Dane
{
    class Kategorie_Repozytorium : Repozytorium
    {
        protected override string Nazwa_Tabeli { get { return "Kategorie"; } }
        protected override string Nazwa_Klucza { get { return "Id_Kategorii"; } }

        public List<Kategoria> Pobierz_Wszystkie()
        {
            List<Kategoria> lista = new List<Kategoria>();

            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = "SELECT Id_Kategorii, Nazwa FROM Kategorie ORDER BY Nazwa";

                using (SqliteDataReader czytnik = komenda.ExecuteReader())
                {
                    while (czytnik.Read())
                    {
                        lista.Add(new Kategoria(Convert.ToInt32(czytnik["Id_Kategorii"]), czytnik["Nazwa"].ToString()));
                    }
                }
            }
            return lista;
        }

        public void Dodaj(Kategoria kategoria)
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = "INSERT INTO Kategorie (Nazwa) VALUES (@nazwa)";
                komenda.Parameters.AddWithValue("@nazwa", kategoria.Nazwa);
                komenda.ExecuteNonQuery();
                kategoria.Id = Pobierz_Ostatnie_Id(polaczenie);
            }
        }

        public void Edytuj(Kategoria kategoria)
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = "UPDATE Kategorie SET Nazwa = @nazwa WHERE Id_Kategorii = @id";
                komenda.Parameters.AddWithValue("@nazwa", kategoria.Nazwa);
                komenda.Parameters.AddWithValue("@id", kategoria.Id);
                komenda.ExecuteNonQuery();
            }
        }
    }
}
