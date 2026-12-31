using Bank_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Bank__Bussiness
{
    public class clsUser
    {
        public enum enMode { AddNew = 0, Update = 1 };

        public enMode Mode = enMode.AddNew;

        public int UserID { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public int PhoneNumber { get; set; }
        public string Password { get; set; }
        public bool ShowClientInfo { get; set; }
        public bool AddClient { get; set; }
        public bool UpdateClient { get; set; }
        public bool DeleteClient { get; set; }
        public bool FindClient { get; set; }
        public bool Transaction { get; set; }
        public bool ManageUsers { get; set; }
        public bool LoginRegister { get; set; }


        public clsUser()
        {
            this.UserID = -1;
            this.UserName = "";
            this.FullName = "";
            this.PhoneNumber = 0;
            this.Password = "";
            this.ShowClientInfo = false;
            this.AddClient =  false;
            this.UpdateClient = false;
            this.DeleteClient = false;
            this.FindClient = false;
            this.Transaction = false;
            this.ManageUsers = false;
            this.LoginRegister = false;

            Mode = enMode.AddNew;
        }

        private clsUser(int userID, string userName, string fullName, int phoneNumber, string password, bool showClientInfo, 
            bool addClient, bool updateClient, bool deleteClient, bool findClient, bool transaction, bool manageUsers,
            bool loginRegister)
        {
            this.UserID = userID;
            this.UserName = userName;
            this.FullName = fullName;
            this.PhoneNumber = phoneNumber;
            this.Password = password;
            this.ShowClientInfo = showClientInfo;
            this.AddClient = addClient;
            this.UpdateClient = updateClient;
            this.DeleteClient = deleteClient;
            this.FindClient = findClient;
            this.Transaction = transaction;
            this.ManageUsers = manageUsers;
            this.LoginRegister = loginRegister;

            Mode = enMode.Update;

        }

        private bool _AddNewUser()
        {
            this.UserID = clsUserData.AddNewUser(this.UserName, this.FullName, this.PhoneNumber, this.Password,
                                     this.ShowClientInfo, this.AddClient, this.UpdateClient, this.DeleteClient,
                                     this.FindClient, this.Transaction, this.ManageUsers, this.LoginRegister);

            return (this.UserID != -1);
        }

        private bool _UpdateUser()
        {
            return clsUserData.UpdateUser(this.UserID, this.UserName, this.FullName, this.PhoneNumber, this.Password,
                                     this.ShowClientInfo, this.AddClient, this.UpdateClient, this.DeleteClient,
                                     this.FindClient, this.Transaction, this.ManageUsers, this.LoginRegister);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateUser();

                default:
                    return false;
            }
        }

        public static DataTable GetAllUser()
        {
            return clsUserData.GetAllUsers();
        }

        public static bool DeleteUser(int UserID)
        {
            return clsUserData.DeleteUser(UserID);
        }

        public static clsUser Find(int UserID)
        {
            string UserName = "", FullName = "", Password = "";
            int PhoneNumber = 0;
            bool ShowClientInfo = false, AddClient = false, UpdateClient = false, DeleteClient = false,
                 FindClient = false, Transaction = false, ManageUsers = false, LoginRegister = false;

            bool IsFound = clsUserData.GetUserInfoByID(UserID, ref UserName, ref FullName, ref PhoneNumber,
                                                       ref Password, ref ShowClientInfo, ref AddClient,
                                                       ref UpdateClient, ref DeleteClient, ref FindClient,
                                                       ref Transaction, ref ManageUsers, ref LoginRegister);

            if (IsFound)
            {
                // Return a new clsUser object with the retrieved data
                return new clsUser(UserID, UserName, FullName, PhoneNumber, Password, ShowClientInfo,
                                   AddClient, UpdateClient, DeleteClient, FindClient, Transaction,
                                   ManageUsers, LoginRegister);
            }
            else
            {
                return null;
            }
        }

        public static bool IsUserExistByUserNameandPassword(string UserName, string Password)
        {
            return clsUserData.IsUserExistByUserNameandPassword(UserName, Password);
        }

        public static clsUser Find(string UserName)
        {
            string FullName = "", Password = "";
            int PhoneNumber = 0, UserID = 0;
            bool ShowClientInfo = false, AddClient = false, UpdateClient = false, DeleteClient = false,
                 FindClient = false, Transaction = false, ManageUsers = false, LoginRegister = false;

            bool IsFound = clsUserData.GetUserInfoByUserName(UserName, ref UserID, ref FullName, ref PhoneNumber, ref Password,
                            ref ShowClientInfo, ref AddClient, ref UpdateClient, ref DeleteClient,
                            ref FindClient, ref Transaction, ref ManageUsers, ref LoginRegister);

            if (IsFound)
            {
                // Return a new clsUser object with the retrieved data
                return new clsUser(UserID, UserName, FullName, PhoneNumber, Password, ShowClientInfo,
                                   AddClient, UpdateClient, DeleteClient, FindClient, Transaction,
                                   ManageUsers, LoginRegister);
            }
            else
            {
                return null;
            }
        }
    }
}
