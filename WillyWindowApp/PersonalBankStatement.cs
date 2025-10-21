using Common;
using Dataaccess;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;

namespace WillyWindowApp
{
    public partial class PersonalBankStatement : Form
    {

        private Collection<BankAccountTransaction> transactionList;
        public PersonalBankStatement()
        {
            InitializeComponent();
        }

        private void BankStatement_Load(object sender, EventArgs e)
        {
            this.username.Text = Global.UserID;
            //populate bank account list 
            populateBankAccountList(Global.UserID);

            //populatet date with current date
            this.date.Text = DateTime.Now.ToString("yyyy-MM-dd");

            this.dgvBankDetails.ColumnHeadersDefaultCellStyle.SelectionBackColor = this.dgvBankDetails.ColumnHeadersDefaultCellStyle.BackColor;

            populateBalanceDropdown();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            BankAccountTransaction bankTransaction = new BankAccountTransaction();
            bankTransaction.UserID = Global.UserID;
            bankTransaction.Name = Global.UserID;

            if (this.account.SelectedItem is null)
            {
                MessageBox.Show("Account is empty");
                return;
            }



            bankTransaction.BankAccountNumber = this.account.SelectedItem.ToString();

            try
            {
                bankTransaction.TransactionDate = DateTime.Parse(date.Text);
            }
            catch (Exception ex)
            {

                MessageBox.Show("Invalid date");
                return;
            }

            double amount;

            try
            {
                amount = Double.Parse(this.amount.Text);
            }
            catch (Exception ex)
            {

                MessageBox.Show("Invalid trasaction amount");
                return;
            }

            if (this.debit.Checked)
            {
                bankTransaction.Debits = amount;
                bankTransaction.Credit = 0;
            }
            else
            {
                bankTransaction.Credit = amount;
                bankTransaction.Debits = 0;
            }

            if (String.IsNullOrEmpty(this.description.Text) == null)
            {
                MessageBox.Show("Please enter a description.");
                return;
            }

            DialogResult userAnswer = MessageBox.Show("Are you sure you want to add a new transaction?",
                "Confirm Add", MessageBoxButtons.YesNo);
            if (userAnswer != DialogResult.Yes)
            {
                return;
            }

            bankTransaction.Description = this.description.Text;
            bankTransaction.Curr_prev = Global.CURRENT; //C means current, P mean previous
            bankTransaction.Status = Global.ACTIVE; //A means active, and N means no active

            BankDAO bankDAO = new BankDAO();
            int totalInsert = bankDAO.addBankTransaction(bankTransaction);
            if (totalInsert <= 0)
            {
                MessageBox.Show("Failed to insert new transaction");
                return;
            }
            MessageBox.Show("Successfully inserted new transaction");


            this.populateDGVBankTransaction();
        }


