using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ClinicBusinessLayer;
using ClinicManegmentSystem.Main;

namespace ClinicManegmentSystem
{
    public partial class FrmLogin : Form
    {

        clsUser user;

        [DllImport("user32.dll", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.dll", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int Msg, int wParam, int lParam);


        private void _Login(bool isDoctor=false)
        {
            if (isDoctor)
            {
                 user = clsUser.Find(txtUserName.Text, txtPassword.Text,isDoctor);

                // find if doctor id is big then 1 or not equal null 
                // in sql you should use not null or somthing like this
                // when you finish take the id of doctor and give her to form doctorAppoitment
                // 
            }
            else
            {
                //user = clsUser.Find(txtUserName.Text, txtPassword.Text);

                user = clsUser.Find(txtUserName.Text, txtPassword.Text, isDoctor);
            }

            if (user != null)
            {

                 UserGlobale.GlobalUser1 = user;
                // in user property there doctorID give her to form doctorAppoitment
                // and create new dashbord for doctor

                if (isDoctor)
                {
                    FrmDashbordDoctor dashbord = new FrmDashbordDoctor();                 
                    this.Hide();
                    dashbord.Show();
                }
                else
                {
                    FrmDashboard dashbord = new FrmDashboard();
                    this.Hide();
                    dashbord.Show();
                }
                
            }
            else
            {
                MessageBox.Show("UserName or Password Not Correct");
            }
        }
      
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (CbDoctor.Checked)
            {
                _Login(true);
            }
            else
            {
                _Login(false);
            }


        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPassword.Text,out _))
            {
                errorProvider1.SetError(txtPassword, "Please Entre a Number");
                txtPassword.Focus();
            }
            else
            {
                errorProvider1.SetError(txtPassword, "");

            }
        }

        private void txtUserName_Validated(object sender, EventArgs e)
        {
            if (clsUser.isUserExist(txtUserName.Text))
            {
                errorProvider1.SetError(txtUserName, "");

            }
            else
            {
                errorProvider1.SetError(txtUserName, "This User Is Not Found");
                txtUserName.Focus();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPassword_Validated(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                errorProvider1.SetError(txtPassword, "Plaese Entre a Password");
                txtPassword.Focus();
            }
            else
            {
                errorProvider1.SetError(txtPassword, "");

            }
        }

 
      
    }
}
