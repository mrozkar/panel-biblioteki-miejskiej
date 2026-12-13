using Biblioteka.Model;
using Microsoft.Data.Sqlite;

namespace Biblioteka.Dane
{
    class Pozycje_Repozytorium : Repozytorium
    {
        protected override string Nazwa_Tabeli { get { return "Pozycje"; } }
        protected override string Nazwa_Klucza { get { return "Id_Pozycji"; } }

        private const string Zapytanie_Pozycji =
            "SELECT p.*, k.Nazwa AS Kategoria, w.Nazwa AS Wydawnictwo, " +
            "(SELECT GROUP_CONCAT(a.Imie || ' ' || a.Nazwisko, ', ') FROM Pozycje_Autorzy pa " +
            " JOIN Autorzy a ON a.Id_Autora = pa.Id_Autora WHERE pa.Id_Pozycji = p.Id_Pozycji) AS Autorzy, " +
            "(SELECT COUNT(*) FROM Egzemplarze e WHERE e.Id_Pozycji = p.Id_Pozycji AND e.Status = 'Dostepny') AS Dostepne " +
            "FROM Pozycje p " +
            "JOIN Kategorie k ON k.Id_Kategorii = p.Id_Kategorii " +
            "LEFT JOIN Wydawnictwa w ON w.Id_Wydawnictwa = p.Id_Wydawnictwa ";

        public List<Pozycja> Pobierz_Wszystkie()
        {
            List<Pozycja> lista = new List<Pozycja>();

            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = Zapytanie_Pozycji + "ORDER BY p.Tytul";

                using (SqliteDataReader czytnik = komenda.ExecuteReader())
                {
                    while (czytnik.Read())
                    {
                        lista.Add(Pozycja_Fabryka.Utworz(czytnik));
                    }
                }
            }
            return lista;
        }

