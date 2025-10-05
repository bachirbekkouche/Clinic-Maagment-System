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

namespace ClinicManegmentSystem.Person
{
    public partial class AddNewPerson : Form
    {
        private clsPerson Person;

        public delegate void DataBackEventHandler(object sender, clsPerson Person);
        public event DataBackEventHandler DataBack;

        public AddNewPerson()
        {
            InitializeComponent();
            btnClose.Enabled = false;
         
           
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
       


        }

        private void bunifuThinButton21_Click(object sender, EventArgs e)
        {

            Person = new clsPerson();
            if (!string.IsNullOrEmpty(personCard1.txtName.Text))
            {
                Person.Name = personCard1.txtName.Text;
            }
            else
            {
                if (MessageBox.Show("Please Entre a Name","Name",MessageBoxButtons.OK,MessageBoxIcon.Error)==DialogResult.OK)
                {
                    personCard1.txtName.Focus();
                    return;
                }
            }

            if (!string.IsNullOrEmpty(personCard1.txtPhone.Text))
            {
                Person.PhoneNumber = personCard1.txtPhone.Text;
            }
            else
            {
                if (MessageBox.Show("Please Entre a Phone", "Phone", MessageBoxButtons.OK, MessageBoxIcon.Error) == DialogResult.OK)
                {
                    personCard1.txtPhone.Focus();
                    return;
                }

            }

            if (!personCard1.ChMale.Checked && !personCard1.ChFemale.Checked)
            {
                if (MessageBox.Show("Please Choose The Gender", "Gender", MessageBoxButtons.OK, MessageBoxIcon.Error) == DialogResult.OK)
                {
                    return;
                }
            
            }
            else
            {
                if (personCard1.ChMale.Checked)
                {
                    Person.Gender = "M";
                }
                else
                {
                    Person.Gender = "F";
                }
            }

            Person.Email = personCard1.TxtEmail.Text;
            Person.Address = personCard1.TxtAddress.Text;

      
            if (!string.IsNullOrEmpty(personCard1.pBImage.ImageLocation))
            {

                string FinalPath = $"C:\\Users\\دار الحاسوب\\Desktop\\1\\ClinicManegmentSystem\\Resources\\{personCard1.FileName}";

                Person.Image = FinalPath;
                try
                {
                    File.Copy(personCard1.filePath, FinalPath);
                    // this is try catch if two person choose the same image 
                    // if this image is already exist in file resources will show error when he copy image
                    // because ia already exist
                }
                catch
                {

                }
            }
            else
            {
                Person.Image = "";
            }


            int Person_ID = Person._AddNewPerson();

            if (Person_ID > 0)
            {
                btnClose.Enabled = true;
                Person.PersonID = Person_ID;
                if (MessageBox.Show("Person Added Successfully", "Add Person", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                {
                    personCard1.lblPersonID.Text = Person_ID.ToString();
                }
            }
            else
            {

            }
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            if (Person.PersonID != -1)
            {
                //int Person_ID = Person.PersonID;
                DataBack?.Invoke(this, Person);
            }
             

            this.Close();
        }

        private void AddNewPerson_Load(object sender, EventArgs e)
        {
            
        }

        private void personCard1_Load(object sender, EventArgs e)
        {

        }
    }
}
