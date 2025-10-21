using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class Employee
    {
        private string _userID;
        private string _firstName;
        private string _lastName;
        private string _jobTitle;
        private int _salary;
        private DateTime _hireDate;
        private DateTime _lastUpdate;
        private String _password;
        private bool isUserAdmin;

        
        public Employee()
        {
            init();
        }
        public Employee(string userId)
        {
            init();
            _userID = userId;
        }

        private void init()
        {
            isUserAdmin = false;
        }




        public string UserID { get => _userID; set => _userID = value; }
        public string FirstName { get => _firstName; set => _firstName = value; }
        public string LastName { get => _lastName; set => _lastName = value; }
        public string JobTitle { get => _jobTitle; set => _jobTitle = value; }
        public int Salary { get => _salary; set => _salary = value; }
        public DateTime HireDate { get => _hireDate; set => _hireDate = value; }
        public DateTime LastUpdate { get => _lastUpdate; set => _lastUpdate = value; }
        public string Password { get => _password; set => _password = value; }
        public bool IsUserAdmin { get => isUserAdmin; set => isUserAdmin = value; }
    }
}
