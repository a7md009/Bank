using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_DataAccess
{
    public class clsUserData
    {
        public static DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "select * from [User] order by UserID";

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

        public static int AddNewUser(string UserName, string FullName, int PhoneNumber, string Password,
                              bool ShowClientInfo, bool AddClient, bool UpdateClient, bool DeleteClient,
                              bool FindClient, bool Transaction, bool ManageUsers, bool LoginRegister)
        {
            // This function will return the new user ID if succeeded, and -1 if not.
            int UserID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"INSERT INTO [User]
                    (
                        [UserName],
                        [FullName],
                        [PhoneNumber],
                        [Password],
                        [ShowClientInfo],
                        [AddClient],
                        [UpdateClient],
                        [DeleteClient],
                        [FindClient],
                        [Transaction],
                        [Manage Users],
                        [LoginRegister]
                    )
                    VALUES
                    (
                        @UserName,
                        @FullName,
                        @PhoneNumber,
                        @Password,
                        @ShowClientInfo,
                        @AddClient,
                        @UpdateClient,
                        @DeleteClient,
                        @FindClient,
                        @Transaction,
                        @ManageUsers,
                        @LoginRegister
                    );
                    SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@FullName", FullName);
            command.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@ShowClientInfo", ShowClientInfo);
            command.Parameters.AddWithValue("@AddClient", AddClient);
            command.Parameters.AddWithValue("@UpdateClient", UpdateClient);
            command.Parameters.AddWithValue("@DeleteClient", DeleteClient);
            command.Parameters.AddWithValue("@FindClient", FindClient);
            command.Parameters.AddWithValue("@Transaction", Transaction);
            command.Parameters.AddWithValue("@ManageUsers", ManageUsers);
            command.Parameters.AddWithValue("@LoginRegister", LoginRegister);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    UserID = insertedID;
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

            return UserID;
        }

        public static bool UpdateUser(int UserID, string UserName, string FullName, int PhoneNumber, string Password,
                              bool ShowClientInfo, bool AddClient, bool UpdateClient, bool DeleteClient,
                              bool FindClient, bool Transaction, bool ManageUsers, bool LoginRegister)
        {
            int rowsaffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"UPDATE [dbo].[User]
                            SET
                            [UserName] = @UserName,
                            [FullName] = @FullName,
                            [PhoneNumber] = @PhoneNumber,
                            [Password] = @Password,
                            [ShowClientInfo] = @ShowClientInfo,
                            [AddClient] = @AddClient,
                            [UpdateClient] = @UpdateClient,
                            [DeleteClient] = @DeleteClient,
                            [FindClient] = @FindClient,
                            [Transaction] = @Transaction,
                            [Manage Users] = @ManageUsers,
                            [LoginRegister] = @LoginRegister
                            WHERE 
                            [UserID] = @UserID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@FullName", FullName);
            command.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@ShowClientInfo", ShowClientInfo);
            command.Parameters.AddWithValue("@AddClient", AddClient);
            command.Parameters.AddWithValue("@UpdateClient", UpdateClient);
            command.Parameters.AddWithValue("@DeleteClient", DeleteClient);
            command.Parameters.AddWithValue("@FindClient", FindClient);
            command.Parameters.AddWithValue("@Transaction", Transaction);
            command.Parameters.AddWithValue("@ManageUsers", ManageUsers);
            command.Parameters.AddWithValue("@LoginRegister", LoginRegister);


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

        public static bool DeleteUser(int UserID)
        {
            int rowsaffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"DELETE FROM [User]
                      WHERE UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);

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
        public static bool GetUserInfoByID(int UserID, ref string UserName, ref string FullName, ref int PhoneNumber, ref string Password,
                             ref bool ShowClientInfo, ref bool AddClient, ref bool UpdateClient, ref bool DeleteClient,
                             ref bool FindClient, ref bool Transaction, ref bool ManageUsers, ref bool LoginRegister)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "select * from [User] where UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found 

                    isFound = true;

                    UserName = reader["UserName"].ToString();
                    FullName = reader["FullName"].ToString();
                    PhoneNumber = Convert.ToInt32(reader["PhoneNumber"]);
                    Password = reader["Password"].ToString();
                    ShowClientInfo = Convert.ToBoolean(reader["ShowClientInfo"]);
                    AddClient = Convert.ToBoolean(reader["AddClient"]);
                    UpdateClient = Convert.ToBoolean(reader["UpdateClient"]);
                    DeleteClient = Convert.ToBoolean(reader["DeleteClient"]);
                    FindClient = Convert.ToBoolean(reader["FindClient"]);
                    Transaction = Convert.ToBoolean(reader["Transaction"]);
                    ManageUsers = Convert.ToBoolean(reader["Manage Users"]);
                    LoginRegister = Convert.ToBoolean(reader["LoginRegister"]);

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

        public static bool IsUserExistByUserNameandPassword(string UserName,string Password)
        {
            bool IsExist = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = @"select IsExist = 1 from [User] where UserName = @UserName and Password = @Password";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);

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

        public static bool GetUserInfoByUserName(string UserName, ref int UserID, ref string FullName, ref int PhoneNumber, ref string Password,
                            ref bool ShowClientInfo, ref bool AddClient, ref bool UpdateClient, ref bool DeleteClient,
                            ref bool FindClient, ref bool Transaction, ref bool ManageUsers, ref bool LoginRegister)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "select * from [User] where UserName = @UserName";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserName", UserName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found 

                    isFound = true;

                    UserID = Convert.ToInt32(reader["UserID"]);
                    FullName = reader["FullName"].ToString();
                    PhoneNumber = Convert.ToInt32(reader["PhoneNumber"]);
                    Password = reader["Password"].ToString();
                    ShowClientInfo = Convert.ToBoolean(reader["ShowClientInfo"]);
                    AddClient = Convert.ToBoolean(reader["AddClient"]);
                    UpdateClient = Convert.ToBoolean(reader["UpdateClient"]);
                    DeleteClient = Convert.ToBoolean(reader["DeleteClient"]);
                    FindClient = Convert.ToBoolean(reader["FindClient"]);
                    Transaction = Convert.ToBoolean(reader["Transaction"]);
                    ManageUsers = Convert.ToBoolean(reader["Manage Users"]);
                    LoginRegister = Convert.ToBoolean(reader["LoginRegister"]);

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
    }
}
