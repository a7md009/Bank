using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace Bank_DataAccess
{
    public class clsLoginRegisterData
    {
        public static DataTable GetAllLoginRegister()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "select * from LoginRegistery";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static int AddNewLoginRegister(DateTime LoginDate, string UserName, string Password)
        {
            //this function will return the new task id if succeeded and -1 if not.
            int LoginRegister = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);


            string query = @"INSERT INTO [LoginRegistery]
                               (
                        	    LoginDate
                               ,UserName
                               ,Password 
                        	   )
                         VALUES
                               (
                        	    @LoginDate
                               ,@UserName
                               ,@Password
                        	   );
                           SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LoginDate", LoginDate);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    LoginRegister = insertedID;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return LoginRegister;
        }
    }
}
