using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClinicManegmentSystem.DoctorAppointment;
using ClinicManegmentSystem.Medical_Record;


namespace ClinicManegmentSystem.Main
{
    public partial class FrmDashbordDoctor : Form
    {
        int PanelWidth;
        bool isCollapsed;

        public FrmDashbordDoctor()
        {
            InitializeComponent();
        }

        [DllImport("user32.dll", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.dll", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int Msg, int wParam, int lParam);

        private void OpenUserControlInPanelContainer(Form c)
        {
            c.Dock = DockStyle.Fill;
            c.FormBorderStyle = FormBorderStyle.None;
            PnlContainer.Controls.Clear();
            PnlContainer.Controls.Add(c);
        }

        private void FillFormInPanel(Form frm)
        {

            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            PnlContainer1.Controls.Clear();
            PnlContainer1.Controls.Add(frm);
            frm.Show();

        }

        private void _RoundPictureBox()
        {
            System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
            gp.AddEllipse(0, 0, pictureBox2.Width - 3, pictureBox2.Height - 3);
            Region rg = new Region(gp);
            pictureBox2.Region = rg;
        }

        private void _SetLblUserNameValue()
        {

            lblUserName.Text = UserGlobale.GlobalUser1.UserName;

            //if (Global.GlobalUser.Image != "")
            //{
            //    pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;

            //    pictureBox2.ImageLocation = Global.GlobalUser.Image;
            //}
            //else
            //{
            //    pictureBox2.ImageLocation = Resources.icons8_user_50.ToString();
            //}
        }
        private void SetPanelSideButton(Button btn)
        {
            PnlSide.Top = btn.Top;
            PnlSide.Height = btn.Height;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Dispose();
            new FrmLogin().ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;

        }

      

      

       

        private void button10_Click_1(object sender, EventArgs e)
        {
            SetPanelSideButton(button10);
            FillFormInPanel(new ManegeDoctoreAppointment(UserGlobale.GlobalUser1.Doctor_ID));
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            SetPanelSideButton(button1);
            FillFormInPanel(new FrmManageMedicalRecord(UserGlobale.GlobalUser1.Doctor_ID));
        }

        private void FrmDashbordDoctor_Load(object sender, EventArgs e)
        {
            _RoundPictureBox();
            _SetLblUserNameValue();
            button1.PerformClick();
        }

        private void panel3_MouseDown_1(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }
    }
}
