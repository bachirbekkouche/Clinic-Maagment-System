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

namespace ClinicManegmentSystem.Patient
{
    public partial class FrmAddNewPatient : Form
    {
        enum enMode { enAddMode = 0, enUpdateMode = 1 };
        private enMode _Mode;
        clsPerson Person;
        public FrmAddNewPatient(int Person_ID = 0)
        {
            InitializeComponent();

            if (Person_ID > 0)
            {
                //btnSaveAdd.Hide();
                personCard1._LoadPersonInfo(Person_ID);
                Person = clsPerson.Find(Person_ID);
                _Mode = enMode.enUpdateMode;
            }
            else
            {
                _Mode = enMode.enAddMode;
            }

        }

        private void Add()
        {
            Person = new clsPerson();

            Person.Name = personCard1.txtName.Text;
            Person.Email = personCard1.TxtEmail.Text;
            Person.Address = personCard1.TxtAddress.Text;
            Person.PhoneNumber = personCard1.txtPhone.Text;
            //Person.Image = personCard1.pBImage.ImageLocation;

            //string FinalPath = $"C:\\Users\\دار الحاسوب\\Desktop\\1\\ClinicManegmentSystem\\Resources\\{personCard1.FileName}";

            //Person.Image = FinalPath;

            //File.Copy(personCard1.filePath, FinalPath);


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



            if (personCard1.ChMale.Checked)
            {
                Person.Gender = "M";
            }
            else
            {
                Person.Gender = "F";
            }

            int Person_ID = Person._AddNewPerson();

            if (Person_ID > 0)
            {
                Person.PersonID = Person_ID;

                clsPatient patient = new clsPatient();
                patient.PersonID = Person_ID;
                if (patient.Save())
                {
                    if (MessageBox.Show("Patient Add Successfully", "Add Patient", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                    {

                    }
                }
            }
            else
            {
                if (MessageBox.Show("Patient Don't Add Successfully,Please Try Again", "Add Patient", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                {
                    // personCard1.lblPersonID.Text = Person_ID.ToString();
                }
            }
        }

        private void Update()
        {
            Person.Name = personCard1.txtName.Text;
            Person.Email = personCard1.TxtEmail.Text;
            Person.Address = personCard1.TxtAddress.Text;
            Person.PhoneNumber = personCard1.txtPhone.Text;
            // Person.Image = personCard1.pBImage.ImageLocation;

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


            if (personCard1.ChMale.Checked)
            {
                Person.Gender = "M";
            }
            else
            {
                Person.Gender = "F";
            }

            if (Person.Save())
            {
                if (MessageBox.Show("Patient Updated Successfully", "Add Patient", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                {

                }
            }

        }

            private void btnSave_Click(object sender, EventArgs e)
        {
            if (_Mode==enMode.enAddMode)
            {
                Add();
            }
            else
            {
                Update();
            }

           
        }

        private void FrmAddNewPatient_Load(object sender, EventArgs e)
        {
            personCard1.LblRemoveImage.Hide();
           // personCard1.lblSetImage.Location = new Point(508, 132);

        }

        private void bunifuThinButton21_Click(object sender, EventArgs e)
        {
          
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
