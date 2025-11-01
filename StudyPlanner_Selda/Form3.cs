using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudyPlanner_Selda
{
    public partial class Form3 : Form
    {
        string connectionString = "server=localhost;uid=root;pwd=Elie@_102906;database=mysystem;";

        public Form3()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;

            // Hide password by default
            guna2TxtPassword.PasswordChar = '*';
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // For custom panel design if needed
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            // Log in button
            string userName = guna2TxtUserName.Text.Trim();
            string password = guna2TxtPassword.Text.Trim();

            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter username and password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();

                    string query = "SELECT id, name FROM users WHERE user_name = @UserName AND password = @Password";

                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserName", userName);
                        cmd.Parameters.AddWithValue("@Password", password);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int userId = reader.GetInt32("id");
                                string name = reader.GetString("name");

                                // Go directly to dashboard after successful login
                                Form4 dashboard = new Form4(userId, name);
                                dashboard.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Invalid username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2CheckBoxShowPass_CheckedChanged(object sender, EventArgs e)
        {
            // Show or hide password
            guna2TxtPassword.PasswordChar = guna2CheckBoxShowPass.Checked ? '\0' : '*';
        }

        private void guna2btnExit_Click(object sender, EventArgs e)
        {
            // Exit button (optional confirmation can be added here)
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            // Back to Form1
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}
