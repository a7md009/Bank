using Bank_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank__Bussiness
{
   public class clsClient
   {
       enum enMode { Update = 0, Add = 1 };

       enMode mode;
       public int CLIENTID { get; set; }
       public string FIRSTNAME { get; set; }
       public string LASTNAME { get; set; }
       public decimal BALANCE { get; set; }
       public string PINCODE { get; set; }
       public string EMAIL { get; set; }
       public string ACOUNTNUMBER { get; set; }
       public int PHONE { get; set; }
       public string ADDRESS { get; set; }

       public clsClient()
       {
           this.CLIENTID = default;
           this.FIRSTNAME = default;
           this.LASTNAME = default;
           this.BALANCE = default;
           this.PINCODE = default;
           this.EMAIL = default;
           this.ACOUNTNUMBER = default;
           this.PHONE = default;
           this.ADDRESS = default;

           mode = enMode.Add;
       }

       public clsClient(int ClientID, string FirstName, string Lastname, decimal Balance, string PinCode, string Email, string AcountNumber, int Phone, string Address)
       {
           this.CLIENTID = ClientID;
           this.FIRSTNAME = FirstName;
           this.LASTNAME = Lastname;
           this.BALANCE = Balance;
           this.PINCODE = PinCode;
           this.EMAIL = Email;
           this.ACOUNTNUMBER = AcountNumber;
           this.PHONE = Phone;
           this.ADDRESS = Address;

           mode = enMode.Update;
       }


       public bool Save()
       {
           switch (mode)
           {
               case enMode.Add:
                   if (AddNewClient())
                   {
                       this.mode = enMode.Update;
                       return true;
                   }
                   break;
               case enMode.Update:
                   return this.UpdateClient();
           }
           return false;
       }

       public bool AddNewClient()
       {
           this.CLIENTID = clsClientData.AddNewClients(this.FIRSTNAME, this.LASTNAME, this.BALANCE, this.PINCODE, this.EMAIL, this.ACOUNTNUMBER, this.PHONE, this.ADDRESS);

           return this.CLIENTID != -1;
       }

       public bool UpdateClient()
       {

           return clsClientData.UpdateClients(this.CLIENTID, this.FIRSTNAME, this.LASTNAME, this.BALANCE, this.PINCODE, this.EMAIL, this.ACOUNTNUMBER, this.PHONE, this.ADDRESS);
       }

       public bool DeleteClient()
       {
           return clsClientData.DeleteClients(this.CLIENTID);
       }

       public static clsClient GetInfoClientByClientID(int ClientID)
       {
           string FirstName = default;
           string Lastname = default;
           decimal Balance = default;
           string PinCode = default;
           string Email = default;
           string AcountNumber = default;
           int Phone = default;
           string Address = default;

           if (clsClientData.GetClientsInfoByID(ClientID, ref FirstName, ref Lastname, ref Balance, ref PinCode, ref Email, ref AcountNumber, ref Phone,
               ref Address))
           {
               return new clsClient(ClientID, FirstName, Lastname, Balance, PinCode, Email, AcountNumber, 
                   Phone, Address);
           }
           return null;
       }

        public static DataTable GetAllClient()
        {
            return clsClientData.GetAllClients();
        }

        public static bool DeleteClient(int ClientID)
        {
            return clsClientData.DeleteClients(ClientID);
        }

        public static bool IsAccountNumberExist(string AccountNumber)
        {
            return clsClientData.IsAccountNumberExist(AccountNumber);
        }

        public static bool UpdateClientBalance(int AccountID , decimal Balance)
        {
            return clsClientData.UpdateClientBalance(AccountID, Balance);
        }

        public static DataTable GetAllClientsBalancies()
        {
            return clsClientData.GetAllClientsBalancies();
        }

        public static int GetTotalSumOfClientBalancies()
        {
            return clsClientData.GetTotalSumOfClientBalancies();
        }
   }
}
