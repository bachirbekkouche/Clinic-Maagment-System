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
using BookShop.UserControls;
using BookShop.Properties;


namespace BookShop
{
    public partial class Form_Dashbord : Form
    {

        int PanelWidth;
        bool isCollapsed;
        public Form_Dashbord()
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
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Dispose();
            new Form1().ShowDialog();
            //Application.Exit();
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
            lblUserName.Text = Global.GlobalUser.UserName;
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

        private void _RoundPictureBox()
        {
            System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
            gp.AddEllipse(0, 0, pictureBox2.Width - 3, pictureBox2.Height - 3);
            Region rg = new Region(gp);
            pictureBox2.Region = rg;
        }
        private void Form_Dashbord_Load(object sender, EventArgs e)
        {
            _RoundPictureBox();

            _SetLblUserNameValue();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.WindowState=FormWindowState.Minimized;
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
            UC_Home home = new UC_Home();
          //  OpenUserControlInPanelContainer(home);
        }

        private void button2_Click(object sender, EventArgs e)
        {

            SetPanelSideButton(button2);
        }

        private void button3_Click(object sender, EventArgs e)
        {

            SetPanelSideButton(button3);
        }

        private void button4_Click(object sender, EventArgs e)
        {

            SetPanelSideButton(button4);
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            DateTime dt =  DateTime.Now;
            lblTime.Text = dt.ToString("HH:MM:ss");
        }

        private void PnlContainer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            //SetPanelSideButton(button8);
            //FrmManegeUser manegeUser=new FrmManegeUser();
            //FillFormInPanel(manegeUser);
        }

        private void lblUserName_Click(object sender, EventArgs e)
        {

        }
    }
}
