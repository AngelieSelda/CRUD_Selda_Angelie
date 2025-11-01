using Guna.UI2.WinForms;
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
    public partial class Form6 : Form
    {
        string connectionString = "server=localhost;uid=root;pwd=Elie@_102906;database=mysystem;";
        private int currentUserId;

        // Constructor na may userId para malaman kung sino ang user
        public Form6(int userId)
        {
            InitializeComponent();
            currentUserId = userId;

            LoadSubjects();   // Fill ComboBox with subjects
            LoadPlans();      // Show all plans initially
        }

        // Load unique subjects to ComboBox
        private void LoadSubjects()
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT DISTINCT Subject FROM plans WHERE user_id=@UserId";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@UserId", currentUserId);

                    MySqlDataReader reader = cmd.ExecuteReader();
                    guna2ComboBoxSubjects.Items.Clear();

                    while (reader.Read())
                    {
                        guna2ComboBoxSubjects.Items.Add(reader["Subject"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading subjects: " + ex.Message);
            }
        }

        // Load plans into DataGridView (optionally filtered)
        private void LoadPlans(string subjectFilter = "", string searchText = "")
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT ProjectName, Subject, DueDate, Note, Progress " +
                                   "FROM plans WHERE user_id=@UserId";

                    if (!string.IsNullOrEmpty(subjectFilter))
                        query += " AND Subject=@Subject";

                    if (!string.IsNullOrEmpty(searchText))
                        query += " AND (ProjectName LIKE @Search OR Subject LIKE @Search OR Note LIKE @Search)";

                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@UserId", currentUserId);

                    if (!string.IsNullOrEmpty(subjectFilter))
                        cmd.Parameters.AddWithValue("@Subject", subjectFilter);

                    if (!string.IsNullOrEmpty(searchText))
                        cmd.Parameters.AddWithValue("@Search", "%" + searchText + "%");

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    guna2DataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading plans: " + ex.Message);
            }
        }

        // DELETE selected plan
        private void guna2btnDELETE_Click(object sender, EventArgs e)
        {
            if (guna2DataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a plan to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string projectName = guna2DataGridView1.SelectedRows[0].Cells["ProjectName"].Value.ToString();
            string subject = guna2DataGridView1.SelectedRows[0].Cells["Subject"].Value.ToString();

            var result = MessageBox.Show($"Are you sure you want to delete this plan?\nProject: {projectName}\nSubject: {subject}", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection con = new MySqlConnection(connectionString))
                    {
                        con.Open();
                        string query = "DELETE FROM plans WHERE user_id=@UserId AND ProjectName=@ProjectName AND Subject=@Subject";
                        MySqlCommand cmd = new MySqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@UserId", currentUserId);
                        cmd.Parameters.AddWithValue("@ProjectName", projectName);
                        cmd.Parameters.AddWithValue("@Subject", subject);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Plan deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSubjects();
                    LoadPlans();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting plan: " + ex.Message);
                }
            }
        }

        // Refresh button
        private void guna2BtnREFERESH_Click(object sender, EventArgs e)
        {
            guna2TextBox1.Clear();
            guna2ComboBoxSubjects.SelectedIndex = -1;
            LoadSubjects();
            LoadPlans();
        }

        // Exit button
        private void guna2btnEXIT_Click(object sender, EventArgs e)
        {
            Form4 f4 = new Form4(currentUserId, ""); // Pass userId to keep user info
            f4.Show();
            this.Hide();
        }

        // Search button
        private void guna2BtnSEARCH_Click(object sender, EventArgs e)
        {
            string searchText = guna2TextBox1.Text.Trim();
            string selectedSubject = guna2ComboBoxSubjects.Text.Trim();
            LoadPlans(selectedSubject, searchText);
        }

        // Auto-filter when ComboBox selection changes
        private void guna2ComboBoxSubjects_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedSubject = guna2ComboBoxSubjects.Text.Trim();
            LoadPlans(selectedSubject);
        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

    
        
    }
}