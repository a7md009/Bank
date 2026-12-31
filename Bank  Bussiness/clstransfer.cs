using Bank_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank__Bussiness
{
    public class clstransfer
    {
        public  int TransferID { get; set; }
        public DateTime date { get; set; }
        public int sourceAccount { get; set; }
        public int destinationAccount { get; set; }
        public decimal amount { get; set; }
        public decimal sourceBalance { get; set; }
        public decimal destinationBalance { get; set; }

        public clstransfer()
        {
            this.TransferID = -1;
            this.date = DateTime.Now;
            this.sourceAccount = 0;
            this.destinationAccount = 0;
            this.amount = 0;
            this.sourceBalance = 0;
            this.destinationBalance = 0;
        }

        //No Need for That
        private clstransfer(int TransferID, DateTime date, int sourceAccount, int destinationAccount, decimal amount, decimal sourceBalance,
            decimal destinationBalance)
        {
            this.TransferID = TransferID;
            this.date = date;
            this.sourceAccount = sourceAccount;
            this.destinationAccount = destinationAccount;
            this.amount = amount;
            this.sourceBalance = sourceBalance;
            this.destinationBalance = destinationBalance;
        }

        private bool _AddTransferLog()
        {
            this.TransferID = clsTransferData.AddNewTransfer(this.date, this.sourceAccount, this.destinationAccount, this.amount,
                this.sourceBalance, this.destinationBalance);

            return (this.TransferID != -1);
        }

        public bool Save()
        {
            if (_AddTransferLog())
                return true;
            else
                return false;
        }

        public static DataTable GetAllTransferLog()
        {
            return clsTransferData.GetAllTransferLogList();
        }

        private static void _LogTransfer(int SenderID,int ReceiverID,decimal Amount,decimal NewSenderBalance,decimal NewRecieverBalance)
        {
            clstransfer transfer = new clstransfer();

            transfer.date = DateTime.Now;
            transfer.sourceAccount = SenderID;
            transfer.destinationAccount = ReceiverID;
            transfer.amount = Amount;
            transfer.sourceBalance = NewSenderBalance;
            transfer.destinationBalance = NewRecieverBalance;

            transfer.Save();

        }

        public static bool Transfer(int SenderID, int ReceiverID, decimal Amount)
        {
            clsClient Sender = clsClient.GetInfoClientByClientID(SenderID);
            clsClient Receiver = clsClient.GetInfoClientByClientID(ReceiverID);

            if (Sender == null || Receiver == null)
                return false;

            if (Amount <= 0 || Sender.BALANCE < Amount)
                return false;

            decimal NewSenderAmount = Sender.BALANCE - Amount;
            decimal NewRecieverAmount = Receiver.BALANCE + Amount;

            bool SenderUpdate = clsClient.UpdateClientBalance(SenderID, NewSenderAmount);
            bool RecieverUpdate = clsClient.UpdateClientBalance(ReceiverID, NewRecieverAmount);

            if(SenderUpdate && RecieverUpdate)
            {
                _LogTransfer(SenderID, ReceiverID, Amount, NewSenderAmount, NewRecieverAmount);
                return true;
            }

            return false;
        }

    }
}
