using System.Data;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;

namespace p_wizualne_lab3_gridview
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Inicjalizacja DataGridView
            //dataGridView1 = new DataGridView();
            dataGridView1.Columns.Clear();
            // Utworzenie kolumn
            dataGridView1.Columns.Add("ID", "ID");
            dataGridView1.Columns.Add("Imie", "Imię");
            dataGridView1.Columns.Add("Nazwisko", "Nazwisko");
            dataGridView1.Columns.Add("Wiek", "Wiek");
            dataGridView1.Columns.Add("Stanowisko", "Stanowisko");
            dataGridView1.Update();

            // Dodanie DataGridView do formularza
            //Controls.Add(dataGridView1);
        }

        public void DodajPracownikaDoTabeli(string imie, string nazwisko, string wiek, string stanowisko)
        {
            int najwyzszeID = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow && row.Cells[0].Value != null)
                {
                    if (int.TryParse(row.Cells[0].Value.ToString(), out int pobraneID))
                    {
                        if (pobraneID > najwyzszeID)
                        {
                            najwyzszeID = pobraneID;
                        }
                    }
                }
            }
            string noweID = (najwyzszeID + 1).ToString();

            dataGridView1.Rows.Add(noweID, imie, nazwisko, wiek, stanowisko);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            danePracownika dodajPracownika = new danePracownika(this);
            dodajPracownika.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                if (!dataGridView1.CurrentRow.IsNewRow)
                {
                    dataGridView1.Rows.RemoveAt(dataGridView1.CurrentRow.Index);
                }

            }
        }
        private void ExportToCSV(DataGridView dataGridView, string filePath)
        {
            // Tworzenie nagłówka pliku CSV
            string csvContent = "ID,Imię,Nazwisko,Wiek,Stanowisko" + Environment.NewLine;
            // Dodawanie danych z DataGridView
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                // Pomijaj wiersze niemieszczące się w DataGridView (np. wiersz zaznaczania)
                if (!row.IsNewRow)
                {
                    // Dodaj kolejne wartości w wierszu, oddzielone przecinkami
                    csvContent += string.Join(",", Array.ConvertAll(row.Cells.Cast<DataGridViewCell>()
                    .ToArray(), c => c.Value)) + Environment.NewLine;
                }
            }
            // Zapisanie zawartości do pliku CSV
            File.WriteAllText(filePath, csvContent);
        }

        private void button3_Click(object sender, EventArgs e)
        {

            // Wyświetlanie okna dialogowego wyboru lokalizacji zapisu
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "Pliki CSV (*.csv)|*.csv|Wszystkie pliki (*.*)|*.*";
            saveFileDialog1.Title = "Wybierz lokalizację zapisu pliku CSV";
            saveFileDialog1.ShowDialog();
            // Jeśli użytkownik wybierze lokalizację i zatwierdzi, zapisz plik CSV
            if (saveFileDialog1.FileName != "")
            {
                // Użyj metody ExportToCSV i podaj obiekt DataGridView oraz ścieżkę do pliku CSV
                ExportToCSV(dataGridView1, saveFileDialog1.FileName);
            }
        }
        private void LoadCSVToDataGridView(string filePath)
        {
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = null;
            // Sprawdź, czy plik istnieje
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Plik CSV nie istnieje.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }
            // Odczytaj zawartość pliku CSV
            string[] lines = File.ReadAllLines(filePath);
            // Tworzenie tabeli danych
            DataTable dataTable = new DataTable();
            // Dodanie kolumn na podstawie nagłówka
            string[] headers = lines[0].Split(',');
            foreach (string header in headers)
            {
                dataTable.Columns.Add(header);
            }
            // Dodawanie wierszy do tabeli danych
            for (int i = 1; i < lines.Length; i++)
            {
                string[] values = lines[i].Split(',');
                dataTable.Rows.Add(values);
            }
            // Przypisanie tabeli danych do DataGridView
            dataGridView1.DataSource = dataTable;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Wyświetlenie okna dialogowego wyboru pliku CSV
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "Pliki CSV (*.csv)|*.csv|Wszystkie pliki (*.*)|*.*";
            openFileDialog1.Title = "Wybierz plik CSV do wczytania";
            openFileDialog1.ShowDialog();
            // Jeśli użytkownik wybierze plik i zatwierdzi, wczytaj dane z pliku CSV
            if (openFileDialog1.FileName != "")
            {
                // Wywołanie funkcji wczytującej dane z pliku CSV
                LoadCSVToDataGridView(openFileDialog1.FileName);
            }

        }

        private void button5_Click(object sender, EventArgs e)
        {
            List<Osoba> listaOsob = new List<Osoba>();

            // Pobieranie danych z DataGridView
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow && row.Cells[1].Value != null)
                {
                    listaOsob.Add(new Osoba
                    {
                        Imie = row.Cells[1].Value?.ToString() ?? "",
                        Nazwisko = row.Cells[2].Value?.ToString() ?? "",
                        Wiek = row.Cells[3].Value?.ToString() ?? "",
                        Stanowisko = row.Cells[4].Value?.ToString() ?? ""
                    });
                }
            }

            // Otwieranie okienka do wyboru miejsca zapisu pliku
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Pliki JSON (*.json)|*.json|Wszystkie pliki (*.*)|*.*";
            saveFileDialog.Title = "Wybierz lokalizację zapisu pliku JSON";

            if (saveFileDialog.ShowDialog() == DialogResult.OK && saveFileDialog.FileName != "")
            {
                // Serializacja do JSON z opcją formatowania (ładne wcięcia)
                var opcje = new JsonSerializerOptions { WriteIndented = true };
                string jsonString = JsonSerializer.Serialize(listaOsob, opcje);

                File.WriteAllText(saveFileDialog.FileName, jsonString);

                MessageBox.Show("Dane zostały zserializowane do pliku JSON.", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
