using Bank_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank__Bussiness
{
    public class clsLoginRegister
    {
      public int LoginID  {get; set;}
      public DateTime LoginDate {get; set;}
      public string UserName {get; set;}
      public string Password { get; set; }

        public clsLoginRegister()
        {
            this.LoginID = -1;
            this.LoginDate = DateTime.Now;
            this.UserName = "";
            this.Password = "";
        }

        private bool _AddLoginRegister()
        {
            this.LoginID = clsLoginRegisterData.AddNewLoginRegister(this.LoginDate, this.UserName, this.Password);

            return (this.LoginID != -1);
        }

        public bool Save()
        {
            if (_AddLoginRegister())
                return true;
            else
                return false;
        }

        public static DataTable GetAllLoginRegister()
        {
            return clsLoginRegisterData.GetAllLoginRegister();
        }


    }
}
