namespace WillyWindowApp
{
    partial class AddNewEmployee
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
            LabelUserId = new Label();
            LabelFirstName = new Label();
            LabelSalary = new Label();
            LabelHireDate = new Label();
            LabelJobTitle = new Label();
            LabelLastName = new Label();
            userID = new TextBox();
            FirstName = new TextBox();
            LastName = new TextBox();
            JobTitle = new TextBox();
            Salary = new TextBox();
            HireDate = new TextBox();
            addEmployee = new Button();
            AddUserAdmin = new CheckBox();
            LabelPassword = new Label();
            Password = new TextBox();
            SuspendLayout();
            // 
            // LabelUserId
            // 
            LabelUserId.AutoSize = true;
            LabelUserId.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelUserId.ForeColor = Color.Black;
            LabelUserId.Location = new Point(461, 108);
            LabelUserId.Name = "LabelUserId";
            LabelUserId.Size = new Size(111, 37);
            LabelUserId.TabIndex = 0;
            LabelUserId.Text = "UserID:";
            // 
            // LabelFirstName
            // 
            LabelFirstName.AutoSize = true;
            LabelFirstName.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelFirstName.ForeColor = Color.Black;
            LabelFirstName.Location = new Point(409, 167);
            LabelFirstName.Name = "LabelFirstName";
            LabelFirstName.Size = new Size(163, 37);
            LabelFirstName.TabIndex = 1;
            LabelFirstName.Text = "First Name:";
            // 
            // LabelSalary
            // 
            LabelSalary.AutoSize = true;
            LabelSalary.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelSalary.ForeColor = Color.Black;
            LabelSalary.Location = new Point(468, 405);
            LabelSalary.Name = "LabelSalary";
            LabelSalary.Size = new Size(104, 37);
            LabelSalary.TabIndex = 2;
            LabelSalary.Text = "Salary:";
            // 
            // LabelHireDate
            // 
            LabelHireDate.AutoSize = true;
            LabelHireDate.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelHireDate.ForeColor = Color.Black;
            LabelHireDate.Location = new Point(232, 464);
            LabelHireDate.Name = "LabelHireDate";
            LabelHireDate.Size = new Size(340, 37);
            LabelHireDate.TabIndex = 3;
            LabelHireDate.Text = "Hire Date (yyyy-mm-dd):";
            // 
            // LabelJobTitle
            // 
            LabelJobTitle.AutoSize = true;
            LabelJobTitle.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelJobTitle.ForeColor = Color.Black;
            LabelJobTitle.Location = new Point(437, 346);
            LabelJobTitle.Name = "LabelJobTitle";
            LabelJobTitle.Size = new Size(135, 37);
            LabelJobTitle.TabIndex = 4;
            LabelJobTitle.Text = "Job Title:";
            LabelJobTitle.Click += LabelJobTitle_Click;
            // 
            // LabelLastName
            // 
            LabelLastName.AutoSize = true;
            LabelLastName.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelLastName.ForeColor = Color.Black;
            LabelLastName.Location = new Point(413, 226);
            LabelLastName.Name = "LabelLastName";
            LabelLastName.Size = new Size(159, 37);
            LabelLastName.TabIndex = 5;
            LabelLastName.Text = "Last Name:";
            // 
            // userID
            // 
            userID.BackColor = SystemColors.Window;
            userID.BorderStyle = BorderStyle.FixedSingle;
            userID.ForeColor = SystemColors.MenuText;
            userID.Location = new Point(590, 109);
            userID.MaxLength = 10;
            userID.Name = "userID";
            userID.Size = new Size(200, 39);
            userID.TabIndex = 6;
            // 
            // FirstName
            // 
            FirstName.BackColor = SystemColors.ButtonHighlight;
            FirstName.BorderStyle = BorderStyle.FixedSingle;
            FirstName.Location = new Point(590, 168);
            FirstName.MaxLength = 20;
            FirstName.Name = "FirstName";
            FirstName.Size = new Size(200, 39);
            FirstName.TabIndex = 7;
            // 
            // LastName
            // 
            LastName.BackColor = SystemColors.ButtonHighlight;
            LastName.BorderStyle = BorderStyle.FixedSingle;
            LastName.Location = new Point(590, 227);
            LastName.MaxLength = 30;
            LastName.Name = "LastName";
            LastName.Size = new Size(200, 39);
            LastName.TabIndex = 8;
            // 
            // JobTitle
            // 
            JobTitle.BackColor = SystemColors.ButtonHighlight;
            JobTitle.BorderStyle = BorderStyle.FixedSingle;
            JobTitle.Location = new Point(590, 344);
            JobTitle.MaxLength = 20;
            JobTitle.Name = "JobTitle";
            JobTitle.Size = new Size(200, 39);
            JobTitle.TabIndex = 9;
            // 
            // Salary
            // 
            Salary.BackColor = SystemColors.ButtonHighlight;
            Salary.BorderStyle = BorderStyle.FixedSingle;
            Salary.Location = new Point(590, 403);
            Salary.Name = "Salary";
            Salary.Size = new Size(200, 39);
            Salary.TabIndex = 10;
            // 
            // HireDate
            // 
            HireDate.BackColor = SystemColors.ButtonHighlight;
            HireDate.BorderStyle = BorderStyle.FixedSingle;
            HireDate.Location = new Point(590, 462);
            HireDate.Name = "HireDate";
            HireDate.Size = new Size(200, 39);
            HireDate.TabIndex = 11;
            HireDate.TextChanged += HireDate_TextChanged;
            // 
            // addEmployee
            // 
            addEmployee.BackColor = SystemColors.ScrollBar;
            addEmployee.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            addEmployee.Location = new Point(99, 611);
            addEmployee.Name = "addEmployee";
            addEmployee.Size = new Size(348, 46);
            addEmployee.TabIndex = 12;
            addEmployee.Text = "Add Employee";
            addEmployee.UseVisualStyleBackColor = false;
            addEmployee.Click += addEmployee_Click;
            // 
            // AddUserAdmin
            // 
            AddUserAdmin.AutoSize = true;
            AddUserAdmin.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AddUserAdmin.ForeColor = SystemColors.MenuText;
            AddUserAdmin.Location = new Point(868, 108);
            AddUserAdmin.Name = "AddUserAdmin";
            AddUserAdmin.Size = new Size(234, 36);
            AddUserAdmin.TabIndex = 13;
            AddUserAdmin.Text = "Add User Admin";
            AddUserAdmin.UseVisualStyleBackColor = true;
            AddUserAdmin.CheckedChanged += AddUserAdmin_CheckedChanged;
            // 
            // LabelPassword
            // 
            LabelPassword.AutoSize = true;
            LabelPassword.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelPassword.ForeColor = Color.Black;
            LabelPassword.Location = new Point(868, 166);
            LabelPassword.Name = "LabelPassword";
            LabelPassword.Size = new Size(146, 37);
            LabelPassword.TabIndex = 14;
            LabelPassword.Text = "Password:";
            // 
            // Password
            // 
            Password.BackColor = SystemColors.ButtonHighlight;
            Password.BorderStyle = BorderStyle.FixedSingle;
            Password.Enabled = false;
            Password.Location = new Point(1020, 168);
            Password.MaxLength = 30;
            Password.Name = "Password";
            Password.PasswordChar = '*';
            Password.Size = new Size(292, 39);
            Password.TabIndex = 15;
            // 
            // AddNewEmployee
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Menu;
            ClientSize = new Size(1414, 772);
            Controls.Add(Password);
            Controls.Add(LabelPassword);
            Controls.Add(AddUserAdmin);
            Controls.Add(addEmployee);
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
            Name = "AddNewEmployee";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add New Employee";
            Load += AddNewEmployee_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LabelUserId;
        private Label LabelFirstName;
        private Label LabelSalary;
        private Label LabelHireDate;
        private Label LabelJobTitle;
        private Label LabelLastName;
        private TextBox userID;
        private TextBox FirstName;
        private TextBox LastName;
        private TextBox JobTitle;
        private TextBox Salary;
        private TextBox HireDate;
        private Button addEmployee;
        private CheckBox AddUserAdmin;
        private Label LabelPassword;
        private TextBox Password;
    }
}