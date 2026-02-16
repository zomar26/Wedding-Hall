using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Event_2
{
    public partial class Form9 : Form
    {
        private Form8 from8;

        public Form9()
        {
            InitializeComponent();
            textBox1.Text = Convert.ToString(Form3.price);
            textBox3.Text = Convert.ToString(Form8.s);
            from8 = new Form8();
        }

        private void done_Button_Click(object sender, EventArgs e)
        {
            int total;
            total = Convert.ToInt32(textBox1.Text) + Convert.ToInt32(textBox3.Text);
            textBox4.Text = total.ToString();
        }


        private void cancel_Button_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
