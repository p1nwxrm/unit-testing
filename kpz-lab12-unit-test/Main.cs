using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kpz_lab12_unit_test
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void btnCountInteger_Click(object sender, EventArgs e)
        {
            tbIntegerCount.Text = Counter.CountInt(tbString.Text).ToString();
        }
    }
}
