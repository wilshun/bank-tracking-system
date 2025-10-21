using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class BankAccount
    {
        private string _userID;
        private string _bankAccountNumber;

        public BankAccount()
        {
        }
        public BankAccount(string userID, string bankAccountNumber)
        {
            _userID = userID;
            _bankAccountNumber = bankAccountNumber;
        }
        public string UserID { get => _userID; set => _userID = value; }
        public string BankAccountNumber { get => _bankAccountNumber; set => _bankAccountNumber = value;
        
        }
    }
}
