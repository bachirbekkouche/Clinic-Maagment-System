using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClinicBusinessLayer;

namespace ClinicManegmentSystem.User
{
    public partial class FmChangePassword : Form
    {
        public delegate void DataBackEventHandler(object sender);
        public event DataBackEventHandler DataBack;

        public FmChangePassword(ManageUser.stUserInfo userInfo)
        {
            InitializeComponent();
            userDetails2.Load_UserDetails(userInfo);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DataBack?.Invoke(this);

            this.Close();
        }

        private void bunifuMetroTextbox1_OnValueChanged(object sender, EventArgs e)
        {

        }

        private void bunifuMetroTextbox1_Validated(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(CurrentPassword.Text)&&int.Parse(CurrentPassword.Text) != int.Parse(userDetails1.lblPassword.Text))
            {
                errorProvider1.SetError(CurrentPassword, "Current Password is Wrong");
                CurrentPassword.Focus();
            }
            else
            {
                errorProvider1.SetError(CurrentPassword, "");
                NewPassword.Focus();
            }
        }

        private void txtNewPassword_Validated(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(NewPassword.Text))
            {
                errorProvider1.SetError(CurrentPassword, "Entre a New Password");
                NewPassword.Focus();
            }
            else
            {
                errorProvider1.SetError(CurrentPassword, "");
                stxtConfirmPassword.Focus();

            }
        }

        private void stxtConfirmPassword_OnValueChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ConfirmPassword.Text)&& int.Parse(NewPassword.Text) != int.Parse(ConfirmPassword.Text))
            {

                errorProvider1.SetError(CurrentPassword, "Please Entre a Correct New Password");
                NewPassword.Focus();
            }
            else
            {
                errorProvider1.SetError(CurrentPassword, "");
                ConfirmPassword.Focus();

            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateChildren())
            {
              if(  clsUser.ChangePassword(userDetails2.lblUserName.Text, int.Parse(NewPassword.Text)))
                {
                    if(MessageBox.Show("Password Changed Succsufully","Password",MessageBoxButtons.OK,MessageBoxIcon.Information)== DialogResult.OK)
                    {
                        NewPassword.ResetText();
                        ConfirmPassword.ResetText();
                        NewPassword.Focus();
                    }
                }
                else
                {

                    if (MessageBox.Show("Password Don't Changed Succsufully", "Password", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                    {
                        NewPassword.ResetText();
                        ConfirmPassword.ResetText();
                        NewPassword.Focus();
                    }
                }            
            }
        }

        private void FmChangePassword_Load(object sender, EventArgs e)
        {

        }
    }
}
