namespace p_wizualne_lab3_gridview
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Inicjalizacja DataGridView
            //dataGridView1 = new DataGridView();
            dataGridView1.Dock = DockStyle.Fill;
            // Utworzenie kolumn
            dataGridView1.Columns.Add("Column1", "Column 1");
            dataGridView1.Columns.Add("Column2", "Column 2");
            // Dodanie danych do siatki
            dataGridView1.Rows.Add(new object[] { "Data 1", "Value 1" });
            dataGridView1.Rows.Add(new object[] { "Data 2", "Value 2" });
            dataGridView1.Update();

            // Dodanie DataGridView do formularza
            //Controls.Add(dataGridView1);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            danePracownika dodajPracownika = new danePracownika(this);
            dodajPracownika.Show();
        }

    }
}
