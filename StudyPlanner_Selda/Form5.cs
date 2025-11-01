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
    public partial class Form5 : Form
    {
        private int currentUserId;
        string connectionString = "server=localhost;uid=root;pwd=Elie@_102906;database=mysystem;";


        public Form5(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
            this.WindowState = FormWindowState.Maximized;

            // Setup numericUpDown
            guna2NumericUpDown1.Minimum = 10;
            guna2NumericUpDown1.Maximum = 100;
            guna2NumericUpDown1.Increment = 10;
            guna2NumericUpDown1.Value = 10;

            LoadPlans(); // Ipakita agad ang data sa DataGridView

            guna2DataGridView1.CellClick += guna2DataGridView1_CellClick;
            guna2ButtonUpdate.Enabled = false;
        }

        // Load plans ng current user
        private void LoadPlans()
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();

                //  Include id for internal reference (for Update/Delete)
                string query = @"
        SELECT 
            id, 
            ROW_NUMBER() OVER (ORDER BY id ASC) AS PlanNumber,
            ProjectName,
            Subject,
            DueDate,
            Note,
            Progress
        FROM plans
        WHERE user_id = @UserId
        ORDER BY id ASC;
        ";

                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@UserId", currentUserId);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                guna2DataGridView1.DataSource = dt;

              
                guna2DataGridView1.Columns["id"].Visible = false;

               
                guna2DataGridView1.Columns["PlanNumber"].HeaderText = "Plan #";
                guna2DataGridView1.Columns["ProjectName"].HeaderText = "Project Name";
                guna2DataGridView1.Columns["Subject"].HeaderText = "Subject";
                guna2DataGridView1.Columns["DueDate"].HeaderText = "Due Date";
                guna2DataGridView1.Columns["Note"].HeaderText = "Notes";
                guna2DataGridView1.Columns["Progress"].HeaderText = "Progress (%)";

              
                guna2DataGridView1.Columns["PlanNumber"].DisplayIndex = 0;
            }
        }




        // Add new plan
        private void guna2ButtonAdd_Click(object sender, EventArgs e)
        {
            string projectName = guna2TextBoxprojectName.Text.Trim();
            string subject = guna2txtSubject.Text.Trim();
            string dueDateText = guna2txtDate.Text.Trim();
            string note = guna2Note.Text.Trim();
            int progress = (int)guna2NumericUpDown1.Value;

            if (string.IsNullOrEmpty(subject))
            {
                MessageBox.Show("Please fill in the Subject.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!DateTime.TryParse(dueDateText, out DateTime dueDate))
            {
                MessageBox.Show("Invalid date format. Please enter a valid date (MM/dd/yyyy).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();

                    string countQuery = "SELECT COUNT(*) FROM plans WHERE user_id = @UserId";
                    MySqlCommand countCmd = new MySqlCommand(countQuery, con);
                    countCmd.Parameters.AddWithValue("@UserId", currentUserId);
                    int planCount = Convert.ToInt32(countCmd.ExecuteScalar());

                  
                    int userPlanNumber = planCount + 1;

                   
                    string query = "INSERT INTO plans (user_id, ProjectName, Subject, DueDate, Note, Progress, user_plan_number) " +
                                   "VALUES (@UserId, @ProjectName, @Subject, @DueDate, @Note, @Progress, @UserPlanNumber)";

                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserId", currentUserId);
                        cmd.Parameters.AddWithValue("@ProjectName", projectName);
                        cmd.Parameters.AddWithValue("@Subject", subject);
                        cmd.Parameters.AddWithValue("@DueDate", dueDate);
                        cmd.Parameters.AddWithValue("@Note", note);
                        cmd.Parameters.AddWithValue("@Progress", progress);
                        cmd.Parameters.AddWithValue("@UserPlanNumber", userPlanNumber);

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show($"Plan #{userPlanNumber} added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("⚠️ No rows inserted. Please check your data.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }

                ClearFields();
                LoadPlans();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"MySQL Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"General Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Update existing plan
        private void guna2ButtonUpdate_Click(object sender, EventArgs e)
        {

            // Check kung may napiling row
            if (guna2DataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a plan first before updating.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int planId = Convert.ToInt32(guna2DataGridView1.CurrentRow.Cells["id"].Value);
            string projectName = guna2TextBoxprojectName.Text.Trim();
            string subject = guna2txtSubject.Text.Trim();
            string dueDateText = guna2txtDate.Text.Trim();
            string note = guna2Note.Text.Trim();
            int progress = (int)guna2NumericUpDown1.Value;

            if (!DateTime.TryParse(dueDateText, out DateTime dueDate))
            {
                MessageBox.Show("Invalid date format. Please enter a valid date.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();

                    
                    string query = "UPDATE plans SET " +
                                   "ProjectName=@ProjectName, " +
                                   "Subject=@Subject, " +
                                   "DueDate=@DueDate, " +
                                   "Note=@Note, " +
                                   "Progress=@Progress " +
                                   "WHERE id=@PlanId AND user_id=@UserId";

                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ProjectName", projectName);
                    cmd.Parameters.AddWithValue("@Subject", subject);
                    cmd.Parameters.AddWithValue("@DueDate", dueDate);
                    cmd.Parameters.AddWithValue("@Note", note);
                    cmd.Parameters.AddWithValue("@Progress", progress);
                    cmd.Parameters.AddWithValue("@PlanId", planId);
                    cmd.Parameters.AddWithValue("@UserId", currentUserId);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Plan updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("No plan was updated. Please check your selection.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                ClearFields();
                LoadPlans();
                guna2ButtonUpdate.Enabled = false; // Disable after updating
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        // Cancel button
        private void guna2ButtonCancel_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form4 f4 = new Form4(currentUserId, ""); // Pass userId to keep user info
            f4.Show();
        }

        // Clear text boxes
        private void ClearFields()
        {
            guna2TextBoxprojectName.Clear();
            guna2txtSubject.Clear();
            guna2txtDate.Clear();
            guna2Note.Clear();
            guna2NumericUpDown1.Value = 10;

        }

        // Load selected plan into fields
        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = guna2DataGridView1.Rows[e.RowIndex];
                guna2TextBoxprojectName.Text = row.Cells["ProjectName"].Value.ToString();
                guna2txtSubject.Text = row.Cells["Subject"].Value.ToString();
                guna2txtDate.Text = row.Cells["DueDate"].Value.ToString();
                guna2Note.Text = row.Cells["Note"].Value.ToString();
                guna2NumericUpDown1.Value = Convert.ToInt32(row.Cells["Progress"].Value);

                // Enable Update button now
                guna2ButtonUpdate.Enabled = true;
            }

        }

        private void guna2BtnDelete_Click(object sender, EventArgs e)
        {
            if (guna2DataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a plan to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int planId = Convert.ToInt32(guna2DataGridView1.SelectedRows[0].Cells["id"].Value);

            var result = MessageBox.Show("Are you sure you want to delete this plan?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection con = new MySqlConnection(connectionString))
                    {
                        con.Open();
                        string query = "DELETE FROM plans WHERE id=@PlanId AND user_id=@UserId";
                        MySqlCommand cmd = new MySqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@PlanId", planId);
                        cmd.Parameters.AddWithValue("@UserId", currentUserId);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Plan deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadPlans();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
