namespace WillyWindowApp
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            Login = new Label();
            TxtUserID = new Label();
            TxtPassword = new Label();
            UserID = new TextBox();
            Password = new TextBox();
            btLogin = new Button();
            btCancel = new Button();
            SuspendLayout();
            // 
            // Login
            // 
            resources.ApplyResources(Login, "Login");
            Login.Name = "Login";
            // 
            // TxtUserID
            // 
            resources.ApplyResources(TxtUserID, "TxtUserID");
            TxtUserID.Name = "TxtUserID";
            // 
            // TxtPassword
            // 
            resources.ApplyResources(TxtPassword, "TxtPassword");
            TxtPassword.Name = "TxtPassword";
            // 
            // UserID
            // 
            UserID.BackColor = SystemColors.Window;
            UserID.BorderStyle = BorderStyle.FixedSingle;
            resources.ApplyResources(UserID, "UserID");
            UserID.ForeColor = SystemColors.ControlText;
            UserID.Name = "UserID";
            // 
            // Password
            // 
            Password.BorderStyle = BorderStyle.FixedSingle;
            resources.ApplyResources(Password, "Password");
            Password.Name = "Password";
            // 
            // btLogin
            // 
            btLogin.BackColor = SystemColors.Window;
            btLogin.FlatAppearance.BorderColor = Color.White;
            btLogin.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btLogin.ForeColor = SystemColors.ActiveCaptionText;
            resources.ApplyResources(btLogin, "btLogin");
            btLogin.Name = "btLogin";
            btLogin.UseVisualStyleBackColor = false;
            btLogin.Click += btLogin_Click;
            // 
            // btCancel
            // 
            btCancel.BackColor = SystemColors.Window;
            btCancel.FlatAppearance.BorderColor = Color.White;
            btCancel.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btCancel.ForeColor = SystemColors.ActiveCaptionText;
            resources.ApplyResources(btCancel, "btCancel");
            btCancel.Name = "btCancel";
            btCancel.UseVisualStyleBackColor = false;
            btCancel.Click += btCancel_Click;
            // 
            // LoginForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            Controls.Add(btCancel);
            Controls.Add(btLogin);
            Controls.Add(Password);
            Controls.Add(UserID);
            Controls.Add(TxtPassword);
            Controls.Add(TxtUserID);
            Controls.Add(Login);
            Name = "LoginForm";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Login;
        private Label TxtUserID;
        private Label TxtPassword;
        private TextBox UserID;
        private TextBox Password;
        private Button btLogin;
        private Button btCancel;
    }
}
