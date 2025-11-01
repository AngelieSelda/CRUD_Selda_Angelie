using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;



namespace StudyPlanner_Selda
{
    public partial class Form1 : Form
    {
        string connectionString = "server=localhost;uid=root;pwd=Elie@_102906;database=mysystem;";

        public Form1()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.DoubleBuffered = true;

        }

       

        private void btnLogin_Click(object sender, EventArgs e)
        {

        }

        private void guna2btnSignUp_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();

        }

        private void guna2btnLogin_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();

        }
    }
}
