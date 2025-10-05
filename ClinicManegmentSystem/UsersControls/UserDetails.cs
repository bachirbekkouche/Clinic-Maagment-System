using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClinicManegmentSystem.User;

namespace ClinicManegmentSystem.UsersControls
{
    public partial class UserDetails : UserControl
    {
        public UserDetails()
        {
            InitializeComponent();
        }

        public void Load_UserDetails(ManageUser.stUserInfo UserInfo)
        {
            personCard1._LoadPersonInfo(UserInfo.Person_ID);
            
            lblUserName.Text = UserInfo.UserName;
            lblPassword.Text = UserInfo.Password.ToString();
            if (UserInfo.isActive == 1)
            {
                lblisActive.Text = "Yes";
            }
            else
            {
                lblisActive.Text = "No";
            }
        }
        private void UserDetails_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
