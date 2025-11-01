using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using MySql.Data.MySqlClient;

namespace StudyPlanner_Selda
{
    public partial class Form2 : Form
    {
        // Database connection string
        string connectionString = "server=localhost;uid=root;pwd=Elie@_102906;database=mysystem;";

        public Form2()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;

            // Disable Sign-In button until checkbox is checked
            guna2BtnSignIn.Enabled = false;
            this.guna2CheckBox1.CheckedChanged += new EventHandler(this.guna2CheckBox1_CheckedChanged);

            // Hide passwords by default
            guna2TxtPassword.PasswordChar = '*';
            guna2TxtRetype.PasswordChar = '*';
        }

        // 🔹 Handles user registration and validation
        private void guna2BtnSignIn_Click(object sender, EventArgs e)
        {
            string userName = guna2TxtUserName.Text.Trim();
            string name = guna2TxtName.Text.Trim();
            string email = guna2TxtEmail.Text.Trim();
            string password = guna2TxtPassword.Text;
            string retype = guna2TxtRetype.Text;

            // Validate fields
            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(name) ||
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(retype))
            {
                MessageBox.Show("Please fill all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate name (letters only)
            if (!Regex.IsMatch(name, @"^[a-zA-Z\s]+$"))
            {
                MessageBox.Show("Name must contain letters only.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate email format
            if (!email.Contains("@") || !email.EndsWith("gmail.com"))
            {
                MessageBox.Show("Email must be a valid Gmail address (example@gmail.com).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check password match
            if (password != retype)
            {
                MessageBox.Show("Passwords do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate password strength
            if (!IsStrongPassword(password))
            {
                MessageBox.Show("Password must be at least 8 characters long and include uppercase, lowercase, number, and special character.",
                                "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Require agreement to Terms of Use
            if (!guna2CheckBox1.Checked)
            {
                MessageBox.Show("You must agree to the Terms of Use before creating an account.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Insert new user into database after validation
            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();

                    // Check if email already exists
                    string checkEmailQuery = "SELECT COUNT(*) FROM users WHERE email = @Email";
                    using (MySqlCommand checkEmailCmd = new MySqlCommand(checkEmailQuery, con))
                    {
                        checkEmailCmd.Parameters.AddWithValue("@Email", email);
                        int emailCount = Convert.ToInt32(checkEmailCmd.ExecuteScalar());
                        if (emailCount > 0)
                        {
                            MessageBox.Show("Email already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Check if username already exists
                    string checkUserQuery = "SELECT COUNT(*) FROM users WHERE user_name = @UserName";
                    using (MySqlCommand checkUserCmd = new MySqlCommand(checkUserQuery, con))
                    {
                        checkUserCmd.Parameters.AddWithValue("@UserName", userName);
                        int userCount = Convert.ToInt32(checkUserCmd.ExecuteScalar());
                        if (userCount > 0)
                        {
                            MessageBox.Show("User Name already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Insert user data
                    string insertQuery = "INSERT INTO users (user_name, name, email, password) VALUES (@UserName, @Name, @Email, @Password)";
                    using (MySqlCommand cmd = new MySqlCommand(insertQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@UserName", userName);
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Password", password);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Redirect to Login Form
                    Form1 loginForm = new Form1();
                    loginForm.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 🔹 Password strength validation helper
        private bool IsStrongPassword(string password)
        {
            if (password.Length < 8)
                return false;

            bool hasUpper = false, hasLower = false, hasDigit = false, hasSpecial = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c)) hasUpper = true;
                else if (char.IsLower(c)) hasLower = true;
                else if (char.IsDigit(c)) hasDigit = true;
                else hasSpecial = true;
            }

            return hasUpper && hasLower && hasDigit && hasSpecial;
        }

        // 🔹 Enables the Sign-In button only if the checkbox is checked
        private void guna2CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            guna2BtnSignIn.Enabled = guna2CheckBox1.Checked;
        }

        // Toggles password visibility
        private void guna2CheckBoxShowPass_CheckedChanged(object sender, EventArgs e)
        {
            if (guna2CheckBoxShowPass.Checked)
            {
                guna2TxtPassword.PasswordChar = '\0';
                guna2TxtRetype.PasswordChar = '\0';
            }
            else
            {
                guna2TxtPassword.PasswordChar = '*';
                guna2TxtRetype.PasswordChar = '*';
            }
        }

        // Redirects user to Login form
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Hide();
        }

        // Button hover effect – change color on hover
        private void guna2Button1_MouseEnter(object sender, EventArgs e)
        {
            guna2Button1.FillColor = Color.Green;
            guna2Button1.ForeColor = Color.White;
        }

        // Button hover effect – restore color when mouse leaves
        private void guna2Button1_MouseLeave(object sender, EventArgs e)
        {
            guna2Button1.FillColor = Color.Red;
            guna2Button1.ForeColor = Color.Black;
        }
    }
}
