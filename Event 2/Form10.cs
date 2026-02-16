using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Event_2
{
    public partial class Form10 : Form
    {
        public Form10()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new Form6().ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new Form7().ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            new Form8().ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            new Form9().ShowDialog();
        }
    }
}
