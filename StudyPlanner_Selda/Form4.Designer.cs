namespace StudyPlanner_Selda
{
    partial class Form4
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            this.guna2AddNewPlan = new Guna.UI2.WinForms.Guna2Button();
            this.guna2ViewPlans = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.SuspendLayout();
            // 
            // guna2AddNewPlan
            // 
            this.guna2AddNewPlan.BorderRadius = 20;
            this.guna2AddNewPlan.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2AddNewPlan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2AddNewPlan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2AddNewPlan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2AddNewPlan.FillColor = System.Drawing.Color.White;
            this.guna2AddNewPlan.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2AddNewPlan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.guna2AddNewPlan.Image = ((System.Drawing.Image)(resources.GetObject("guna2AddNewPlan.Image")));
            this.guna2AddNewPlan.ImageSize = new System.Drawing.Size(90, 90);
            this.guna2AddNewPlan.Location = new System.Drawing.Point(519, 376);
            this.guna2AddNewPlan.Name = "guna2AddNewPlan";
            this.guna2AddNewPlan.PressedColor = System.Drawing.Color.BlueViolet;
            this.guna2AddNewPlan.Size = new System.Drawing.Size(457, 176);
            this.guna2AddNewPlan.TabIndex = 0;
            this.guna2AddNewPlan.Text = "Add Plan";
            this.guna2AddNewPlan.Click += new System.EventHandler(this.guna2AddNewPlan_Click);
            // 
            // guna2ViewPlans
            // 
            this.guna2ViewPlans.BorderRadius = 20;
            this.guna2ViewPlans.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2ViewPlans.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2ViewPlans.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2ViewPlans.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2ViewPlans.FillColor = System.Drawing.Color.White;
            this.guna2ViewPlans.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.guna2ViewPlans.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.guna2ViewPlans.Image = ((System.Drawing.Image)(resources.GetObject("guna2ViewPlans.Image")));
            this.guna2ViewPlans.ImageSize = new System.Drawing.Size(90, 90);
            this.guna2ViewPlans.Location = new System.Drawing.Point(1027, 376);
            this.guna2ViewPlans.Name = "guna2ViewPlans";
            this.guna2ViewPlans.Size = new System.Drawing.Size(457, 176);
            this.guna2ViewPlans.TabIndex = 1;
            this.guna2ViewPlans.Text = "View my plans";
            this.guna2ViewPlans.Click += new System.EventHandler(this.guna2ViewPlans_Click);
            // 
            // guna2Button1
            // 
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.guna2Button1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.guna2Button1.ForeColor = System.Drawing.Color.White;
            this.guna2Button1.Location = new System.Drawing.Point(1856, 4);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.Size = new System.Drawing.Size(67, 52);
            this.guna2Button1.TabIndex = 2;
            this.guna2Button1.Text = "X";
            this.guna2Button1.Click += new System.EventHandler(this.guna2Button1_Click);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1924, 1055);
            this.Controls.Add(this.guna2Button1);
            this.Controls.Add(this.guna2ViewPlans);
            this.Controls.Add(this.guna2AddNewPlan);
            this.Name = "Form4";
            this.Text = "Form4";
            this.ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2Button guna2ViewPlans;
        private Guna.UI2.WinForms.Guna2Button guna2AddNewPlan;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
    }
}