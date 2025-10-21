using Common;
using Dataaccess;
using System;
using System.Windows.Forms;

namespace WillyWindowApp
{
    public partial class ManageEmployee : Form
    {
        public ManageEmployee()
        {
            InitializeComponent();
        }

        private void btFindEmployee_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.userID.Text))
            {
                MessageBox.Show("UserID is empty");
                return;
            }

            Employee employee = new Employee(this.userID.Text);
            EmployeeDAO employeeDAO = new EmployeeDAO();
            bool findEmployee = employeeDAO.getEmployee(employee);
            if (findEmployee)
            {
                //populate windows with employee info.
                this.FirstName.Text = employee.FirstName;
                this.LastName.Text = employee.LastName;
                this.JobTitle.Text = employee.JobTitle;
                this.Salary.Text = Convert.ToString(employee.Salary);
                this.HireDate.Text = employee.HireDate.ToString("yyyy-MM-dd");

                //enable and allow to update
                this.FirstName.Enabled = true;
                this.LastName.Enabled = true;
                this.JobTitle.Enabled = true;
                this.Salary.Enabled = true;
                this.HireDate.Enabled = true;
            }
            else
            {
                MessageBox.Show("Employee not found!");
            }


        }

        private void ManageEmployee_Load(object sender, EventArgs e)
        {

        }

        private void btDeleteEmployee_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.userID.Text))
            {
                MessageBox.Show("UserID is empty");
                return;
            }
            if (this.FirstName.Enabled == false)
            {
                MessageBox.Show("Please find the employee before deleting an employee.");
                return;
            }

            Employee employee = new Employee(this.userID.Text);
            EmployeeDAO employeeDAO = new EmployeeDAO();
            bool findEmployee = employeeDAO.getEmployee(employee);
            bool delEmployee = employeeDAO.delEmployee(employee);
            if (findEmployee)
            {

                if (delEmployee)
                {
                    MessageBox.Show("Employee has been successfully deleted.");
                }
                else
                {
                    MessageBox.Show("Failed to delete employee.");
                }
            }



        }


        private void HireDate_TextChanged(object sender, EventArgs e)
        {

        }

        private void btChanges_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.userID.Text))
            {
                MessageBox.Show("UserID is empty");
                return;
            }
            if (this.FirstName.Enabled == false)
            {
                MessageBox.Show("Please find the employee and make changes before saving.");
                return;
            }

            Employee employee = new Employee(this.userID.Text);
            EmployeeDAO employeeDAO = new EmployeeDAO();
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

            bool manageEmployee = employeeDAO.modifyEmployee(employee);

            if(manageEmployee) 
            {
                MessageBox.Show("Successfully changed");
            }
            else
            {
                MessageBox.Show("Failed to save changes.");
            }

        }
    }
}
