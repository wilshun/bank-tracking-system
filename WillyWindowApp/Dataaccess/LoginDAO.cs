using Dataaccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WillyWindowApp.Dataaccess
{
    
        public class LoginDAO() : CommonDAO
        {
            public static bool validateLogin(string userId, string password)
            {
                Boolean validLogin = false;
                try
                {
                //string connectionString = "Data Source=localhost\\SQLEXPRESS;Database=master;Trusted_Connection=True;";
                using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
                {
                    sqlConnection.Open();
                    using (SqlCommand sqlCommand = sqlConnection.CreateCommand())
                    {
                        sqlCommand.CommandText = "select * from dbo.user_auth where UserID = @userID and password = @password";
                        sqlCommand.CommandType = CommandType.Text;

                        SqlParameter parameter1 = new SqlParameter("@userID", userId);
                        SqlParameter parameter2 = new SqlParameter("@password", password);
                        sqlCommand.Parameters.Add(parameter1);
                        sqlCommand.Parameters.Add(parameter2);
                        SqlDataReader reader = sqlCommand.ExecuteReader();
                        while(reader.Read())
                        {
                                string dbUserID = reader["UserID"].ToString();
                                string dbPassword = reader["Password"].ToString();
                                if (userId == dbUserID)
                                {
                                    validLogin = true;
                                }
                

                        }
                    }
                    sqlConnection.Close();
                } 

                }
                catch (Exception ex)
                {
                validLogin = false;
                }
            

                return validLogin;
            }
        }
}
