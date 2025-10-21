namespace WillyWindowApp
{
    partial class ManageEmployee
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
            HireDate = new TextBox();
            Salary = new TextBox();
            JobTitle = new TextBox();
            LastName = new TextBox();
            FirstName = new TextBox();
            userID = new TextBox();
            LabelLastName = new Label();
            LabelJobTitle = new Label();
            LabelHireDate = new Label();
            LabelSalary = new Label();
            LabelFirstName = new Label();
            LabelUserId = new Label();
            btFindEmployee = new Button();
            btDeleteEmployee = new Button();
            btChanges = new Button();
            SuspendLayout();
            // 
            // HireDate
            // 
            HireDate.BackColor = SystemColors.ButtonHighlight;
            HireDate.BorderStyle = BorderStyle.FixedSingle;
            HireDate.Enabled = false;
            HireDate.Location = new Point(644, 447);
            HireDate.Name = "HireDate";
            HireDate.Size = new Size(200, 39);
            HireDate.TabIndex = 23;
            HireDate.TextChanged += HireDate_TextChanged;
            // 
            // Salary
            // 
            Salary.BackColor = SystemColors.ButtonHighlight;
            Salary.BorderStyle = BorderStyle.FixedSingle;
            Salary.Enabled = false;
            Salary.Location = new Point(644, 388);
            Salary.Name = "Salary";
            Salary.Size = new Size(200, 39);
            Salary.TabIndex = 22;
            // 
            // JobTitle
            // 
            JobTitle.BackColor = SystemColors.ButtonHighlight;
            JobTitle.BorderStyle = BorderStyle.FixedSingle;
            JobTitle.Enabled = false;
            JobTitle.Location = new Point(644, 329);
            JobTitle.MaxLength = 20;
            JobTitle.Name = "JobTitle";
            JobTitle.Size = new Size(200, 39);
            JobTitle.TabIndex = 21;
            // 
            // LastName
            // 
            LastName.BackColor = SystemColors.ButtonHighlight;
            LastName.BorderStyle = BorderStyle.FixedSingle;
            LastName.Enabled = false;
            LastName.Location = new Point(644, 212);
            LastName.MaxLength = 30;
            LastName.Name = "LastName";
            LastName.Size = new Size(200, 39);
            LastName.TabIndex = 20;
            // 
            // FirstName
            // 
            FirstName.BackColor = SystemColors.ButtonHighlight;
            FirstName.BorderStyle = BorderStyle.FixedSingle;
            FirstName.Enabled = false;
            FirstName.Location = new Point(644, 153);
            FirstName.MaxLength = 20;
            FirstName.Name = "FirstName";
            FirstName.Size = new Size(200, 39);
            FirstName.TabIndex = 19;
            // 
            // userID
            // 
            userID.BackColor = SystemColors.Window;
            userID.BorderStyle = BorderStyle.FixedSingle;
            userID.ForeColor = SystemColors.MenuText;
            userID.Location = new Point(644, 94);
            userID.MaxLength = 10;
            userID.Name = "userID";
            userID.Size = new Size(200, 39);
            userID.TabIndex = 18;
            // 
            // LabelLastName
            // 
            LabelLastName.AutoSize = true;
            LabelLastName.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelLastName.ForeColor = Color.Black;
            LabelLastName.Location = new Point(467, 211);
            LabelLastName.Name = "LabelLastName";
            LabelLastName.Size = new Size(159, 37);
            LabelLastName.TabIndex = 17;
            LabelLastName.Text = "Last Name:";
            // 
            // LabelJobTitle
            // 
            LabelJobTitle.AutoSize = true;
            LabelJobTitle.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelJobTitle.ForeColor = Color.Black;
            LabelJobTitle.Location = new Point(491, 331);
            LabelJobTitle.Name = "LabelJobTitle";
            LabelJobTitle.Size = new Size(135, 37);
            LabelJobTitle.TabIndex = 16;
            LabelJobTitle.Text = "Job Title:";
            // 
            // LabelHireDate
            // 
            LabelHireDate.AutoSize = true;
            LabelHireDate.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelHireDate.ForeColor = Color.Black;
            LabelHireDate.Location = new Point(286, 449);
            LabelHireDate.Name = "LabelHireDate";
            LabelHireDate.Size = new Size(340, 37);
            LabelHireDate.TabIndex = 15;
            LabelHireDate.Text = "Hire Date (yyyy-mm-dd):";
            // 
            // LabelSalary
            // 
            LabelSalary.AutoSize = true;
            LabelSalary.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelSalary.ForeColor = Color.Black;
            LabelSalary.Location = new Point(522, 390);
            LabelSalary.Name = "LabelSalary";
            LabelSalary.Size = new Size(104, 37);
            LabelSalary.TabIndex = 14;
            LabelSalary.Text = "Salary:";
            // 
            // LabelFirstName
            // 
            LabelFirstName.AutoSize = true;
            LabelFirstName.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelFirstName.ForeColor = Color.Black;
            LabelFirstName.Location = new Point(463, 152);
            LabelFirstName.Name = "LabelFirstName";
            LabelFirstName.Size = new Size(163, 37);
            LabelFirstName.TabIndex = 13;
            LabelFirstName.Text = "First Name:";
            // 
            // LabelUserId
            // 
            LabelUserId.AutoSize = true;
            LabelUserId.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelUserId.ForeColor = Color.Black;
            LabelUserId.Location = new Point(515, 93);
            LabelUserId.Name = "LabelUserId";
            LabelUserId.Size = new Size(111, 37);
            LabelUserId.TabIndex = 12;
            LabelUserId.Text = "UserID:";
            // 
            // btFindEmployee
            // 
            btFindEmployee.BackColor = SystemColors.ControlDark;
            btFindEmployee.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btFindEmployee.Location = new Point(322, 587);
            btFindEmployee.Name = "btFindEmployee";
            btFindEmployee.Size = new Size(271, 46);
            btFindEmployee.TabIndex = 24;
            btFindEmployee.Text = "Find Employee";
            btFindEmployee.UseVisualStyleBackColor = false;
            btFindEmployee.Click += btFindEmployee_Click;
            // 
            // btDeleteEmployee
            // 
            btDeleteEmployee.BackColor = SystemColors.ControlDark;
            btDeleteEmployee.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btDeleteEmployee.Location = new Point(322, 658);
            btDeleteEmployee.Name = "btDeleteEmployee";
            btDeleteEmployee.Size = new Size(317, 46);
            btDeleteEmployee.TabIndex = 25;
            btDeleteEmployee.Text = "Delete Employee ";
            btDeleteEmployee.UseVisualStyleBackColor = false;
            btDeleteEmployee.Click += btDeleteEmployee_Click;
            // 
            // btChanges
            // 
            btChanges.BackColor = SystemColors.ControlDark;
            btChanges.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btChanges.Location = new Point(682, 587);
            btChanges.Name = "btChanges";
            btChanges.Size = new Size(267, 46);
            btChanges.TabIndex = 26;
            btChanges.Text = "Save Changes";
            btChanges.UseVisualStyleBackColor = false;
            btChanges.Click += btChanges_Click;
            // 
            // ManageEmployee
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(1708, 759);
            Controls.Add(btChanges);
            Controls.Add(btDeleteEmployee);
            Controls.Add(btFindEmployee);
            Controls.Add(HireDate);
            Controls.Add(Salary);
            Controls.Add(JobTitle);
            Controls.Add(LastName);
            Controls.Add(FirstName);
            Controls.Add(userID);
            Controls.Add(LabelLastName);
            Controls.Add(LabelJobTitle);
            Controls.Add(LabelHireDate);
            Controls.Add(LabelSalary);
            Controls.Add(LabelFirstName);
            Controls.Add(LabelUserId);
            Name = "ManageEmployee";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Manage Employee";
            Load += ManageEmployee_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox HireDate;
        private TextBox Salary;
        private TextBox JobTitle;
        private TextBox LastName;
        private TextBox FirstName;
        private TextBox userID;
        private Label LabelLastName;
        private Label LabelJobTitle;
        private Label LabelHireDate;
        private Label LabelSalary;
        private Label LabelFirstName;
        private Label LabelUserId;
        private Button btFindEmployee;
        private Button btDeleteEmployee;
        private Button button1;
        private Button btChanges;
    }
}