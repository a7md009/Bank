using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_DataAccess
{
    public class clsCurrencyExchangeData
    {
        public static DataTable GetAllCurrencyExchange()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSetting.ConnectionString);

            string query = "SELECT \r\n    ER.RateID,\r\n    FC.CurrencyCode AS FromCurrencyCode,\r\n    FC.CurrencyName AS FromCurrencyName,\r\n    TC.CurrencyCode AS ToCurrencyCode,\r\n    TC.CurrencyName AS ToCurrencyName,\r\n    ER.Rate,\r\n    ER.RateDate\r\nFROM \r\n    ExchangeRates ER\r\n    INNER JOIN Currencies FC ON ER.FromCurrencyID = FC.CurrencyID\r\n    INNER JOIN Currencies TC ON ER.ToCurrencyID = TC.CurrencyID\r\nORDER BY \r\n    ER.RateDate DESC;";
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
    }

}
