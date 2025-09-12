using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TALLERFormsApp1
{
    public partial class Login_Form2 : Form
    {
        public Login_Form2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var user=txtuser.Text;
            var password=txtpassword.Text;
            var ventana = new Form1();
            if (user == "LUIS" && password == "1234")
                ventana.ShowDialog();
            else
                MessageBox.Show("error");
            
            

        }
    }
}
