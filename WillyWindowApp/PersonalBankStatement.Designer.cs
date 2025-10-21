namespace WillyWindowApp
{
    partial class PersonalBankStatement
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
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            LabelAccount = new Label();
            LabelDate = new Label();
            LabelAmount = new Label();
            LabelDescription = new Label();
            LabelBalance = new Label();
            LabelName = new Label();
            date = new TextBox();
            amount = new TextBox();
            description = new TextBox();
            username = new TextBox();
            account = new ComboBox();
            balance = new ComboBox();
            debit = new RadioButton();
            radioButton1 = new RadioButton();
            groupBox1 = new GroupBox();
            Add = new Button();
            Delete = new Button();
            dgvBankDetails = new DataGridView();
            Status = new DataGridViewCheckBoxColumn();
            TransactionDate = new DataGridViewTextBoxColumn();
            TransactionDescription = new DataGridViewTextBoxColumn();
            Debits = new DataGridViewTextBoxColumn();
            Credit = new DataGridViewTextBoxColumn();
            TransactionID = new DataGridViewTextBoxColumn();
            Update = new Button();
            totalLabel = new Label();
            bankBalance = new Label();
            totalcreditlb = new TextBox();
            totaldebitlb = new TextBox();
            balancelb = new TextBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBankDetails).BeginInit();
            SuspendLayout();
            // 
            // LabelAccount
            // 
            LabelAccount.AutoSize = true;
            LabelAccount.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelAccount.ForeColor = Color.Black;
            LabelAccount.ImageAlign = ContentAlignment.TopLeft;
            LabelAccount.Location = new Point(122, 47);
            LabelAccount.Name = "LabelAccount";
            LabelAccount.Size = new Size(101, 30);
            LabelAccount.TabIndex = 13;
            LabelAccount.Text = "Account:";
            // 
            // LabelDate
            // 
            LabelDate.AutoSize = true;
            LabelDate.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelDate.ForeColor = Color.Black;
            LabelDate.ImageAlign = ContentAlignment.TopLeft;
            LabelDate.Location = new Point(169, 111);
            LabelDate.Name = "LabelDate";
            LabelDate.Size = new Size(64, 30);
            LabelDate.TabIndex = 14;
            LabelDate.Text = "Date:";
            // 
            // LabelAmount
            // 
            LabelAmount.AutoSize = true;
            LabelAmount.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelAmount.ForeColor = Color.Black;
            LabelAmount.ImageAlign = ContentAlignment.TopLeft;
            LabelAmount.Location = new Point(123, 181);
            LabelAmount.Name = "LabelAmount";
            LabelAmount.Size = new Size(100, 30);
            LabelAmount.TabIndex = 15;
            LabelAmount.Text = "Amount:";
            // 
            // LabelDescription
            // 
            LabelDescription.AutoSize = true;
            LabelDescription.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelDescription.ForeColor = Color.Black;
            LabelDescription.ImageAlign = ContentAlignment.TopLeft;
            LabelDescription.Location = new Point(75, 245);
            LabelDescription.Name = "LabelDescription";
            LabelDescription.Size = new Size(131, 30);
            LabelDescription.TabIndex = 16;
            LabelDescription.Text = "Description:";
            // 
            // LabelBalance
            // 
            LabelBalance.AutoSize = true;
            LabelBalance.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelBalance.ForeColor = Color.Black;
            LabelBalance.ImageAlign = ContentAlignment.TopLeft;
            LabelBalance.Location = new Point(547, 175);
            LabelBalance.Name = "LabelBalance";
            LabelBalance.Size = new Size(94, 30);
            LabelBalance.TabIndex = 17;
            LabelBalance.Text = "Balance:";
            // 
            // LabelName
            // 
            LabelName.AutoSize = true;
            LabelName.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelName.ForeColor = Color.Black;
            LabelName.ImageAlign = ContentAlignment.TopLeft;
            LabelName.Location = new Point(560, 111);
            LabelName.Name = "LabelName";
            LabelName.Size = new Size(84, 30);
            LabelName.TabIndex = 18;
            LabelName.Text = "UserID:";
            // 
            // date
            // 
            date.BackColor = SystemColors.Window;
            date.BorderStyle = BorderStyle.FixedSingle;
            date.ForeColor = SystemColors.MenuText;
            date.Location = new Point(267, 113);
            date.MaxLength = 10;
            date.Name = "date";
            date.Size = new Size(215, 31);
            date.TabIndex = 19;
            // 
            // amount
            // 
            amount.BackColor = SystemColors.Window;
            amount.BorderStyle = BorderStyle.FixedSingle;
            amount.ForeColor = SystemColors.MenuText;
            amount.Location = new Point(267, 179);
            amount.MaxLength = 10;
            amount.Name = "amount";
            amount.Size = new Size(215, 31);
            amount.TabIndex = 20;
            // 
            // description
            // 
            description.BackColor = SystemColors.Window;
            description.BorderStyle = BorderStyle.FixedSingle;
            description.ForeColor = SystemColors.MenuText;
            description.Location = new Point(267, 243);
            description.MaxLength = 60;
            description.Name = "description";
            description.Size = new Size(830, 31);
            description.TabIndex = 21;
            // 
            // username
            // 
            username.BackColor = SystemColors.Window;
            username.BorderStyle = BorderStyle.FixedSingle;
            username.ForeColor = SystemColors.MenuText;
            username.Location = new Point(699, 113);
            username.MaxLength = 10;
            username.Name = "username";
            username.ReadOnly = true;
            username.Size = new Size(343, 31);
            username.TabIndex = 22;
            // 
            // account
            // 
            account.CausesValidation = false;
            account.DropDownStyle = ComboBoxStyle.DropDownList;
            account.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            account.FormattingEnabled = true;
            account.Location = new Point(267, 48);
            account.Name = "account";
            account.Size = new Size(215, 33);
            account.TabIndex = 25;
            account.SelectedIndexChanged += account_SelectedIndexChanged;
            // 
            // balance
            // 
            balance.DropDownStyle = ComboBoxStyle.DropDownList;
            balance.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            balance.FormattingEnabled = true;
            balance.Location = new Point(699, 176);
            balance.Name = "balance";
            balance.Size = new Size(343, 33);
            balance.TabIndex = 26;
            balance.SelectedIndexChanged += balance_SelectedIndexChanged;
            // 
            // debit
            // 
            debit.AutoSize = true;
            debit.Checked = true;
            debit.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            debit.Location = new Point(47, 76);
            debit.Name = "debit";
            debit.Size = new Size(83, 29);
            debit.TabIndex = 27;
            debit.TabStop = true;
            debit.Text = "Debit";
            debit.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            radioButton1.Location = new Point(47, 149);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(88, 29);
            radioButton1.TabIndex = 28;
            radioButton1.Text = "Credit";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioButton1);
            groupBox1.Controls.Add(debit);
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(1104, 37);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(215, 207);
            groupBox1.TabIndex = 29;
            groupBox1.TabStop = false;
            groupBox1.Text = "Credit - Debit";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // Add
            // 
            Add.BackColor = SystemColors.ControlLight;
            Add.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Add.Location = new Point(1384, 62);
            Add.Name = "Add";
            Add.Size = new Size(404, 49);
            Add.TabIndex = 30;
            Add.Text = "Add";
            Add.UseVisualStyleBackColor = false;
            Add.Click += Add_Click;
            // 
            // Delete
            // 
            Delete.BackColor = SystemColors.ControlLight;
            Delete.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Delete.Location = new Point(1384, 138);
            Delete.Name = "Delete";
            Delete.Size = new Size(404, 47);
            Delete.TabIndex = 31;
            Delete.Text = "Delete";
            Delete.UseVisualStyleBackColor = false;
            Delete.Click += Delete_Click;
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
            dgvBankDetails.Columns.AddRange(new DataGridViewColumn[] { Status, TransactionDate, TransactionDescription, Debits, Credit, TransactionID });
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = SystemColors.Window;
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle7.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
            dgvBankDetails.DefaultCellStyle = dataGridViewCellStyle7;
            dgvBankDetails.EnableHeadersVisualStyles = false;
            dgvBankDetails.Location = new Point(123, 311);
            dgvBankDetails.MultiSelect = false;
            dgvBankDetails.Name = "dgvBankDetails";
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = SystemColors.Control;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle8.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
            dgvBankDetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle8;
            dgvBankDetails.RowHeadersVisible = false;
            dgvBankDetails.RowHeadersWidth = 82;
            dgvBankDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBankDetails.Size = new Size(1665, 406);
            dgvBankDetails.TabIndex = 32;
            dgvBankDetails.CellContentClick += dgvBankDetails_CellContentClick;
            // 
            // Status
            // 
            Status.DataPropertyName = "Status";
            Status.FalseValue = "A";
            Status.Frozen = true;
            Status.HeaderText = "";
            Status.MinimumWidth = 10;
            Status.Name = "Status";
            Status.Resizable = DataGridViewTriState.False;
            Status.TrueValue = "C";
            Status.Width = 60;
            // 
            // TransactionDate
            // 
            TransactionDate.DataPropertyName = "TransactionDate";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            TransactionDate.DefaultCellStyle = dataGridViewCellStyle2;
            TransactionDate.Frozen = true;
            TransactionDate.HeaderText = "Date";
            TransactionDate.MinimumWidth = 10;
            TransactionDate.Name = "TransactionDate";
            TransactionDate.ReadOnly = true;
            TransactionDate.Resizable = DataGridViewTriState.False;
            TransactionDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            TransactionDate.Width = 150;
            // 
            // TransactionDescription
            // 
            TransactionDescription.DataPropertyName = "Description";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            TransactionDescription.DefaultCellStyle = dataGridViewCellStyle3;
            TransactionDescription.HeaderText = "Description";
            TransactionDescription.MinimumWidth = 10;
            TransactionDescription.Name = "TransactionDescription";
            TransactionDescription.ReadOnly = true;
            TransactionDescription.Resizable = DataGridViewTriState.False;
            TransactionDescription.SortMode = DataGridViewColumnSortMode.NotSortable;
            TransactionDescription.Width = 750;
            // 
            // Debits
            // 
            Debits.DataPropertyName = "Debits";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
            Debits.DefaultCellStyle = dataGridViewCellStyle4;
            Debits.HeaderText = "Debits";
            Debits.MinimumWidth = 10;
            Debits.Name = "Debits";
            Debits.ReadOnly = true;
            Debits.Resizable = DataGridViewTriState.False;
            Debits.SortMode = DataGridViewColumnSortMode.NotSortable;
            Debits.Width = 140;
            // 
            // Credit
            // 
            Credit.DataPropertyName = "Credit";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleRight;
            Credit.DefaultCellStyle = dataGridViewCellStyle5;
            Credit.HeaderText = "Credits";
            Credit.MinimumWidth = 10;
            Credit.Name = "Credit";
            Credit.ReadOnly = true;
            Credit.Resizable = DataGridViewTriState.False;
            Credit.SortMode = DataGridViewColumnSortMode.NotSortable;
            Credit.Width = 140;
            // 
            // TransactionID
            // 
            TransactionID.DataPropertyName = "TrasactionID";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            TransactionID.DefaultCellStyle = dataGridViewCellStyle6;
            TransactionID.HeaderText = "ID";
            TransactionID.MinimumWidth = 10;
            TransactionID.Name = "TransactionID";
            TransactionID.ReadOnly = true;
            TransactionID.Resizable = DataGridViewTriState.False;
            TransactionID.SortMode = DataGridViewColumnSortMode.NotSortable;
            TransactionID.Width = 160;
            // 
            // Update
            // 
            Update.BackColor = SystemColors.ControlLight;
            Update.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Update.Location = new Point(1384, 223);
            Update.Name = "Update";
            Update.Size = new Size(404, 47);
            Update.TabIndex = 33;
            Update.Text = "Update";
            Update.UseVisualStyleBackColor = false;
            Update.Click += Update_Click;
            // 
            // totalLabel
            // 
            totalLabel.AutoSize = true;
            totalLabel.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            totalLabel.ForeColor = Color.Black;
            totalLabel.ImageAlign = ContentAlignment.TopLeft;
            totalLabel.Location = new Point(945, 749);
            totalLabel.Name = "totalLabel";
            totalLabel.Size = new Size(67, 30);
            totalLabel.TabIndex = 34;
            totalLabel.Text = "Total:";
            totalLabel.Click += label1_Click;
            // 
            // bankBalance
            // 
            bankBalance.AutoSize = true;
            bankBalance.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bankBalance.ForeColor = Color.Black;
            bankBalance.ImageAlign = ContentAlignment.TopLeft;
            bankBalance.Location = new Point(841, 799);
            bankBalance.Name = "bankBalance";
            bankBalance.Size = new Size(149, 30);
            bankBalance.TabIndex = 37;
            bankBalance.Text = "Bank Balance:";
            // 
            // totalcreditlb
            // 
            totalcreditlb.BackColor = SystemColors.Control;
            totalcreditlb.BorderStyle = BorderStyle.None;
            totalcreditlb.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            totalcreditlb.ForeColor = SystemColors.MenuText;
            totalcreditlb.Location = new Point(1083, 747);
            totalcreditlb.MaxLength = 10;
            totalcreditlb.Name = "totalcreditlb";
            totalcreditlb.Size = new Size(142, 24);
            totalcreditlb.TabIndex = 39;
            totalcreditlb.Text = "$0";
            totalcreditlb.TextAlign = HorizontalAlignment.Right;
            // 
            // totaldebitlb
            // 
            totaldebitlb.BackColor = SystemColors.Control;
            totaldebitlb.BorderStyle = BorderStyle.None;
            totaldebitlb.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            totaldebitlb.ForeColor = SystemColors.MenuText;
            totaldebitlb.Location = new Point(1231, 747);
            totaldebitlb.MaxLength = 10;
            totaldebitlb.Name = "totaldebitlb";
            totaldebitlb.Size = new Size(140, 24);
            totaldebitlb.TabIndex = 40;
            totaldebitlb.Text = "$0";
            totaldebitlb.TextAlign = HorizontalAlignment.Right;
            // 
            // balancelb
            // 
            balancelb.BackColor = SystemColors.Control;
            balancelb.BorderStyle = BorderStyle.None;
            balancelb.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            balancelb.ForeColor = SystemColors.MenuText;
            balancelb.Location = new Point(1083, 801);
            balancelb.MaxLength = 10;
            balancelb.Name = "balancelb";
            balancelb.Size = new Size(142, 24);
            balancelb.TabIndex = 41;
            balancelb.Text = "$0";
            balancelb.TextAlign = HorizontalAlignment.Right;
            // 
            // PersonalBankStatement
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1885, 864);
            Controls.Add(balancelb);
            Controls.Add(totaldebitlb);
            Controls.Add(totalcreditlb);
            Controls.Add(bankBalance);
            Controls.Add(totalLabel);
            Controls.Add(Update);
            Controls.Add(dgvBankDetails);
            Controls.Add(Delete);
            Controls.Add(Add);
            Controls.Add(balance);
            Controls.Add(account);
            Controls.Add(username);
            Controls.Add(description);
            Controls.Add(amount);
            Controls.Add(date);
            Controls.Add(LabelName);
            Controls.Add(LabelBalance);
            Controls.Add(LabelDescription);
            Controls.Add(LabelAmount);
            Controls.Add(LabelDate);
            Controls.Add(LabelAccount);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Name = "PersonalBankStatement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bank Statement";
            Load += BankStatement_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBankDetails).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LabelAccount;
        private Label LabelDate;
        private Label LabelAmount;
        private Label LabelDescription;
        private Label LabelBalance;
        private Label LabelName;
        private TextBox date;
        private TextBox amount;
        private TextBox description;
        private TextBox username;
        private ComboBox account;
        private ComboBox balance;
        private RadioButton debit;
        private RadioButton radioButton1;
        private GroupBox groupBox1;
        private Button Add;
        private Button Delete;
        private DataGridView dgvBankDetails;
        private Button Update;
        private Label totalLabel;
        private Label bankBalance;
        private DataGridViewCheckBoxColumn Status;
        private DataGridViewTextBoxColumn TransactionDate;
        private DataGridViewTextBoxColumn TransactionDescription;
        private DataGridViewTextBoxColumn Debits;
        private DataGridViewTextBoxColumn Credit;
        private DataGridViewTextBoxColumn TransactionID;
        private TextBox totalcreditlb;
        private TextBox totaldebitlb;
        private TextBox balancelb;
    }
}