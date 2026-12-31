using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_DataAccess
{
    public class clsTransferData
    {
        public static DataTable GetAllTransferLogList()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "Select * from [Transfer]";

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

        public static int AddNewTransfer(DateTime date,int sourceAccount,int destinationAccount,decimal amount,decimal sourceBalance,
                                              decimal destinationBalance)
        {
            //this function will return the new task id if succeeded and -1 if not.
            int TransferID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);


            string query = @"INSERT INTO [Transfer]
                                (
                         	    [Date]
                                ,[SourceAccount]
                                ,[DestinationAccount]
                                ,[Amount]
                                ,[SourceBalance]
                                ,[DestinationBalance]
                         	   )
                          VALUES
                                (
                         	    @Date
                                ,@SourceAccount
                                ,@DestinationAccount
                                ,@Amount
                                ,@SourceBalance
                                ,@DestinationBalance
                         	   );
                           SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Date", date);
            command.Parameters.AddWithValue("@SourceAccount", sourceAccount);
            command.Parameters.AddWithValue("@DestinationAccount", destinationAccount);
            command.Parameters.AddWithValue("@Amount", amount);
            command.Parameters.AddWithValue("@SourceBalance", sourceBalance);
            command.Parameters.AddWithValue("@DestinationBalance", destinationBalance);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    TransferID = insertedID;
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

            return TransferID;
        }

    }
}
