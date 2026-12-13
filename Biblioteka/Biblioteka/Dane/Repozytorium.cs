using System.Globalization;
using Microsoft.Data.Sqlite;

namespace Biblioteka.Dane
{
    abstract class Repozytorium
    {
        protected abstract string Nazwa_Tabeli { get; }
        protected abstract string Nazwa_Klucza { get; }

        protected SqliteConnection Polacz()
        {
            return Baza_Danych.Polacz();
        }

        // Funkcja do usuwania rekordu po id (wspolna dla wszystkich tabel)
        public virtual void Usun(int id)
        {
            using (SqliteConnection polaczenie = Polacz())
            {
                SqliteCommand komenda = polaczenie.CreateCommand();
                komenda.CommandText = "DELETE FROM " + Nazwa_Tabeli + " WHERE " + Nazwa_Klucza + " = @id";
                komenda.Parameters.AddWithValue("@id", id);
                komenda.ExecuteNonQuery();
            }
        }

        protected static string Data_Na_Tekst(DateTime data)
        {
            return data.ToString("yyyy-MM-dd");
        }

        protected static DateTime Tekst_Na_Date(object wartosc)
        {
            return DateTime.ParseExact(wartosc.ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        protected static DateTime? Tekst_Na_Date_Lub_Null(object wartosc)
        {
            if (wartosc == DBNull.Value)
            {
                return null;
            }
            return Tekst_Na_Date(wartosc);
        }

        protected static string Tekst_Lub_Null(object wartosc)
        {
            if (wartosc == DBNull.Value)
            {
                return null;
            }
            return wartosc.ToString();
        }

        protected static object Wartosc_Do_Bazy(string tekst)
        {
            if (string.IsNullOrWhiteSpace(tekst))
            {
                return DBNull.Value;
            }
            return tekst.Trim();
        }

        protected static int Pobierz_Ostatnie_Id(SqliteConnection polaczenie)
        {
            SqliteCommand komenda = polaczenie.CreateCommand();
            komenda.CommandText = "SELECT last_insert_rowid()";
            return Convert.ToInt32(komenda.ExecuteScalar());
        }
    }
}
