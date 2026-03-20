using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace p_wizualne_lab3_gridview
{
    public partial class danePracownika : Form
    {
        Form1? glowneOkno;
        public danePracownika()
        {
            InitializeComponent();
        }
        public danePracownika(Form1 glowneOkno)
        {
            InitializeComponent();
            this.glowneOkno = glowneOkno;

            comboBox1.Items.AddRange(new string[] { "Dyrektor", "Kierownik", "Księgowy" });
            if (comboBox1.Items.Count > 0) comboBox1.SelectedIndex = 0;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            if (glowneOkno != null)
            {
                string imie = textBox1.Text;
                string nazwisko = textBox2.Text;
                string wiek = textBox3.Text;
                string stanowisko = comboBox1.SelectedItem?.ToString() ?? "";

                glowneOkno.DodajPracownikaDoTabeli(imie, nazwisko, wiek, stanowisko);
            }
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
