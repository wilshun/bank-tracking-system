using Common;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Dataaccess
{
    public class EmployeeDAO : CommonDAO
    {
        public bool addEmployee(Employee employee)
        {
            //Create and run insert new records undere transaction
            SqlTransaction dbTransaction = null;
            SqlConnection sqlConnection = null;
            SqlCommand sqlCommandEmployee = null;
            SqlCommand sqlCommandUserAdmin = null;


            
            bool flag = false;

            try
            {
                    sqlConnection = new SqlConnection(ConnectionString);

                    sqlConnection.Open();
                    
                    dbTransaction = sqlConnection.BeginTransaction();



                //insert new employee


                sqlCommandEmployee = sqlConnection.CreateCommand();
                sqlCommandEmployee.Transaction = dbTransaction; 
                sqlCommandEmployee.CommandText = "insert into Employee(UserID,First_Name,Last_Name,Job_Title,Salary,Hire_date,Update_record)"
                        + " values(@UserID, @First_Name, @Last_Name, @Job_Title, @Salary, @Hire_date, GETDATE())";

                sqlCommandEmployee.CommandType = CommandType.Text;

                SqlParameter param1 = new SqlParameter("@UserID", employee.UserID);
                SqlParameter param2 = new SqlParameter("@First_Name", employee.FirstName);
                SqlParameter param3 = new SqlParameter("@Last_Name", employee.LastName);
                SqlParameter param4 = new SqlParameter("@Job_Title", employee.JobTitle);
                SqlParameter param5 = new SqlParameter("@Salary", employee.Salary);
                SqlParameter param6 = new SqlParameter("@Hire_Date", employee.HireDate);

                sqlCommandEmployee.Parameters.Add(param1);
                sqlCommandEmployee.Parameters.Add(param2);
                sqlCommandEmployee.Parameters.Add(param3);
                sqlCommandEmployee.Parameters.Add(param4);
                sqlCommandEmployee.Parameters.Add(param5);
                sqlCommandEmployee.Parameters.Add(param6);

                        int totalInsert = sqlCommandEmployee.ExecuteNonQuery();

                        if (totalInsert > 0)
                        {
                            flag = true;
                        }

                    //insert new admin user
                    if (employee.IsUserAdmin)
                    {
                        sqlCommandUserAdmin = sqlConnection.CreateCommand();
                        sqlCommandUserAdmin.Transaction = dbTransaction;
                        sqlCommandUserAdmin.CommandText = "insert into User_auth(UserID,Password) values(@UserID, @Password)";
                        sqlCommandUserAdmin.CommandType = CommandType.Text;

                        SqlParameter param01 = new SqlParameter("@UserID", employee.UserID);
                        SqlParameter param02 = new SqlParameter("@Password", employee.Password);

                        sqlCommandUserAdmin.Parameters.Add(param01);
                        sqlCommandUserAdmin.Parameters.Add(param02);

                        totalInsert = sqlCommandUserAdmin.ExecuteNonQuery();

                        if (totalInsert > 0)
                        {
                          flag = true;
                        }
                        else
                        {
                          flag = false;
                        }
                        
                    }

                    //insert succesfully, commit transaction
                    dbTransaction.Commit();
              
                
            }
            catch(Exception ex) 
            {
                //fail to insert record, rollback transaction
                if (dbTransaction != null)
                {
                    dbTransaction.Rollback();
                }
                flag = false;
            }
            finally
            {
                //close connection
                if (sqlConnection != null)
                {
                    sqlConnection.Close();
                    sqlConnection.Dispose();
                }
            }
            return flag;
        }

        public bool delEmployee(Employee employee)
        {
            bool flag = false;
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
                {
                    sqlConnection.Open();
                    SqlCommand sqlCommand = sqlConnection.CreateCommand();

                    sqlCommand.CommandText = "delete from Employee where UserID = @UserID; delete from User_auth where UserID = @UserID";
                    sqlCommand.CommandType = CommandType.Text;
                    SqlParameter param1 = new SqlParameter("@UserID", employee.UserID);
                    sqlCommand.Parameters.Add (param1);


     


                    int totalInsert = sqlCommand.ExecuteNonQuery();

                    if (totalInsert > 0)
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                    }
         

                }

            }
            catch (Exception ex)
            {
                flag = false;
            }
            return flag;
        }

        public bool modifyEmployee(Employee employee)
        {
            bool flag = false;
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
                {
                    sqlConnection.Open();
                    SqlCommand sqlCommand = sqlConnection.CreateCommand();

                    sqlCommand.CommandText = "update Employee set First_Name = @First_Name, Last_name = @Last_Name, Job_Title = @Job_Title, Salary = @Salary, Hire_date = @Hire_Date where UserID = @UserID";
                    sqlCommand.CommandType = CommandType.Text;


                    SqlParameter param1 = new SqlParameter("@UserID", employee.UserID);
                    SqlParameter param2 = new SqlParameter("@First_Name", employee.FirstName);
                    SqlParameter param3 = new SqlParameter("@Last_Name", employee.LastName);
                    SqlParameter param4 = new SqlParameter("@Job_Title", employee.JobTitle);
                    SqlParameter param5 = new SqlParameter("@Salary", employee.Salary);
                    SqlParameter param6 = new SqlParameter("@Hire_Date", employee.HireDate);

                    sqlCommand.Parameters.Add(param1);
                    sqlCommand.Parameters.Add(param2);
                    sqlCommand.Parameters.Add(param3);
                    sqlCommand.Parameters.Add(param4);
                    sqlCommand.Parameters.Add(param5);
                    sqlCommand.Parameters.Add(param6);

                    int totalInsert = sqlCommand.ExecuteNonQuery();

                    if (totalInsert > 0)
                    {
                        flag = true;
                    }


                }
            }
            catch (Exception ex)
            {
                flag = false;
            }


            return flag; 

        }

        public bool getEmployee(Employee employee)
        {
            bool flag = false;
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
                {
                    sqlConnection.Open();
                    SqlCommand sqlCommand = sqlConnection.CreateCommand();

                    sqlCommand.CommandText = "select * from Employee where UserID = @UserID";
                    sqlCommand.CommandType = CommandType.Text;

                    SqlParameter param1 = new SqlParameter("@UserID", employee.UserID);
                    sqlCommand.Parameters.Add(param1);

                    SqlDataReader reader = sqlCommand.ExecuteReader();

                    while (reader.Read())
                    {
                        employee.FirstName = reader["First_Name"].ToString().Trim();
                        employee.LastName = reader["Last_Name"].ToString().Trim();
                        employee.JobTitle = reader["Job_Title"].ToString().Trim();
                        employee.Salary = Int32.Parse(reader["Salary"].ToString().Trim());
                        employee.HireDate = Convert.ToDateTime(reader["Hire_date"].ToString().Trim());
                        flag = true;


                    }

                }
            }
            catch(Exception ex)
            {
                flag = false;
            }   
            return flag;
           
        }
    }
}
