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
    public partial class Form3 : Form
    {
        public static int price = 0;
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'database1DataSet.ee' table. You can move, or remove it, as needed.
            this.eeTableAdapter.Fill(this.database1DataSet.ee);

        }

        private void exit_button_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void reserve_button_Click(object sender, EventArgs e)
        {
            string k;
            k = textBox1.Text;
            this.eeTableAdapter.SEARCH(this.database1DataSet.ee,k);
        }

        private void eeBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.eeBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.database1DataSet);

        }

        private void eeDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void hallinfo_Button_Click(object sender, EventArgs e)
        {
            try
            {
                double p = (double)this.eeTableAdapter.MAXQuery();
                MessageBox.Show(p.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show("error");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double p = (double)this.eeTableAdapter. MIXQuery();
                MessageBox.Show(p.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show("error");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (diamon1_radioButton.Checked)
            {
                price = 10000;
            }
            else if (diamond2_radiobutton.Checked)
            {
                price = 11000;
            }
            else if (gold1_radioButton.Checked) 
            {
                price = 9000;
            }
            else if(gold2_radiobuuton.Checked)
            {
                price = 10000;
            }
            else if(silver1_radioButton.Checked)
            {
                price = 12000;
            }
            else if(silver2_radioButton.Checked)
            {
                price = 15000;
            }
            new Form10().ShowDialog();
        }
    }
}
