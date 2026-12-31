using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Policy;
using System.Net;

namespace Bank_DataAccess
{
    public class clsClientData
    {
        public static DataTable GetAllClients()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "select * from [Client] Order by ClientID";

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

        public static int AddNewClients(string FirstName, string Lastname, decimal Balance, string PinCode,
                               string Email, string AcountNumber, int Phone, string Address)
        {
            //this function will return the new task id if succeeded and -1 if not.
            int ClientID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);


            string query = @"INSERT INTO [Client]
                                       (
                                	    [FirstName]
                                       ,[Lastname]
                                       ,[Balance]
                                       ,[PinCode]
                                       ,[Email]
                                       ,[AcountNumber]
                                       ,[Phone]
                                       ,[Address]
                                	   )
                                 VALUES
                                       (
                                	    @FirstName
                                       ,@Lastname
                                       ,@Balance
                                       ,@PinCode
                                       ,@Email
                                       ,@AcountNumber
                                       ,@Phone
                                       ,@Address
                                	   );
                          SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@Lastname", Lastname);
            command.Parameters.AddWithValue("@Balance", Balance);
            command.Parameters.AddWithValue("@PinCode", PinCode);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@AcountNumber", AcountNumber);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Address", Address);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    ClientID = insertedID;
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

            return ClientID;
        }

        public static bool UpdateClients(int ClientID, string FirstName, string Lastname, decimal Balance, string PinCode,
                               string Email, string AcountNumber, int Phone, string Address)
        {
            int rowsaffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"UPDATE [Client]
                          SET [FirstName] = @FirstName
                             ,[Lastname] = @Lastname
                             ,[Balance] = @Balance
                             ,[PinCode] = @PinCode
                             ,[Email] = @Email
                             ,[AcountNumber] = @AcountNumber
                             ,[Phone] = @Phone
                             ,[Address] = @Address
                          WHERE ClientID = @ClientID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ClientID", ClientID);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@Lastname", Lastname);
            command.Parameters.AddWithValue("@Balance", Balance);
            command.Parameters.AddWithValue("@PinCode", PinCode);
            command.Parameters.AddWithValue("@Email", Email);
            command.Parameters.AddWithValue("@AcountNumber", AcountNumber);
            command.Parameters.AddWithValue("@Phone", Phone);
            command.Parameters.AddWithValue("@Address", Address);

            try
            {
                connection.Open();
                rowsaffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return (rowsaffected > 0);
        }

        public static bool DeleteClients(int ClientID)
        {
            int rowsaffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"DELETE FROM [Client]
                      WHERE ClientID = @ClientID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ClientID", ClientID);

            try
            {
                connection.Open();
                rowsaffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return (rowsaffected > 0);
        }
        public static bool GetClientsInfoByID(int ClientID, ref string FirstName, ref string Lastname, ref decimal Balance, ref string PinCode,
                              ref string Email, ref string AcountNumber, ref int Phone, ref string Address)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "select * from [Client] where ClientID = @ClientID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ClientID", ClientID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found 

                    isFound = true;

                    FirstName = reader["FirstName"].ToString();
                    Lastname = reader["Lastname"].ToString();
                    Balance = Convert.ToDecimal(reader["Balance"]);
                    PinCode = reader["PinCode"].ToString();
                    Email = reader["Email"].ToString();
                    AcountNumber = reader["AcountNumber"].ToString();
                    Phone = Convert.ToInt32(reader["Phone"]);
                    Address = reader["Address"].ToString();

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static bool IsAccountNumberExist(string AcountNumber)
        {
            bool IsExist = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"Select IsExist = 1 
                      From Client
                      where AcountNumber = @AcountNumber";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@AcountNumber", AcountNumber);

            try
            {
                connection.Open();
                object Result = command.ExecuteScalar();
                IsExist = (Result != null);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return IsExist;
        }

        public static bool UpdateClientBalance(int ClientID, decimal Balance)
        {
            int rowsaffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"UPDATE [Client]
                          SET [Balance] = @Balance
                          WHERE ClientID = @ClientID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ClientID", ClientID);
            command.Parameters.AddWithValue("@Balance", Balance);

            try
            {
                connection.Open();
                rowsaffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return (rowsaffected > 0);
        }

        public static DataTable GetAllClientsBalancies()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "SELECT        ClientID, FirstName, Lastname, AcountNumber, Balance\r\nFROM            Client";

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

        public static int GetTotalSumOfClientBalancies()
        {
            int total = 0;
            string query = "Select TotalSumOfBalancies = Sum(Balance) from Client";

            using (SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(query, connection);
                try
                {
                    connection.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        total = Convert.ToInt32(result);
                    }
                }
                catch (Exception ex)
                {
                    // ممكن تسجل الخطأ أو تعرضه حسب الحاجة
                    Console.WriteLine(ex.Message);
                }
            }

            return total;
        }
    }
}
