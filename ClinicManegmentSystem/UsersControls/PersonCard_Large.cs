using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClinicBusinessLayer;

namespace ClinicManegmentSystem.UsersControls
{
    public partial class PersonCard_Large : UserControl
    {
        private clsPerson Person;
        public string FileName;
        public string filePath;
        public PersonCard_Large()
        {
            InitializeComponent();
        }

        private void Refresh()
        {
            lblPersonID.Text = "???";
            txtName.ResetText();
            txtPhone.ResetText();
            TxtAddress.ResetText();
            TxtEmail.ResetText();
            ChMale.Checked = false;
            ChFemale.Checked = false;
            pBImage.Image = Image.FromFile(@"C:\Users\دار الحاسوب\Desktop\1\ClinicManegmentSystem\Image\QuestionMark.png");

        }

        public void _LoadPersonInfo(clsPerson Person)
        {

            lblPersonID.Text = Person.PersonID.ToString();
            txtName.Text = Person.Name.ToString();
            txtPhone.Text = Person.PhoneNumber.ToString();
            TxtAddress.Text = Person.Address.ToString();
            TxtEmail.Text = Person.Email.ToString();
            bunifuDatepicker1.Value = Person.DateOfBirth;

            if (Person.Gender == "M")
            {
                ChMale.Checked = true;
            }
            else
            {
                ChFemale.Checked = true;
            }

            if (Person.Image != "")
            {
                try
                {
                    pBImage.Load(Person.Image);

                }
                catch
                {
                    pBImage.Image = Properties.Resources.QuestionMark;
                }
                lblSetImage.Hide();
                LblRemoveImage.Show();
                LblRemoveImage.Location = new Point(763, 170);

            }
            else
            {
                pBImage.Image = Properties.Resources.QuestionMark;
                LblRemoveImage.Hide();
                lblSetImage.Show();
                lblSetImage.Location = new Point(785, 170);

            }


        }

        public void _LoadPersonInfo(int PersonID)
        {
            if (PersonID > 0)
            {
                //lblSetImage.Visible = false;
                //LblRemoveImage.Visible = false;
                Refresh();

                Person = clsPerson.Find(PersonID);

                if (Person != null)
                {
                    lblPersonID.Text = Person.PersonID.ToString();
                    txtName.Text = Person.Name.ToString();
                    txtPhone.Text = Person.PhoneNumber.ToString();
                    TxtAddress.Text = Person.Address.ToString();
                    TxtEmail.Text = Person.Email.ToString();
                    bunifuDatepicker1.Value = Person.DateOfBirth;

                    if (Person.Gender == "M")
                    {
                        ChMale.Checked = true;
                    }
                    else
                    {
                        ChFemale.Checked = true;
                    }

                    if (Person.Image != "")
                    {
                        try
                        {
                            pBImage.Load(Person.Image);

                        }
                        catch
                        {
                            pBImage.Image = Properties.Resources.QuestionMark;
                        }


                        lblSetImage.Hide();
                        LblRemoveImage.Show();
                        LblRemoveImage.Location = new Point(763, 170);

                    }
                    else
                    {
                        pBImage.Image = Properties.Resources.QuestionMark;
                        LblRemoveImage.Hide();
                        lblSetImage.Show();
                        lblSetImage.Location = new Point(785, 170);

                    }


                }
                else
                {
                    MessageBox.Show($"Person with ID {PersonID} is Not Found");
                    Refresh();
                }

            }
            else
            {
                Refresh();

            }
        }


        private void PersonCard_Large_Load(object sender, EventArgs e)
        {

        }

        private void LblRemoveImage_Click(object sender, EventArgs e)
        {
            pBImage.Image = Properties.Resources.QuestionMark;
            pBImage.ImageLocation = "";
            LblRemoveImage.Hide();
            lblSetImage.Show();
            lblSetImage.Location = new Point(785, 170);
        }

        private void lblSetImage_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "choose Image";
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pBImage.Image = Image.FromFile(openFileDialog1.FileName);
                pBImage.ImageLocation = openFileDialog1.FileName;
                if (!string.IsNullOrEmpty(openFileDialog1.FileName))
                {
                    lblSetImage.Hide();
                    LblRemoveImage.Show();
                    LblRemoveImage.Location = new Point(763, 170);

                }

                FileName = Path.GetFileName(openFileDialog1.FileName);
                filePath = Path.GetFullPath(openFileDialog1.FileName);


            }
        }
    }
}
