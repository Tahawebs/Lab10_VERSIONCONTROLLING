using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private LoginManager loginManager;

        public Form1()
        {
            InitializeComponent();
            loginManager = new LoginManager("admin", "123");
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Uname_TextChanged(object sender, EventArgs e)
        {

        }

        private void Pass_TextChanged(object sender, EventArgs e)
        {

        }

        private void Loginbtn_Click(object sender, EventArgs e)
        {
            string username = Uname.Text;
            string password = Pass.Text;

            var result = loginManager.ValidateCredentials(username, password);
            label1.Text = $"Result: {result}";
        }
    }
}
