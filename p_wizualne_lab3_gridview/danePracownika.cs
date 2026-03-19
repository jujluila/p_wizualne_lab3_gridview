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
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

    }
}
