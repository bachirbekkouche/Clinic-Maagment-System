using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicManegmentSystem.User
{
    public partial class FtmShowUserDetails : Form
    {


         
        public FtmShowUserDetails(ManageUser.stUserInfo UserInfo )
        {
            InitializeComponent();
            userDetails1.Load_UserDetails(UserInfo);
        }



        private void FtmShowUserDetails_Load(object sender, EventArgs e)
        {
         
        }

        private void personCard1_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void userDetails1_Load(object sender, EventArgs e)
        {

        }
    }
}