        private void Delete_Click(object sender, EventArgs e)
        {
            DataGridViewRow currentRow = this.dgvBankDetails.CurrentRow;
            if (currentRow == null)
            {
                MessageBox.Show("No transaction row has been selected");
                return;
            }
            string transactionID = currentRow.Cells["TransactionID"].Value.ToString();

            DialogResult userAnswer = MessageBox.Show("Confirm to delete transaction row = " + transactionID,
                "Confirm Deletion", MessageBoxButtons.OKCancel);
            if (userAnswer != DialogResult.OK)
            {
                return;
            }


            BankAccountTransaction bankAccountTransaction = new BankAccountTransaction();
            bankAccountTransaction.UserID = Global.UserID;
            bankAccountTransaction.BankAccountNumber = currentRow.Cells["BankAccountNumber"].Value.ToString();
            bankAccountTransaction.TrasactionID = Int32.Parse(currentRow.Cells["TransactionID"].Value.ToString());


            BankDAO bankdao = new BankDAO();

            int totalDelete = bankdao.deleteBankTransaction(bankAccountTransaction);
            if (totalDelete <= 0)
            {
                MessageBox.Show("Failed to delete bank transaction " + transactionID);
                return;
            }

            MessageBox.Show("Successfully deleted bank transaction " + transactionID);


            this.populateDGVBankTransaction(); //refresh




        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void populateBankAccountList(string userID)
        {
            BankDAO bankdao = new BankDAO();
            Collection<BankAccount> bankAccountList = bankdao.getBankAccountList(userID);
            for (int i = 0; i < bankAccountList.Count; i++)
            {
                BankAccount bankAccount = bankAccountList[i];
                this.account.Items.Add(bankAccount.BankAccountNumber);
            }

        }

        private void populateBalanceDropdown()
        {
            this.balance.Items.Add(new DisplayValue("Current Balance", "CB"));


            DisplayValue displayvalue = new DisplayValue("Last Statement Balance", "LB");
            this.balance.Items.Add(displayvalue);




            this.balance.SelectedIndex = 0;
            //autimatically select the first option to display
        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void populateDGVBankTransaction()
        {
            if (this.account.SelectedItem == null)
            {
                return;
            }

            string accountNumber = (string)this.account.SelectedItem;

            BankDAO bankDAO = new BankDAO();
            BankDto bankDto = new BankDto();

            DisplayValue balance = (DisplayValue)this.balance.SelectedItem;
            //string status = "*";
            if (balance.Text == "Current Balance")
            {
                bankDto.Status = "*";
            }
            else
            {
                bankDto.Status = "C";
            }

            bankDto.AccountNumber = accountNumber;
            bankDto.UserID = Global.UserID;

            bankDAO.getBankTransactionList2(bankDto);
            if (bankDto.TransactionList == null)
            {
                MessageBox.Show("Failed to retrieve bank transaction");
                return;
            }

            transactionList = bankDto.TransactionList;

            //populate data into grid
            this.dgvBankDetails.DataSource = bankDto.TransactionList;

            //hide columns not in grid view 
            // int totalRow = transactionList.Count;
            this.dgvBankDetails.Columns["UserID"].Visible = false;
            this.dgvBankDetails.Columns["Curr_prev"].Visible = false;
            this.dgvBankDetails.Columns["BankAccountNumber"].Visible = false;
            this.dgvBankDetails.Columns["Name"].Visible = false;
            this.dgvBankDetails.Columns["DbStatus"].Visible = false;


            //populate totalCredit, totalDebit, and bank balance
            populateAmount(this.totalcreditlb, bankDto.TotalCredit);
            populateAmount(this.totaldebitlb, bankDto.TotalDebit);
            populateAmount(this.balancelb, bankDto.BankBalance);




        }

        private void populateAmount(TextBox textbox, double value)
        {
            if (value >= 0)
            {
                textbox.Text = "$" + value;
                textbox.ForeColor = Color.Black;

            }
            else
            {
                textbox.Text = "-$" + Math.Abs(value);
                textbox.ForeColor = Color.Red;
            }
        }

        private void account_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.account.SelectedItem == null)
            {
                return;
            }
            populateDGVBankTransaction();
        }

        private void Update_Click(object sender, EventArgs e)
        {
            //find all updare bank transaction records
            Collection<BankAccountTransaction> modifiedTransactionList = getModifiedBankAccountTransaction();
            //MessageBox.Show("Updated: " + modifiedTransactionList.Count);

            if (modifiedTransactionList.Count == 0)
            {
                MessageBox.Show("No update record found. Total update records = " + modifiedTransactionList.Count);
                return;
            }

            //update BankAccountTransaaction
            BankDAO bankDAO = new BankDAO();
            int totalUpdate = bankDAO.updateBankTransaction(modifiedTransactionList);
            if (totalUpdate == modifiedTransactionList.Count)
            {
                MessageBox.Show("Updated successfully.");

            }
            else
            {
                MessageBox.Show("Total updated = " + totalUpdate + ", total modified records = " + modifiedTransactionList.Count);

            }

            //refresh bank statement
            populateDGVBankTransaction();


        }

        private Collection<BankAccountTransaction> getModifiedBankAccountTransaction()
        {
            Collection<BankAccountTransaction> modifiedTransactionList = new Collection<BankAccountTransaction>();
            BankAccountTransaction bankAccountTransaction = null;

            for (int i = 0; i < transactionList.Count; i++)
            {
                bankAccountTransaction = transactionList[i];

                //if bankAccountTransaction has been modified, add it to the modified transaction list. 
                if (bankAccountTransaction.Status != bankAccountTransaction.DbStatus)
                {
                    modifiedTransactionList.Add(bankAccountTransaction);
                }


            }


            return modifiedTransactionList;
        }

        private void balance_SelectedIndexChanged(object sender, EventArgs e)
        {
            populateDGVBankTransaction();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dgvBankDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
