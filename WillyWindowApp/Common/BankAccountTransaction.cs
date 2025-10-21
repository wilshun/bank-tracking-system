using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class BankAccountTransaction : BankAccount
    {
        /*
         *  private string _userid /use userid
         *  private stirng _bankaccount /user bank account number value from dropdown
         */ 
        private DateTime _transactionDate; // use  GETDATE()
        private string _description; //use description value on screen
        private double _debits; // use amount of debit is check, otherwise use O
        private double _credit; //use amount of credit is check , otherwise use O 
        private int _trasactionID; //_transactionid = '1'
        private string _name; //name = userid
        private string _curr_prev; //_curr prev = "C"
        private string _status; //statis = 'A'
        private string _dbStatus;

        public DateTime TransactionDate { get => _transactionDate; set => _transactionDate = value; }
        public string Description { get => _description; set => _description = value; }
        public double Debits { get => _debits; set => _debits = value; }
        public double Credit { get => _credit; set => _credit = value; }
        public int TrasactionID { get => _trasactionID; set => _trasactionID = value; }
        public string Name { get => _name; set => _name = value; }
        public string Curr_prev { get => _curr_prev; set => _curr_prev = value; }
        public string Status { get => _status; set => _status = value; }
        public string DbStatus { get => _dbStatus; set => _dbStatus = value; }
    }

}
