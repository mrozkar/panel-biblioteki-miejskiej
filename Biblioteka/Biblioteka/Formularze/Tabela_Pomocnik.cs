namespace Biblioteka.Formularze
{
    static class Tabela_Pomocnik
    {
        private static Dictionary<string, string> _naglowki = new Dictionary<string, string>()
        {
            { "Tytul", "Tytuł" },
            { "Rok_Wydania", "Rok" },
            { "Szczegoly", "Szczegóły" },
            { "Dostepne", "Dostępne egz." },
            { "Imie", "Imię" },
            { "Numer_Karty", "Nr karty" },
            { "Email", "E-mail" },
            { "Data_Waznosci_Karty", "Karta ważna do" },
            { "Data_Wypozyczenia", "Wypożyczono" },
            { "Termin_Zwrotu", "Termin zwrotu" },
            { "Data_Zwrotu", "Zwrócono" },
            { "Opoznienie_Dni", "Opóźnienie (dni)" },
            { "Data_Rezerwacji", "Data rezerwacji" },
            { "Data_Naliczenia", "Naliczono" },
            { "Czy_Zaplacona", "Zapłacona" },
            { "Data_Zaplaty", "Data zapłaty" },
            { "Kwota", "Kwota (zł)" }
        };

        // Funkcja do ukrywania kolumn z id i ustawiania naglowkow
        public static void Ustaw_Kolumny(DataGridView tabela, params string[] ukryte)
        {
            foreach (DataGridViewColumn kolumna in tabela.Columns)
            {
                if (_naglowki.ContainsKey(kolumna.Name))
                {
                    kolumna.HeaderText = _naglowki[kolumna.Name];
                }
                else
                {
                    kolumna.HeaderText = kolumna.Name.Replace("_", " ");
                }

                if (kolumna.ValueType == typeof(DateTime) || kolumna.ValueType == typeof(DateTime?))
                {
                    kolumna.DefaultCellStyle.Format = "dd.MM.yyyy";
                }
                if (kolumna.ValueType == typeof(decimal))
                {
                    kolumna.DefaultCellStyle.Format = "0.00";
                }
            }

            foreach (string nazwa in ukryte)
            {
                if (tabela.Columns.Contains(nazwa))
                {
                    tabela.Columns[nazwa].Visible = false;
                }
            }
        }

        // Funkcja zwraca obiekt z zaznaczonego wiersza albo null
        public static T Zaznaczony<T>(DataGridView tabela) where T : class
        {
            if (tabela.CurrentRow == null)
            {
                return null;
            }
            return tabela.CurrentRow.DataBoundItem as T;
        }
    }
}