        public Pozycja Pobierz(int id)
        {
            Pozycja pozycja = null;

            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = Zapytanie_Pozycji + "WHERE p.Id_Pozycji = @id";
                komenda.Parameters.AddWithValue("@id", id);

                using (SqliteDataReader czytnik = komenda.ExecuteReader())
                {
                    if (czytnik.Read())
                    {
                        pozycja = Pozycja_Fabryka.Utworz(czytnik);
                    }
                }

                if (pozycja != null)
                {
                    pozycja.Id_Autorow = Pobierz_Id_Autorow(polaczenie, id);
                }
            }
            return pozycja;
        }

        public Pozycja Pobierz_Po_Egzemplarzu(int id_egzemplarza)
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = "SELECT Id_Pozycji FROM Egzemplarze WHERE Id_Egzemplarza = @id";
                komenda.Parameters.AddWithValue("@id", id_egzemplarza);
                object wynik = komenda.ExecuteScalar();

                if (wynik == null)
                {
                    return null;
                }
                return Pobierz(Convert.ToInt32(wynik));
            }
        }

        public void Dodaj(Pozycja pozycja)
        {
            using (SqliteConnection polaczenie = Polacz())
            using (SqliteTransaction transakcja = polaczenie.BeginTransaction())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.Transaction = transakcja;
                komenda.CommandText =
                    "INSERT INTO Pozycje (Tytul, Typ, Rok_Wydania, Id_Kategorii, Id_Wydawnictwa, ISBN, Liczba_Stron, ISSN, Numer_Wydania, Czas_Trwania_Min, Lektor) " +
                    "VALUES (@tytul, @typ, @rok, @kategoria, @wydawnictwo, @isbn, @strony, @issn, @numer, @czas, @lektor)";
                Ustaw_Parametry(komenda, pozycja);
                komenda.ExecuteNonQuery();

                pozycja.Id = Pobierz_Ostatnie_Id(polaczenie);
                Zapisz_Autorow(polaczenie, transakcja, pozycja);

                transakcja.Commit();
            }
        }

        public void Edytuj(Pozycja pozycja)
        {
            using (SqliteConnection polaczenie = Polacz())
            using (SqliteTransaction transakcja = polaczenie.BeginTransaction())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.Transaction = transakcja;
                komenda.CommandText =
                    "UPDATE Pozycje SET Tytul = @tytul, Typ = @typ, Rok_Wydania = @rok, Id_Kategorii = @kategoria, " +
                    "Id_Wydawnictwa = @wydawnictwo, ISBN = @isbn, Liczba_Stron = @strony, ISSN = @issn, " +
                    "Numer_Wydania = @numer, Czas_Trwania_Min = @czas, Lektor = @lektor WHERE Id_Pozycji = @id";
                Ustaw_Parametry(komenda, pozycja);
                komenda.Parameters.AddWithValue("@id", pozycja.Id);
                komenda.ExecuteNonQuery();

                Zapisz_Autorow(polaczenie, transakcja, pozycja);

                transakcja.Commit();
            }
        }

        private void Ustaw_Parametry(SqliteCommand komenda, Pozycja pozycja)
        {
            komenda.Parameters.AddWithValue("@tytul", pozycja.Tytul);
            komenda.Parameters.AddWithValue("@typ", Pozycja_Fabryka.Typ_Do_Bazy(pozycja));
            komenda.Parameters.AddWithValue("@rok", pozycja.Rok_Wydania);
            komenda.Parameters.AddWithValue("@kategoria", pozycja.Id_Kategorii);

            if (pozycja.Id_Wydawnictwa > 0)
            {
                komenda.Parameters.AddWithValue("@wydawnictwo", pozycja.Id_Wydawnictwa);
            }
            else
            {
                komenda.Parameters.AddWithValue("@wydawnictwo", DBNull.Value);
            }

            // pola zalezne od typu, reszta zostaje pusta
            object isbn = DBNull.Value, strony = DBNull.Value, issn = DBNull.Value;
            object numer = DBNull.Value, czas = DBNull.Value, lektor = DBNull.Value;

            if (pozycja is Ksiazka ksiazka)
            {
                isbn = ksiazka.ISBN;
                strony = ksiazka.Liczba_Stron;
            }
            else if (pozycja is Czasopismo czasopismo)
            {
                issn = czasopismo.ISSN;
                numer = czasopismo.Numer_Wydania;
            }
            else if (pozycja is Audiobook audiobook)
            {
                czas = audiobook.Czas_Trwania_Min;
                lektor = Wartosc_Do_Bazy(audiobook.Lektor);
            }

            komenda.Parameters.AddWithValue("@isbn", isbn);
            komenda.Parameters.AddWithValue("@strony", strony);
            komenda.Parameters.AddWithValue("@issn", issn);
            komenda.Parameters.AddWithValue("@numer", numer);
            komenda.Parameters.AddWithValue("@czas", czas);
            komenda.Parameters.AddWithValue("@lektor", lektor);
        }

        private void Zapisz_Autorow(SqliteConnection polaczenie, SqliteTransaction transakcja, Pozycja pozycja)
        {
            SqliteCommand usun = polaczenie.CreateCommand();
            usun.Transaction = transakcja;
            usun.CommandText = "DELETE FROM Pozycje_Autorzy WHERE Id_Pozycji = @id";
            usun.Parameters.AddWithValue("@id", pozycja.Id);
            usun.ExecuteNonQuery();

            foreach (int id_autora in pozycja.Id_Autorow)
            {
                SqliteCommand dodaj = polaczenie.CreateCommand();
                dodaj.Transaction = transakcja;
                dodaj.CommandText = "INSERT INTO Pozycje_Autorzy (Id_Pozycji, Id_Autora) VALUES (@pozycja, @autor)";
                dodaj.Parameters.AddWithValue("@pozycja", pozycja.Id);
                dodaj.Parameters.AddWithValue("@autor", id_autora);
                dodaj.ExecuteNonQuery();
            }
        }

        private List<int> Pobierz_Id_Autorow(SqliteConnection polaczenie, int id_pozycji)
        {
            List<int> lista = new List<int>();
            SqliteCommand komenda = polaczenie.CreateCommand();
            komenda.CommandText = "SELECT Id_Autora FROM Pozycje_Autorzy WHERE Id_Pozycji = @id";
            komenda.Parameters.AddWithValue("@id", id_pozycji);

            using (SqliteDataReader czytnik = komenda.ExecuteReader())
            {
                while (czytnik.Read())
                {
                    lista.Add(Convert.ToInt32(czytnik["Id_Autora"]));
                }
            }
            return lista;
        }
    }
}
