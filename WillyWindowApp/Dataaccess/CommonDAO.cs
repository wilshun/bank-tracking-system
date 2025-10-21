using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dataaccess
{
    public class CommonDAO
    {
        public const string ConnectionString = "Data Source=localhost\\SQLEXPRESS;Database=master;Trusted_Connection=True;";

        public void close(SqlConnection sqlConnection)
        {
            if (sqlConnection == null)
            {
                return;
            }

            try
            {
                sqlConnection.Close();
                sqlConnection.Dispose();
            }
            catch (Exception ex)
            {

            }
        }

        public void close(SqlDataReader reader)
        {
            if (reader == null)
            {
                return;
            }

            try
            {
                reader.Close();
                reader.Dispose();
            }
            catch (Exception ex)
            {

            }
        }


    }

    
}
