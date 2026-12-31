using Bank__Bussiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank.User
{
    public partial class ctrlUserInfo : UserControl
    {
        public event Action<int> OnUserFound;
        // Create a protected method to raise the event with a parameter
        protected virtual void UserFound(int UserID)
        {
            Action<int> handler = OnUserFound;
            if (handler != null)
            {
                // Raise the event with the parameter
                handler(UserID);
            }
        }


        private int _UserID = -1;
        clsUser _User;

        public ctrlUserInfo()
        {
            InitializeComponent();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtUserID.Text, out _UserID))
            {
                MessageBox.Show("Please enter a valid numeric User ID.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _LoadUserInfo(_UserID);

            if (OnUserFound != null)
                // Raise the event with a parameter
                OnUserFound(UserID);

        }

        private void _LoadUserInfo(int UserID)
        {
            _User = clsUser.Find(UserID);

            if(_User == null )
            {
                MessageBox.Show("No Person With ID = " + UserID, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                return;
            }

            lblUserID.Text = _User.UserID.ToString();
            lblUserName.Text = _User.UserName;
            lblPassword.Text = _User.Password;
            lblFullName.Text = _User.FullName;
            lblPhoneNumber.Text = _User.PhoneNumber.ToString();

        }

        public int UserID
        {
            get { return _UserID; }
            set { _UserID = value; } 
        }

       
    }
}

