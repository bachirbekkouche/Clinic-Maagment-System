using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClinicManegmentSystem.Properties;


namespace ClinicManegmentSystem.UsersControls
{
    public partial class statistics : UserControl
    {
        public statistics()
        {
            InitializeComponent();
        }
        private void _RoundPictureBox()
        {
            System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
            gp.AddEllipse(0, 0, pictureBox1.Width - 3, pictureBox1.Height - 3);
            Region rg = new Region(gp);
            pictureBox1.Region = rg;
        }

        public void statistics_Load(string Title,int count,System.Drawing.Bitmap Image)
        {
            _RoundPictureBox();
            LblTitle.Text = Title;
            lblCount.Text = count.ToString();


            LblTitle.TextAlign = ContentAlignment.MiddleCenter;
            int yPosition = (this.ClientSize.Width - LblTitle.Width) / 2;

            // Set the location of the label
            LblTitle.Location = new System.Drawing.Point(yPosition, LblTitle.Location.Y);


            lblCount.TextAlign = ContentAlignment.MiddleCenter;
            int xPosition = (this.ClientSize.Width - lblCount.Width) / 2;

            // Set the location of the label
            lblCount.Location = new System.Drawing.Point(xPosition, lblCount.Location.Y);
             
            pictureBox1.Image=Image;
         

    }
        private void statistics_Load(object sender, EventArgs e)
        {
            
        }
    }
}
