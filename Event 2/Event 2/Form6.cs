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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }
        public class EmployeeCounts
        {
            //Define
            public int Manager { get; private set; }
            public int SoundEngineer { get; private set; }
            public int Chefs { get; private set; }
            public int Waiters { get; private set; }

            //give them default values
            public EmployeeCounts()
            {
                Manager = 0;
                SoundEngineer = 0;
                Chefs = 0;
                Waiters = 0;
            }

            public EmployeeCounts(string manager, string soundEngineer, string chefs, string waiters)
            {
                Manager = ConvertToInt(manager, nameof(Manager));
                SoundEngineer = ConvertToInt(soundEngineer, nameof(SoundEngineer));
                Chefs = ConvertToInt(chefs, nameof(Chefs));
                Waiters = ConvertToInt(waiters, nameof(Waiters));
            }

            // Convert text into num and verift this
            public int ConvertToInt(string input, string propertyName)
            {
                if (int.TryParse(input, out int result))
                {
                    return result;
                }
                else
                {
                    throw new ArgumentException($"Invalid input for {propertyName}");
                }
            }
        } 

    private void done_Button_Click(object sender, EventArgs e)
    {
        try
        {

            EmployeeCounts employeeCounts = new EmployeeCounts(
                nmangers_textBox.Text,
                nsound_textBox.Text,
                nchefs_textBox.Text,
                nwaitres_textBox.Text
            );


            int a = employeeCounts.Manager;
            int b = employeeCounts.SoundEngineer;
            int c = employeeCounts.Chefs;
            int d = employeeCounts.Waiters;


            MessageBox.Show($"Managers: {a}, Sound Engineers: {b}, Chefs: {c}, Waiters: {d}");
        }
        catch (ArgumentException ex)
        {

            MessageBox.Show(ex.Message);
        }
    }

    private void cancel_Button_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}
    }

