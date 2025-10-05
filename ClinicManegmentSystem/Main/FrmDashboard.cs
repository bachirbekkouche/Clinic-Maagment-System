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
using ClinicManegmentSystem.Patient;
using ClinicManegmentSystem.User;
using ClinicManegmentSystem.specialty;
using ClinicManegmentSystem.Doctor;
using ClinicManegmentSystem.Appointment;
using ClinicManegmentSystem.DoctorAppointment;
using ClinicManegmentSystem.Medical_Record;
using ClinicManegmentSystem.Home;
using ClinicBusinessLayer;


namespace ClinicManegmentSystem.Main
{
    public partial class FrmDashboard : Form
    {
        int PanelWidth;
        bool isCollapsed;

        enum enPermission { enDoctor=1, enPatient = 2, enAppointment = 4, enUser = 8, enSpeciality = 16 };
        private enPermission _Permission;

        public FrmDashboard()
        {
            InitializeComponent();
            timer2.Start();
            isCollapsed = false;
            PanelWidth = PanelLeft.Width;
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
            PnlContainer.Controls.Clear();
            PnlContainer.Controls.Add(frm);
            frm.Show();

        }

        private void PnlContainer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Dispose();
            new FrmLogin().ShowDialog();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (isCollapsed)
            {
                PanelLeft.Width += 10;
                if (PanelLeft.Width >= PanelWidth)
                {
                    timer1.Stop();
                    isCollapsed = false;
                    label1.Visible = true;
                    label2.Visible = true;
                }
            }
            else
            {
                PanelLeft.Width -= 10;
                if (PanelLeft.Width <= 56)
                {
                    timer1.Stop();
                    isCollapsed = true;
                    label1.Visible = false;
                    label2.Visible = false;
                }

            }
        }
        private void _SetLblUserNameValue()
        {

            lblUserName.Text = UserGlobale.GlobalUser1.UserName;
            if (clsPerson.Find(UserGlobale.GlobalUser1.Person_ID).Image != "")
            {
                pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;

                pictureBox2.Load(clsPerson.Find(UserGlobale.GlobalUser1.Person_ID).Image);
            }
            else
            {
              pictureBox2.Image = Properties.Resources.paython;
            }
        }

        private void _RoundPictureBox()
        {
            System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
            gp.AddEllipse(0, 0, pictureBox2.Width - 3, pictureBox2.Height - 3);
            Region rg = new Region(gp);
            pictureBox2.Region = rg;
        }



        private void FrmDashboard_Load(object sender, EventArgs e)
        {
            _RoundPictureBox();

            _SetLblUserNameValue();
            button1.PerformClick();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;

        }

        private void panel3_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void SetPanelSideButton(Button btn)
        {
            PnlSide.Top = btn.Top;
            PnlSide.Height = btn.Height;
        }

        private void button1_Click(object sender, EventArgs e)
        {

            SetPanelSideButton(button1);
            FillFormInPanel(new FrmHome());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (UserGlobale.CheckPermission((int)enPermission.enDoctor))
            {
                SetPanelSideButton(button2);
                FillFormInPanel(new FrmManageDoctor());
            }
            else
            {
                MessageBox.Show("access denied,Contact Your Admin", "access denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (UserGlobale.CheckPermission((int)enPermission.enPatient))
            {
                SetPanelSideButton(button3);
                FillFormInPanel(new FrmPatientManage());
            }
            else
            {
                MessageBox.Show("access denied,Contact Your Admin", "access denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (UserGlobale.CheckPermission((int)enPermission.enAppointment))
            {
                SetPanelSideButton(button4);
                FillFormInPanel(new FrmManageAppointment());
            }
            else
            {
                MessageBox.Show("access denied,Contact Your Admin", "access denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (UserGlobale.CheckPermission((int)enPermission.enUser))
            {
                SetPanelSideButton(button8);
                FillFormInPanel(new ManageUser());
            }
            else
            {
                MessageBox.Show("access denied,Contact Your Admin", "access denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            //DateTime dt = DateTime.Now;
            //lblTime.Text = dt.ToString("HH:MM:ss");
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (UserGlobale.CheckPermission((int)enPermission.enSpeciality))
            {
                SetPanelSideButton(button9);
                FillFormInPanel(new FrmManageSpecialty());
            }
            else
            {
                MessageBox.Show("access denied,Contact Your Admin", "access denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            //SetPanelSideButton(button10);
            //FillFormInPanel(new ManegeDoctoreAppointment(3));
        }
    }
}
