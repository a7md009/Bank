using Bank_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank__Bussiness
{
    public class clsCurrencyExchange
    {
        public static DataTable GetAllCurrencyExchange()
        {
            return clsCurrencyExchangeData.GetAllCurrencyExchange();
        }
    }
}
