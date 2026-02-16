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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            string[] user = { "noor", "kholoud", "habiba", "nada" , "omar" };
            string[] Password = { "n123", "k123", "h123", "n123" , "omar123" };
            int flag = 0;
            string user_name = username_textbox.Text;
            string password = password_textbox.Text;
            if(string.IsNullOrEmpty(user_name)||string.IsNullOrEmpty(password))
                    {
                MessageBox.Show("Cann't be Empty");
            }
            else
            {
                for (int i = 0; i < user.Length; i++)
                {
                    if (user[i] == user_name && Password[i] == password)
                    {
                        flag = 1;

                    }
                }

                if (flag == 1)
                {
                    //Form3 form3 = new Form3();
                    //form3.Show();
                    //this.Hide();
                    //Form9 form9 = new Form9();
                    //form9.Show();
                    new Form3().ShowDialog();


                }
                else
                {
                    MessageBox.Show("Invalide user name or password");
                }

            }
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}