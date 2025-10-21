namespace WillyWindowApp
{
    partial class ManageBankAccount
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            LabelBankAccountNumber = new Label();
            bankAccountNumber = new TextBox();
            buttonAdd = new Button();
            UserIDList = new ComboBox();
            labelUserID = new Label();
            dgvBankDetails = new DataGridView();
            BankAccNum = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvBankDetails).BeginInit();
            SuspendLayout();
            // 
            // LabelBankAccountNumber
            // 
            LabelBankAccountNumber.AutoSize = true;
            LabelBankAccountNumber.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelBankAccountNumber.ForeColor = Color.Black;
            LabelBankAccountNumber.Location = new Point(44, 149);
            LabelBankAccountNumber.Margin = new Padding(2, 0, 2, 0);
            LabelBankAccountNumber.Name = "LabelBankAccountNumber";
            LabelBankAccountNumber.Size = new Size(462, 54);
            LabelBankAccountNumber.TabIndex = 13;
            LabelBankAccountNumber.Text = "Bank Account Number:";
            // 
            // bankAccountNumber
            // 
            bankAccountNumber.BackColor = SystemColors.Window;
            bankAccountNumber.BorderStyle = BorderStyle.FixedSingle;
            bankAccountNumber.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bankAccountNumber.ForeColor = SystemColors.MenuText;
            bankAccountNumber.Location = new Point(514, 149);
            bankAccountNumber.Margin = new Padding(2);
            bankAccountNumber.MaxLength = 20;
            bankAccountNumber.Name = "bankAccountNumber";
            bankAccountNumber.Size = new Size(388, 61);
            bankAccountNumber.TabIndex = 1;
            // 
            // buttonAdd
            // 
            buttonAdd.Font = new Font("Segoe UI", 28F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonAdd.Location = new Point(983, 51);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(314, 119);
            buttonAdd.TabIndex = 21;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // UserIDList
            // 
            UserIDList.CausesValidation = false;
            UserIDList.DropDownStyle = ComboBoxStyle.DropDownList;
            UserIDList.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            UserIDList.FormattingEnabled = true;
            UserIDList.Location = new Point(514, 66);
            UserIDList.Name = "UserIDList";
            UserIDList.Size = new Size(388, 56);
            UserIDList.TabIndex = 26;
            UserIDList.SelectedIndexChanged += UserIDList_SelectedIndexChanged;
            // 
            // labelUserID
            // 
            labelUserID.AutoSize = true;
            labelUserID.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelUserID.ForeColor = Color.Black;
            labelUserID.Location = new Point(344, 65);
            labelUserID.Margin = new Padding(2, 0, 2, 0);
            labelUserID.Name = "labelUserID";
            labelUserID.Size = new Size(162, 54);
            labelUserID.TabIndex = 27;
            labelUserID.Text = "UserID:";
            // 
            // dgvBankDetails
            // 
            dgvBankDetails.AllowUserToAddRows = false;
            dgvBankDetails.AllowUserToDeleteRows = false;
            dgvBankDetails.AllowUserToResizeColumns = false;
            dgvBankDetails.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvBankDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvBankDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBankDetails.Columns.AddRange(new DataGridViewColumn[] { BankAccNum });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvBankDetails.DefaultCellStyle = dataGridViewCellStyle3;
            dgvBankDetails.EnableHeadersVisualStyles = false;
            dgvBankDetails.Location = new Point(190, 328);
            dgvBankDetails.MultiSelect = false;
            dgvBankDetails.Name = "dgvBankDetails";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvBankDetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvBankDetails.RowHeadersVisible = false;
            dgvBankDetails.RowHeadersWidth = 82;
            dgvBankDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBankDetails.Size = new Size(150, 406);
            dgvBankDetails.TabIndex = 33;
            dgvBankDetails.CellContentClick += dgvBankDetails_CellContentClick;
            // 
            // BankAccNum
            // 
            BankAccNum.DataPropertyName = "BankAccNum";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            BankAccNum.DefaultCellStyle = dataGridViewCellStyle2;
            BankAccNum.Frozen = true;
            BankAccNum.HeaderText = "Bank Account Numbers";
            BankAccNum.MinimumWidth = 10;
            BankAccNum.Name = "BankAccNum";
            BankAccNum.ReadOnly = true;
            BankAccNum.Resizable = DataGridViewTriState.False;
            BankAccNum.SortMode = DataGridViewColumnSortMode.NotSortable;
            BankAccNum.Width = 150;
            // 
            // ManageBankAccount
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1693, 865);
            Controls.Add(dgvBankDetails);
            Controls.Add(labelUserID);
            Controls.Add(UserIDList);
            Controls.Add(buttonAdd);
            Controls.Add(bankAccountNumber);
            Controls.Add(LabelBankAccountNumber);
            Name = "ManageBankAccount";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ManageBankAccount";
            Load += ManageBankAccount_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBankDetails).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LabelBankAccountNumber;
        private Label labelUserID;
        private TextBox userID;
        private TextBox bankAccountNumber;
        private Button buttonAdd;
        private ComboBox UserIDList;
        private DataGridView dgvBankDetails;
        private DataGridViewTextBoxColumn BankAccNum;
    }
}