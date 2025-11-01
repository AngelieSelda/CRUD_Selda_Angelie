using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Guna.UI2.WinForms;

namespace StudyPlanner_Selda
{
    public partial class Form4 : Form
    {
        private int userId;
        private string userName;

        //  Constructor na may parameters (galing sa Form3)
        string connectionString = "server=localhost;uid=root;pwd=Elie@_102906;database=mysystem;";

        public Form4(int id, string name)
        {
            InitializeComponent();
            this.userId = id;
            this.userName = name;

            //  maximize window
            this.WindowState = FormWindowState.Maximized;

            // Add "Welcome" label programmatically
            AddWelcomeLabel();
        }

        // Function to create and add Guna2HtmlLabel dynamically
        private void AddWelcomeLabel()
        {
            Guna2HtmlLabel guna2HtmlLabelWelcome = new Guna2HtmlLabel();

            guna2HtmlLabelWelcome.Text = $"<b>Welcome,</b> <font color='deeppink'>{userName}</font>!";
            guna2HtmlLabelWelcome.Font = new Font("Segoe UI", 22, FontStyle.Regular);
            guna2HtmlLabelWelcome.AutoSize = false;
            guna2HtmlLabelWelcome.Size = new Size(this.Width, 120);
            guna2HtmlLabelWelcome.Dock = DockStyle.Top;
            guna2HtmlLabelWelcome.TextAlignment = ContentAlignment.MiddleCenter;
            guna2HtmlLabelWelcome.BackColor = Color.Transparent;

            // optional background panel for contrast
            guna2HtmlLabelWelcome.Margin = new Padding(0, 60, 0, 40);

            // Add to form controls
            this.Controls.Add(guna2HtmlLabelWelcome);
            guna2HtmlLabelWelcome.BringToFront();
        }

        private void guna2AddNewPlan_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Add New Plan clicked!");
            

            Form5 addPlanForm = new Form5(userId);
            addPlanForm.Show();
            this.Hide();

        }

        private void guna2ViewPlans_Click(object sender, EventArgs e)
        {

            Form6 viewPlansForm = new Form6(userId);
            viewPlansForm.Show();
            this.Hide(); 
        }

        private void guna2HtmlLabelWelcome_Click(object sender, EventArgs e)
        {
           
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();

        }

     
    }
}