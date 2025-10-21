using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WillyWindowApp
{
    public partial class BankMainForm : Form
    {
        public BankMainForm()
        {
            InitializeComponent();
        }

        private void BankMainForm_Load(object sender, EventArgs e)
        {

        }

        private void BankMainForm_Load_1(object sender, EventArgs e)
        {

        }

        private void MenuItem_OpenNewAccount_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("MenuItem_OpenNewAccount_Click to start");
            AddNewEmployee openNewAccountForm = new AddNewEmployee();

            openNewAccountForm.MdiParent = this;
            openNewAccountForm.Show();
        }

        private void MenuItem_ManageEmployee_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("MenuItem_OpenNewJointAccount_Click to start");
            ManageEmployee manage = new ManageEmployee();

            manage.MdiParent = this;
            manage.Show();

        }

        private void MenuItem_OpenBankStatement_Click(object sender, EventArgs e)
        {
            PersonalBankStatement personalbankstatement = new PersonalBankStatement();
            personalbankstatement.MdiParent = this;
            personalbankstatement.Show();

        }

        private void addBankAccountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageBankAccount manageBankAccount = new ManageBankAccount();
            manageBankAccount.MdiParent = this;
            manageBankAccount.Show();
        }
    }
}
