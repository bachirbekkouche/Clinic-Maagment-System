using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClinicManegmentSystem.Person;
using ClinicBusinessLayer;
using System.IO;

namespace ClinicManegmentSystem.Doctor
{
    public partial class FrmAddNewDoctor : Form
    {
        enum enMode { enAdd = 0, enUpdate=1 };
        private enMode _Mode;
        private int Person_ID;
        clsPerson Person;
        clsDoctor Doctor;
        public FrmAddNewDoctor(int Doctor_ID, string Speciality_Name, int Person_ID)
        {
            InitializeComponent();

            _Mode = enMode.enUpdate;

            Person = clsPerson.Find(Person_ID);           
            personCard_Large1._LoadPersonInfo(Person);

            if (Person.Image == "")
            {
                personCard_Large1.LblRemoveImage.Hide();
                personCard_Large1.lblSetImage.Show();
                personCard_Large1.lblSetImage.Location = new Point(785, 170);
            }

            Doctor = clsDoctor.Find(Doctor_ID);
            _SetSpecialiesInCompo();
            comboBox1.SelectedItem = Speciality_Name;
            this.Person_ID = Person_ID;
            btnPerson.Hide();
        }

        public FrmAddNewDoctor()
        {
            InitializeComponent();

            _Mode = enMode.enAdd;
            _SetSpecialiesInCompo();
            _SetPersonCard_LargeNotEnabale();
        }

        private int GetSpecialityID()
        {
            return clsDoctor.GetSpecialityID(comboBox1.SelectedItem.ToString());
        }
        private void CheckInfoIsComplete()
        {
            if (int.TryParse(personCard_Large1.lblPersonID.Text, out int _))
            {
                btnSave.Enabled = true;
            }
            else
            {
                btnSave.Enabled = false;

            }
        }

        private void _SetPersonCard_LargeNotEnabale()
        {
            personCard_Large1.lblSetImage.Hide();
            personCard_Large1.LblRemoveImage.Hide();
            personCard_Large1.txtName.Enabled = false;
            personCard_Large1.txtPhone.Enabled = false;
            personCard_Large1.TxtAddress.Enabled = false;
            personCard_Large1.TxtEmail.Enabled = false;
            personCard_Large1.ChFemale.Enabled = false;
            personCard_Large1.ChMale.Enabled = false;
        }

        private bool _UpdatePerson()
        {
            Person.Name = personCard_Large1.txtName.Text;
            Person.Email = personCard_Large1.TxtEmail.Text;
            Person.Address = personCard_Large1.TxtAddress.Text;
            Person.PhoneNumber = personCard_Large1.txtPhone.Text;
            Person.DateOfBirth = personCard_Large1.bunifuDatepicker1.Value;
            //Person.Image = personCard1.pBImage.ImageLocation;

            if (!string.IsNullOrEmpty(personCard_Large1.pBImage.ImageLocation))
            {

                string FinalPath = $"C:\\Users\\دار الحاسوب\\Desktop\\1\\ClinicManegmentSystem\\Resources\\{personCard_Large1.FileName}";

                Person.Image = FinalPath;
                try
                {
                    File.Copy(personCard_Large1.filePath, FinalPath);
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


            if (personCard_Large1.ChMale.Checked)
            {
                Person.Gender = "M";
            }
            else
            {

                Person.Gender = "F";
            }

            return Person.Save();
        }
        private void _UpdateDoctor()
        {
            if (int.Parse(personCard_Large1.lblPersonID.Text) > 0 && comboBox1.SelectedIndex >= 0)
            {
               
                if (_UpdatePerson())
                {
                    Doctor.Speciality_ID = GetSpecialityID();
                    if (Doctor.Save())
                    {
                        MessageBox.Show($"Doctor With ID {Doctor.DoctorID} Updated Sucssefully ", "Update Doctor", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show($"Doctor Don't Updated Sucssefully,Try Again ", "Update Doctor", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                }
            }
            else
            {
                if (MessageBox.Show($"Please Entre All Information ", "Add Doctor", MessageBoxButtons.OK, MessageBoxIcon.Error) == DialogResult.OK)
                {


                }
            }
            }

        private void _AddDoctor()
        {
            if (int.Parse(personCard_Large1.lblPersonID.Text) > 0 && comboBox1.SelectedIndex >= 0)
            {
                if (!clsDoctor.CheckIfPersonIsAlreadyDoctor(int.Parse(personCard_Large1.lblPersonID.Text.ToString())))
                {
                    clsDoctor doctor = new clsDoctor();

                    doctor.PersonID = int.Parse(personCard_Large1.lblPersonID.Text);
                    doctor.Speciality_ID = GetSpecialityID();

                    //Person = clsPerson.Find(int.Parse(personCard_Large1.lblPersonID.Text));

                    
                        if (doctor.Save())
                        {
                            if (MessageBox.Show($"Doctor Added Succesfully", "Add Doctor", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                            {
                                comboBox1.SelectedIndex = 0;
                                return;

                            }
                        }
                        else
                        {

                            if (MessageBox.Show($"Doctor Dont't Added Succesfully,try Again", "Add Doctor", MessageBoxButtons.OK, MessageBoxIcon.Error) == DialogResult.OK)
                            {
                                comboBox1.SelectedIndex = 0;
                                return;

                            }
                        }
                     
                }
                else
                {
                    if (MessageBox.Show($"Person With ID {personCard_Large1.lblPersonID.Text} is Already Doctor,Try Another Person", "Add Doctor", MessageBoxButtons.OK, MessageBoxIcon.Error) == DialogResult.OK)
                    {
                        comboBox1.SelectedIndex = 0;
                        return;

                    }
                }
            }
            else
            {
                if (MessageBox.Show($"Please Entre All Information ", "Add Doctor", MessageBoxButtons.OK, MessageBoxIcon.Error) == DialogResult.OK)
                {


                }
            }
        }


        private void _SetSpecialiesInCompo()
        {
            DataTable dt = clsSpeciality.GetAllSpecialties();

            foreach (DataRow dr in dt.Rows)
            {
                comboBox1.Items.Add(dr["Specialty_Name"]);
            }

            comboBox1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmFindPerson findPerson = new FrmFindPerson();

            findPerson.DataBack += FindPersonForm_DataBack;
            findPerson.ShowDialog();
        }

        private void FindPersonForm_DataBack(object sender, int Person_ID)
        {
            if (Person_ID > 0)
            {
                personCard_Large1.Enabled = true;
                personCard_Large1._LoadPersonInfo(Person_ID);
                personCard_Large1.lblSetImage.Hide();
                personCard_Large1.LblRemoveImage.Hide();

                _SetPersonCard_LargeNotEnabale();


                CheckInfoIsComplete();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(tabPage2);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FrmAddNewDoctor_Load(object sender, EventArgs e)
        {

            if (_Mode == enMode.enUpdate)
            {
                label1.Text = "Update Doctor";
                tabPage1.Text = "Update Person";
                tabPage2.Text = "Update Doctor";
                label1.TextAlign = ContentAlignment.MiddleCenter;
                int xPosition = (this.ClientSize.Width - label1.Width) / 2;
                label1.Location = new System.Drawing.Point(xPosition, label1.Location.Y);
            }

            //_SetSpecialiesInCompo();

           

        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_Mode == enMode.enAdd)
            {
                _AddDoctor();

            }
            else
            {
                _UpdateDoctor();
            }
        }
    }
}
