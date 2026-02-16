using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace Event_2
{
    public partial class Form8 : Form
    {
        public static int s = 0;
        private  int calcfood = 0;
        private  int calcdes = 0;
        private  int calcd = 0;

        public int CalcFood => calcfood;
        public int CalcDes => calcdes;
        public int CalcD => calcd;
        public int CalcTotal => calcfood + calcdes + calcd;

        public Form8()
        {
            InitializeComponent();
            this.calcfood_Button.Click += new System.EventHandler(this.Calcfood_Button_Click);
            this.calcdes_button.Click += new System.EventHandler(this.calcdes_button_Click);
            this.calcd_button.Click += new System.EventHandler(this.calcd_button_Click);
            this.CalcAll.Click += new System.EventHandler(this.CalcAll_Click_1);
        }

        public void Calcfood_Button_Click(object sender, EventArgs e)
        {
            

            TextBox[] value1 = { textBox1, textBox3, textBox4, textBox5, textBox6, textBox7 };
            TextBox[] textboxes = value1;
            int[] multipliers = { 30, 40, 50, 60, 70, 80 };

            for (int i = 0; i < textboxes.Length; i++)
            {
                int value;
                if (int.TryParse(textboxes[i].Text, out value))
                {
                    calcfood += value * multipliers[i];
                }
                else
                {
                    MessageBox.Show($"Please enter a valid number for {textboxes[i].Name}", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            textBox8.Text = calcfood.ToString();
        }

        public void calcdes_button_Click(object sender, EventArgs e)
        {
            ;
            TextBox[] value1 = { textBox32, textBox30, textBox29, textBox28 };
            TextBox[] textboxes = value1;
            int[] multipliers = { 30, 40, 50, 60 };
            for (int i = 0; i < textboxes.Length; i++)
            {
                int value;
                if (int.TryParse(textboxes[i].Text, out value))
                    calcdes += value * multipliers[i];
                else
                {
                    MessageBox.Show($"Please enter a valid number for {textboxes[i].Name}", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }


            textBox2.Text = calcdes.ToString();

        }

        public void calcd_button_Click(object sender, EventArgs e)
        {

            
            TextBox[] value1 = { textBox32, textBox30, textBox29, textBox28 };
            TextBox[] textboxes = value1;
            int[] multipliers = { 10, 20, 30, 22 };
            for (int i = 0; i < textboxes.Length; i++)
            {
                int value;
                if (int.TryParse(textboxes[i].Text, out value))
                    calcd += value * multipliers[i];
                else
                {
                    MessageBox.Show($"Please enter a valid number for {textboxes[i].Name}", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            textBox9.Text = calcd.ToString();

        }

        public void CalcAll_Click_1(object sender, EventArgs e)
        {

            int total = CalcFood + CalcDes + CalcD;
            textBox10.Text = total.ToString();
        }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void groupBox3_Enter(object sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void label15_Click(object sender, EventArgs e) { }
        private void label19_Click(object sender, EventArgs e) { }
        private void label10_Click(object sender, EventArgs e) { }
        private void textBox8_TextChanged(object sender, EventArgs e) { }

        private void done_Button_Click(object sender, EventArgs e)
        {
            s = CalcTotal;
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new Form4().ShowDialog();
        }
    }
}
    