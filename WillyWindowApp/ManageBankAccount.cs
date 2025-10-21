using Common;
using Dataaccess;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WillyWindowApp
{
    public partial class ManageBankAccount : Form
    {
        public ManageBankAccount()
        {
            InitializeComponent();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.bankAccountNumber.Text))
            {
                MessageBox.Show("Bank Account Number is empty");
                return;
            }
            if (string.IsNullOrEmpty(this.UserIDList.Text))
            {
                MessageBox.Show("UserID is empty");
                return;
            }
            BankAccount bankAccount = new BankAccount();
            bankAccount.UserID = this.UserIDList.Text.Trim();
            bankAccount.BankAccountNumber = this.bankAccountNumber.Text;

            BankDAO bankDAO = new BankDAO();
            int totalInsert = bankDAO.addBankAccount(bankAccount);
            if (totalInsert > 0)
            {
                populateBankAccountList(this.UserIDList.Text);
                MessageBox.Show("Good");
                return;
            }
            if (totalInsert == 0)
            {
                MessageBox.Show("Bad");
            }
        }

        private void ManageBankAccount_Load(object sender, EventArgs e)
        {
            populateUserIDList();
        }
        private void populateUserIDList()
        {
            BankDAO bankdao = new BankDAO();
            Collection<string> bankAccountUserIDList = bankdao.getBankAccountUserIDList();
            for (int i = 0; i < bankAccountUserIDList.Count; i++)
            {
                string userid = bankAccountUserIDList[i];
                this.UserIDList.Items.Add(userid);
            }

        }
        private void populateBankAccountList(string userID)
        {
            BankDAO bankDAO = new BankDAO();
            Collection<BankAccount> bankAccountList = bankDAO.getBankAccountList(userID);

            if (bankAccountList == null || bankAccountList.Count == 0)
            {
                MessageBox.Show("No bank accounts found for user: " + userID);
                this.dgvBankDetails.DataSource = null;
                return;
            }

            this.dgvBankDetails.AutoGenerateColumns = false;
            this.dgvBankDetails.Columns.Clear();

            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.DataPropertyName = "BankAccountNumber";
            col.HeaderText = "Bank Account Number";
            col.Name = "BankAccountNumber";

            this.dgvBankDetails.Columns.Add(col);
            this.dgvBankDetails.DataSource = bankAccountList;

            this.dgvBankDetails.ClearSelection();
            this.dgvBankDetails.DefaultCellStyle.SelectionBackColor = Color.White;
            this.dgvBankDetails.DefaultCellStyle.SelectionForeColor = Color.Black;
        }

        private void UserIDList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.UserIDList.SelectedItem == null)
                return;

            string selectedUserID = this.UserIDList.SelectedItem.ToString();
            populateBankAccountList(selectedUserID);
        }

        private void dgvBankDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
