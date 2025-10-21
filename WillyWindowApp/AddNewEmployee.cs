using Common;
using Dataaccess;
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
    public partial class AddNewEmployee : Form
    {
        public AddNewEmployee()
        {
            InitializeComponent();
        }

        private void AddNewEmployee_Load(object sender, EventArgs e)
        {

        }


        private void LabelJobTitle_Click(object sender, EventArgs e)
        {

        }

        private void addEmployee_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.userID.Text))
            {
                MessageBox.Show("UserID is empty");
                return;
            }
            if (string.IsNullOrEmpty(this.FirstName.Text))
            {
                MessageBox.Show("First Name is empty");
                return;
            }
            if (string.IsNullOrEmpty(this.LastName.Text))
            {
                MessageBox.Show("Last Name is empty");
                return;
            }
            if (string.IsNullOrEmpty(this.JobTitle.Text))
            {
                MessageBox.Show("Job Title is empty");
                return;
            }
            if (string.IsNullOrEmpty(this.Salary.Text))
            {
                MessageBox.Show("Salary is empty");
                return;
            }
            if (string.IsNullOrEmpty(this.HireDate.Text))
            {
                MessageBox.Show("Hire Date is empty");
                return;
            }

            if (this.AddUserAdmin.Checked && string.IsNullOrEmpty(this.Password.Text))
            {
                MessageBox.Show("Password is empty");
                return;
            }
            Employee employee = new Employee();

            employee.UserID = this.userID.Text;
            employee.FirstName = this.FirstName.Text;
            employee.LastName = this.LastName.Text;
            employee.Salary = Int32.Parse(this.Salary.Text);
            employee.JobTitle = this.JobTitle.Text;

            try
            {
                employee.HireDate = DateTime.Parse(HireDate.Text);
            }
            catch (Exception ex)
            {
                //employee.HireDate = DateTime.Now;
                MessageBox.Show("Invalid Hire Date using format yyyy-mm-dd");
                return;
            }

            if (this.AddUserAdmin.Checked)
            {
                //user is admin. remember to create user login record
                employee.IsUserAdmin = true;
                employee.Password = this.Password.Text;
            }

            EmployeeDAO employeeDAO = new EmployeeDAO();
            bool addFlag = employeeDAO.addEmployee(employee);

            if (addFlag)
            {
                MessageBox.Show("Add new employee successfully");
            }
            else
            {
                MessageBox.Show("Failed to add new employee");
            }
        }

        private void AddUserAdmin_CheckedChanged(object sender, EventArgs e)
        {
            if (this.AddUserAdmin.Checked)
            {
                this.Password.Enabled = true;
                this.Password.Focus();
            }
            else
            {
                this.Password.Text = "";
                this.Password.Enabled = false;
            }
        }

        private void HireDate_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
