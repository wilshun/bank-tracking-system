using Common;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dataaccess
{
    public class BankDAO : CommonDAO
    {
        public Collection<BankAccount> getBankAccountList(string userID)
        {
            Collection<BankAccount> bankAccountList = new Collection<BankAccount>();

            try
            {
                //string connectionString = "Data Source=localhost\\SQLEXPRESS;Database=master;Trusted_Connection=True;";
                using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
                {
                    sqlConnection.Open();
                    using (SqlCommand sqlCommand = sqlConnection.CreateCommand())
                    {
                        sqlCommand.CommandText = "select * from dbo.Bank_account where UserID = @userID";
                        sqlCommand.CommandType = CommandType.Text;

                        SqlParameter parameter1 = new SqlParameter("@userID", userID);
                        sqlCommand.Parameters.Add(parameter1);
                        SqlDataReader reader = sqlCommand.ExecuteReader();

                        BankAccount bankAccount = null;
                        while (reader.Read())
                        {
                            bankAccount = new BankAccount();
                            bankAccount.UserID = reader["UserID"].ToString().Trim();
                            bankAccount.BankAccountNumber = reader["Account_number"].ToString().Trim();

                            bankAccountList.Add(bankAccount);

                        }
                    }
                    sqlConnection.Close();
                }

            }
            catch (Exception ex)
            {
                bankAccountList = null;
            }

            return bankAccountList;
        }
        public Collection<string> getBankAccountUserIDList()
        {
            Collection<string> bankAccountUserIDList = new Collection<string>();

            try
            {
                //string connectionString = "Data Source=localhost\\SQLEXPRESS;Database=master;Trusted_Connection=True;";
                using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
                {
                    sqlConnection.Open();
                    using (SqlCommand sqlCommand = sqlConnection.CreateCommand())
                    {
                        sqlCommand.CommandText = "select UserID from dbo.User_auth";
                        sqlCommand.CommandType = CommandType.Text;

                        SqlDataReader reader = sqlCommand.ExecuteReader();

                        while (reader.Read())
                        {
                           bankAccountUserIDList.Add(reader["UserID"].ToString().Trim());
                        }
                    }
                    sqlConnection.Close();
                }

            }
            catch (Exception ex)
            {
                bankAccountUserIDList = null;
            }

            return bankAccountUserIDList;
        }

        public int addBankTransaction(BankAccountTransaction bankAccountTransaction)
        {
            int returnValue = 0;
            bankAccountTransaction.TrasactionID = getTransactionID(bankAccountTransaction);

            if (bankAccountTransaction.TrasactionID == -1)
            {
                //error getting transactionID
                return returnValue;
            }


            SqlConnection sqlConnection = new SqlConnection(ConnectionString);
            try
            {
                sqlConnection = new SqlConnection(ConnectionString);
                sqlConnection.Open();

                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "insert into Bank_tracking(UserID,Date,Description,Debits,Credit,TranscationID,Name,Curr_prev,Status,Account_number)" +
                                           "values(@UserID,@Date,@Description,@Debits,@Credit,@TranscationID,@Name,@Curr_prev,@Status,@Account_number)";
                sqlCommand.CommandType = CommandType.Text;

                SqlParameter param = new SqlParameter("@UserID", bankAccountTransaction.UserID);
                sqlCommand.Parameters.Add(param);

                param = new SqlParameter("@Date", bankAccountTransaction.TransactionDate);
                param.SqlDbType = SqlDbType.DateTime;
                sqlCommand.Parameters.Add(param);


                param = new SqlParameter("@Description", bankAccountTransaction.Description);
                sqlCommand.Parameters.Add(param);

                param = new SqlParameter("@Debits", bankAccountTransaction.Debits);
                param.SqlDbType = SqlDbType.Decimal;
                sqlCommand.Parameters.Add(param);

                param = new SqlParameter("@Credit", bankAccountTransaction.Credit);
                param.SqlDbType = SqlDbType.Decimal;
                sqlCommand.Parameters.Add(param);


                param = new SqlParameter("@TranscationID", bankAccountTransaction.TrasactionID);
                param.SqlDbType = SqlDbType.Int;
                sqlCommand.Parameters.Add(param);

                param = new SqlParameter("@Name", bankAccountTransaction.Name);
                sqlCommand.Parameters.Add(param);
                param = new SqlParameter("@Curr_prev", bankAccountTransaction.Curr_prev);
                sqlCommand.Parameters.Add(param);
                param = new SqlParameter("@Status", bankAccountTransaction.Status);
                sqlCommand.Parameters.Add(param);
                param = new SqlParameter("@Account_number", bankAccountTransaction.BankAccountNumber);
                sqlCommand.Parameters.Add(param);

                returnValue = sqlCommand.ExecuteNonQuery();



            }
            catch (Exception ex)
            {

                returnValue = -1;
            }
            finally
            {
                this.close(sqlConnection);
            }

            return returnValue;
        }
        public int addBankAccount(BankAccount bankAccount)
        {
            int returnValue = 0;


            SqlConnection sqlConnection = new SqlConnection(ConnectionString);
            try
            {
                sqlConnection = new SqlConnection(ConnectionString);
                sqlConnection.Open();

                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "insert into Bank_Account(UserID,Account_number) values(@UserID,@Account_number)";
                sqlCommand.CommandType = CommandType.Text;

                SqlParameter param = new SqlParameter("@UserID", bankAccount.UserID);
                sqlCommand.Parameters.Add(param);

                param = new SqlParameter("@Account_number", bankAccount.BankAccountNumber);
                sqlCommand.Parameters.Add(param);


             

                returnValue = sqlCommand.ExecuteNonQuery();



            }
            catch (Exception ex)
            {

                returnValue = -1;
            }
            finally
            {
                this.close(sqlConnection);
            }

            return returnValue;
        }

        private int getTransactionID(BankAccountTransaction bankAccountTransaction)
        {
            int maxTransactionID = -1;
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
                {
                    sqlConnection.Open();
                    SqlCommand sqlCommand = sqlConnection.CreateCommand();

                    sqlCommand.CommandText = "select max(TranscationID) as MaxTranscationID from dbo.Bank_tracking where UserID = @UserID and Account_number = @Account_number";
                    sqlCommand.CommandType = CommandType.Text;

                    SqlParameter param = new SqlParameter("@UserID", bankAccountTransaction.UserID);
                    sqlCommand.Parameters.Add(param);

                    param = new SqlParameter("@Account_number", bankAccountTransaction.BankAccountNumber);
                    sqlCommand.Parameters.Add(param);

                    SqlDataReader reader = sqlCommand.ExecuteReader();
                    if (reader.Read())
                    {
                        String maxValue = reader["MaxTranscationID"].ToString();
                        if (!string.IsNullOrEmpty(maxValue))
                        {
                            maxTransactionID = Int32.Parse(maxValue);
                        }
                        else
                        {
                            //first time, no record in bank tracking
                            maxTransactionID = 0;

                        }
                    }

                    maxTransactionID = maxTransactionID + 1;
                }
            }
            catch (Exception ex)
            {
                maxTransactionID = -1;
            }

            return maxTransactionID;



        }

        public void getBankTransactionList2(BankDto bankDto)
        {
            bankDto.TransactionList = new Collection<BankAccountTransaction>();

            SqlConnection sqlConnection = null;
            string sql;

            //create dynamic sql statement
            sql = "select * from Bank_tracking where UserID = @UserID and Account_number = @Account_Number ";

            if(bankDto.Status != "*")
            {
                sql = sql + "and (Status = @Status) ";
            }
            sql = sql + "order by Date asc, TranscationID asc";



            try
            {
                sqlConnection = new SqlConnection(ConnectionString);
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                //sqlCommand.CommandText = "select * from Bank_tracking where UserID = @UserID and Account_number = @Account_Number " +
                //                         "order by Date asc, TranscationID asc";

                sqlCommand.CommandText = sql;
                sqlCommand.CommandType = CommandType.Text;


                SqlParameter param = new SqlParameter("@UserID", bankDto.UserID);
                sqlCommand.Parameters.Add(param);

                param = new SqlParameter("@Account_number", bankDto.AccountNumber);
                sqlCommand.Parameters.Add(param);

                if (bankDto.Status != "*")
                {
                    param = new SqlParameter("@Status", bankDto.Status);
                    sqlCommand.Parameters.Add(param);
                }


                SqlDataReader reader = sqlCommand.ExecuteReader();
                BankAccountTransaction accountTransaction = null;
                while (reader.Read())
                {

                    //create new bank account transaction object for each row return
                    accountTransaction = new BankAccountTransaction();
                    accountTransaction.BankAccountNumber = bankDto.AccountNumber;
                    accountTransaction.UserID = bankDto.UserID;
                    accountTransaction.Credit = Double.Parse(reader["Credit"].ToString());
                    accountTransaction.Debits = Double.Parse(reader["Debits"].ToString());
                    accountTransaction.TrasactionID = Int32.Parse(reader["TranscationID"].ToString());
                    accountTransaction.TransactionDate = Convert.ToDateTime(reader["Date"].ToString().Trim());
                    accountTransaction.Curr_prev = reader["Curr_prev"].ToString();
                    accountTransaction.Status = reader["Status"].ToString();
                    accountTransaction.Description = reader["Description"].ToString();
                    accountTransaction.Name = reader["Name"].ToString();
                    accountTransaction.DbStatus = accountTransaction.Status;

                    //add the transaction objct into the collection
                    bankDto.TransactionList.Add(accountTransaction);

                    bankDto.TotalCredit += accountTransaction.Credit;
                    bankDto.TotalDebit += accountTransaction.Debits;



                }
                this.close(reader);




            }
            catch (Exception ex)
            {
                bankDto.TransactionList = null;
            }
            finally
            {
                this.close(sqlConnection);
            }

        }

        public int deleteBankTransaction(BankAccountTransaction bankAccountTransaction)
        {
            int totalDelete = 0;
            SqlConnection sqlConnection = null;



            try
            {
                sqlConnection = new SqlConnection(ConnectionString);
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "delete from Bank_tracking where UserID = @UserID and Account_number = @Account_Number and TranscationID = @TranscationID";
                sqlCommand.CommandType = CommandType.Text;


                SqlParameter param = new SqlParameter("@UserID", bankAccountTransaction.UserID);
                sqlCommand.Parameters.Add(param);

                param = new SqlParameter("@Account_number", bankAccountTransaction.BankAccountNumber);
                sqlCommand.Parameters.Add(param);

                param = new SqlParameter("@TranscationID", bankAccountTransaction.TrasactionID);
                param.SqlDbType = SqlDbType.Int;
                sqlCommand.Parameters.Add(param);

                totalDelete = sqlCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                totalDelete = -1;
            }
            finally
            {
                this.close(sqlConnection);
            }


            return totalDelete;
        }

        public int updateBankTransaction(Collection<BankAccountTransaction> modifiedtransactionList)
        {
            int totalUpdated = 0;
            int singleUpdate; 

            for(int i = 0; i < modifiedtransactionList.Count; i++)
            {
                singleUpdate = updateBankTransaction(modifiedtransactionList[i]);
                totalUpdated += singleUpdate;
            }

            return totalUpdated;
            


        }
        public int updateBankTransaction(BankAccountTransaction bankAccountTransaction)
        {
            int totalUpdate = 0;
            SqlConnection sqlConnection = null;



            try
            {
                sqlConnection = new SqlConnection(ConnectionString);
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();

                sqlCommand.CommandText = "update Bank_tracking set Status = @Status where UserID = @UserID and Account_number = @Account_number and TranscationID = @TransactionID";
                sqlCommand.CommandType = CommandType.Text;


                SqlParameter param = new SqlParameter("@UserID", bankAccountTransaction.UserID);
                sqlCommand.Parameters.Add(param);

                param = new SqlParameter("@Account_number", bankAccountTransaction.BankAccountNumber);
                sqlCommand.Parameters.Add(param);

                param = new SqlParameter("@TransactionID", bankAccountTransaction.TrasactionID);
                param.SqlDbType = SqlDbType.Int;
                sqlCommand.Parameters.Add(param);

                param = new SqlParameter("@Status", bankAccountTransaction.Status);
                sqlCommand.Parameters.Add(param);

                totalUpdate = sqlCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                totalUpdate = 0;
            }
            finally
            {
                this.close(sqlConnection);
            }

            return totalUpdate;
        }



    } 
    }



 