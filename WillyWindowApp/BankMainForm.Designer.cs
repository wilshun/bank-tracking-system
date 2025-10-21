namespace WillyWindowApp
{
    partial class BankMainForm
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
            menuStrip1 = new MenuStrip();
            fToolStripMenuItem = new ToolStripMenuItem();
            newToolStripMenuItem = new ToolStripMenuItem();
            MenuItem_OpenNewAccount = new ToolStripMenuItem();
            MenuItem_ManageEmployee = new ToolStripMenuItem();
            addBankAccountToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            MenuItem_OpenBankStatement = new ToolStripMenuItem();
            fToolStripMenuItem1 = new ToolStripMenuItem();
            viewToolStripMenuItem = new ToolStripMenuItem();
            windowToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = SystemColors.Control;
            menuStrip1.ImageScalingSize = new Size(32, 32);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fToolStripMenuItem, fToolStripMenuItem1, viewToolStripMenuItem, windowToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(5, 2, 0, 2);
            menuStrip1.Size = new Size(1219, 33);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // fToolStripMenuItem
            // 
            fToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newToolStripMenuItem, openToolStripMenuItem });
            fToolStripMenuItem.Name = "fToolStripMenuItem";
            fToolStripMenuItem.ShortcutKeys = Keys.Alt | Keys.F;
            fToolStripMenuItem.Size = new Size(54, 29);
            fToolStripMenuItem.Text = "&File";
            // 
            // newToolStripMenuItem
            // 
            newToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { MenuItem_OpenNewAccount, MenuItem_ManageEmployee, addBankAccountToolStripMenuItem });
            newToolStripMenuItem.Name = "newToolStripMenuItem";
            newToolStripMenuItem.Size = new Size(270, 34);
            newToolStripMenuItem.Text = "New";
            // 
            // MenuItem_OpenNewAccount
            // 
            MenuItem_OpenNewAccount.Name = "MenuItem_OpenNewAccount";
            MenuItem_OpenNewAccount.Size = new Size(271, 34);
            MenuItem_OpenNewAccount.Text = "Add New Employee";
            MenuItem_OpenNewAccount.Click += MenuItem_OpenNewAccount_Click;
            // 
            // MenuItem_ManageEmployee
            // 
            MenuItem_ManageEmployee.Name = "MenuItem_ManageEmployee";
            MenuItem_ManageEmployee.Size = new Size(271, 34);
            MenuItem_ManageEmployee.Text = "Manage Employee";
            MenuItem_ManageEmployee.Click += MenuItem_ManageEmployee_Click;
            // 
            // addBankAccountToolStripMenuItem
            // 
            addBankAccountToolStripMenuItem.Name = "addBankAccountToolStripMenuItem";
            addBankAccountToolStripMenuItem.Size = new Size(271, 34);
            addBankAccountToolStripMenuItem.Text = "Add Bank Account";
            addBankAccountToolStripMenuItem.Click += addBankAccountToolStripMenuItem_Click;
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { MenuItem_OpenBankStatement });
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.Size = new Size(270, 34);
            openToolStripMenuItem.Text = "Open";
            // 
            // MenuItem_OpenBankStatement
            // 
            MenuItem_OpenBankStatement.Name = "MenuItem_OpenBankStatement";
            MenuItem_OpenBankStatement.Size = new Size(308, 34);
            MenuItem_OpenBankStatement.Text = "Personal Bank Statement";
            MenuItem_OpenBankStatement.Click += MenuItem_OpenBankStatement_Click;
            // 
            // fToolStripMenuItem1
            // 
            fToolStripMenuItem1.Name = "fToolStripMenuItem1";
            fToolStripMenuItem1.Size = new Size(58, 29);
            fToolStripMenuItem1.Text = "&Edit";
            // 
            // viewToolStripMenuItem
            // 
            viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            viewToolStripMenuItem.Size = new Size(65, 29);
            viewToolStripMenuItem.Text = "View";
            // 
            // windowToolStripMenuItem
            // 
            windowToolStripMenuItem.Name = "windowToolStripMenuItem";
            windowToolStripMenuItem.Size = new Size(94, 29);
            windowToolStripMenuItem.Text = "Window";
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(65, 29);
            helpToolStripMenuItem.Text = "Help";
            // 
            // BankMainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1219, 589);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(2);
            Name = "BankMainForm";
            Text = "US Bank";
            WindowState = FormWindowState.Maximized;
            Load += BankMainForm_Load_1;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fToolStripMenuItem;
        private ToolStripMenuItem fToolStripMenuItem1;
        private ToolStripMenuItem viewToolStripMenuItem;
        private ToolStripMenuItem windowToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem newToolStripMenuItem;
        private ToolStripMenuItem MenuItem_OpenNewAccount;
        private ToolStripMenuItem MenuItem_ManageEmployee;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripMenuItem MenuItem_OpenBankStatement;
        private ToolStripMenuItem addBankAccountToolStripMenuItem;
    }
}