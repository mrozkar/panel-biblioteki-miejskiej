using Biblioteka.Model;
using Microsoft.Data.Sqlite;

namespace Biblioteka.Dane
{
    class Kary_Repozytorium : Repozytorium
    {
        protected override string Nazwa_Tabeli { get { return "Kary"; } }
        protected override string Nazwa_Klucza { get { return "Id_Kary"; } }

        public List<Kara> Pobierz_Wszystkie(bool tylko_niezaplacone)
        {
            List<Kara> lista = new List<Kara>();

            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText =
                    "SELECT k.*, p.Tytul, c.Imie || ' ' || c.Nazwisko AS Czytelnik " +
                    "FROM Kary k " +
                    "JOIN Wypozyczenia w ON w.Id_Wypozyczenia = k.Id_Wypozyczenia " +
                    "JOIN Egzemplarze e ON e.Id_Egzemplarza = w.Id_Egzemplarza " +
                    "JOIN Pozycje p ON p.Id_Pozycji = e.Id_Pozycji " +
                    "JOIN Czytelnicy c ON c.Id_Czytelnika = w.Id_Czytelnika ";
                if (tylko_niezaplacone)
                {
                    komenda.CommandText += "WHERE k.Czy_Zaplacona = 0 ";
                }
                komenda.CommandText += "ORDER BY k.Data_Naliczenia DESC";

                using (SqliteDataReader czytnik = komenda.ExecuteReader())
                {
                    while (czytnik.Read())
                    {
                        Kara kara = new Kara(
                            Convert.ToInt32(czytnik["Id_Kary"]),
                            Convert.ToInt32(czytnik["Id_Wypozyczenia"]),
                            Convert.ToDecimal(czytnik["Kwota"]),
                            Tekst_Na_Date(czytnik["Data_Naliczenia"]),
                            Convert.ToInt32(czytnik["Czy_Zaplacona"]) == 1,
                            Tekst_Na_Date_Lub_Null(czytnik["Data_Zaplaty"]));
                        kara.Tytul = czytnik["Tytul"].ToString();
                        kara.Czytelnik = czytnik["Czytelnik"].ToString();
                        lista.Add(kara);
                    }
                }
            }
            return lista;
        }

        public decimal Suma_Niezaplaconych(int id_czytelnika)
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText =
                    "SELECT IFNULL(SUM(k.Kwota), 0) FROM Kary k " +
                    "JOIN Wypozyczenia w ON w.Id_Wypozyczenia = k.Id_Wypozyczenia " +
                    "WHERE w.Id_Czytelnika = @id AND k.Czy_Zaplacona = 0";
                komenda.Parameters.AddWithValue("@id", id_czytelnika);
                return Convert.ToDecimal(komenda.ExecuteScalar());
            }
        }

        public void Dodaj(Kara kara)
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText =
                    "INSERT INTO Kary (Id_Wypozyczenia, Kwota, Data_Naliczenia, Czy_Zaplacona) " +
                    "VALUES (@wypozyczenie, @kwota, @data, 0)";
                komenda.Parameters.AddWithValue("@wypozyczenie", kara.Id_Wypozyczenia);
                komenda.Parameters.AddWithValue("@kwota", (double)kara.Kwota);
                komenda.Parameters.AddWithValue("@data", Data_Na_Tekst(kara.Data_Naliczenia));
                komenda.ExecuteNonQuery();
            }
        }

        public void Zapisz_Zaplate(Kara kara)
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = "UPDATE Kary SET Czy_Zaplacona = 1, Data_Zaplaty = @data WHERE Id_Kary = @id";
                komenda.Parameters.AddWithValue("@data", Data_Na_Tekst(kara.Data_Zaplaty.Value));
                komenda.Parameters.AddWithValue("@id", kara.Id);
                komenda.ExecuteNonQuery();
            }
        }
    }
}
