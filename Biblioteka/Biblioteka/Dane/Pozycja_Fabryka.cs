using Biblioteka.Model;
using Microsoft.Data.Sqlite;

namespace Biblioteka.Dane
{
    static class Pozycja_Fabryka
    {
        // Funkcja do tworzenia obiektu odpowiedniej klasy na podstawie kolumny Typ
        public static Pozycja Utworz(SqliteDataReader czytnik)
        {
            int id = Convert.ToInt32(czytnik["Id_Pozycji"]);
            string tytul = czytnik["Tytul"].ToString();
            int rok = Convert.ToInt32(czytnik["Rok_Wydania"]);
            string typ = czytnik["Typ"].ToString();

            Pozycja pozycja;

            if (typ == "Ksiazka")
            {
                pozycja = new Ksiazka(id, tytul, rok, czytnik["ISBN"].ToString(), Na_Liczbe(czytnik["Liczba_Stron"]));
            }
            else if (typ == "Czasopismo")
            {
                pozycja = new Czasopismo(id, tytul, rok, czytnik["ISSN"].ToString(), Na_Liczbe(czytnik["Numer_Wydania"]));
            }
            else if (typ == "Audiobook")
            {
                string lektor = czytnik["Lektor"] == DBNull.Value ? null : czytnik["Lektor"].ToString();
                pozycja = new Audiobook(id, tytul, rok, Na_Liczbe(czytnik["Czas_Trwania_Min"]), lektor);
            }
            else
            {
                throw new Exception("Nieznany typ pozycji: " + typ);
            }

            pozycja.Id_Kategorii = Convert.ToInt32(czytnik["Id_Kategorii"]);
            pozycja.Id_Wydawnictwa = Na_Liczbe(czytnik["Id_Wydawnictwa"]);
            pozycja.Kategoria = czytnik["Kategoria"].ToString();
            pozycja.Wydawnictwo = czytnik["Wydawnictwo"] == DBNull.Value ? "" : czytnik["Wydawnictwo"].ToString();
            pozycja.Autorzy = czytnik["Autorzy"] == DBNull.Value ? "" : czytnik["Autorzy"].ToString();
            pozycja.Dostepne = Convert.ToInt32(czytnik["Dostepne"]);

            return pozycja;
        }

        // Funkcja do zamiany typu obiektu na tekst zapisywany w bazie
        public static string Typ_Do_Bazy(Pozycja pozycja)
        {
            if (pozycja is Ksiazka)
            {
                return "Ksiazka";
            }
            if (pozycja is Czasopismo)
            {
                return "Czasopismo";
            }
            return "Audiobook";
        }

        private static int Na_Liczbe(object wartosc)
        {
            if (wartosc == DBNull.Value)
            {
                return 0;
            }
            return Convert.ToInt32(wartosc);
        }
    }
}
