using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormMyBikes
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void buttonLogon_Click(object sender, EventArgs e)
        {
            if (textBoxUser.Text == "admin" && textBoxPassword.Text == "123")
            {
                Form1 mainForm = new Form1();
                mainForm.ShowDialog();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Wrong input");
                textBoxUser.Clear();
                textBoxUser.Focus();
                textBoxPassword.Clear();
            }
        }
    }
}
