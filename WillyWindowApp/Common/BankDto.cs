using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class BankDto
    {
        private string _accountNumber;
        private string _userID;
        private string _status;

        private double _totalCredit;
        private double _totalDebit;
        

        public BankDto()
        {
            TotalCredit = 0.0;
            TotalDebit = 0.0;
        }



        private Collection<BankAccountTransaction> transactionList;

        public string AccountNumber { get => _accountNumber; set => _accountNumber = value; }
        public string UserID { get => _userID; set => _userID = value; }
        public string Status { get => _status; set => _status = value; }
        public Collection<BankAccountTransaction> TransactionList { get => transactionList; set => transactionList = value; }
        public double TotalCredit { get => _totalCredit; set => _totalCredit = value; }
        public double TotalDebit { get => _totalDebit; set => _totalDebit = value; }

        public double BankBalance
        {
            get
            {
                return _totalCredit - TotalDebit;
            }
        }

    }
}
