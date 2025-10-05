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
namespace ClinicManegmentSystem.Person
{
    public partial class FrmFindPerson : Form
    {
        private clsPerson person;

        public delegate void DataBackEventHandler(object sender, int Person_ID);
        public event DataBackEventHandler DataBack;
        public FrmFindPerson()
        {
            InitializeComponent();
            comboBox1.SelectedItem = "Person_ID";
             
        }

        private void _SetPersonCard_LargeNotEnabale()
        {
            personCard1.lblSetImage.Hide();
            personCard1.LblRemoveImage.Hide();
            personCard1.txtName.Enabled = false;
            personCard1.txtPhone.Enabled = false;
            personCard1.TxtAddress.Enabled = false;
            personCard1.TxtEmail.Enabled = false;
            personCard1.ChFemale.Enabled = false;
            personCard1.ChMale.Enabled = false;
        }


        private void bunifuFlatButton1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(TxtSearch.Text))
            {
                if (comboBox1.SelectedItem.ToString() == "Person_ID")
                {

                    person = clsPerson.Find(int.Parse(TxtSearch.Text));

                    if (person != null)
                    {
                        personCard1.Enabled = true;
                        personCard1._LoadPersonInfo(person.PersonID);
                    }
                    else
                    {
                        personCard1._LoadPersonInfo(int.Parse(TxtSearch.Text));

                    }
                }
                else if (comboBox1.SelectedItem.ToString() == "Name")
                {
                    person = clsPerson.Find(TxtSearch.Text);

                    if (person != null)
                    {
                        personCard1.Enabled = true;
                        personCard1._LoadPersonInfo(person.PersonID);
                    }
                    else
                    {
                        if (MessageBox.Show("Name is Not Found,Try Again", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error) == DialogResult.OK)
                        {
                            TxtSearch.ResetText();
                            TxtSearch.Focus();
                        }
                    }
                }
                _SetPersonCard_LargeNotEnabale();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void TxtSearch_OnValueChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(TxtSearch.Text))
            {
                if (comboBox1.SelectedItem.ToString() == "Person_ID" && !int.TryParse(TxtSearch.Text, out int _))
                {
                    if (MessageBox.Show("Please Entre Only a Number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error) == DialogResult.OK)
                    {
                        TxtSearch.ResetText();
                        TxtSearch.Focus();
                    }

                }else if (comboBox1.SelectedItem.ToString() == "Name" && int.TryParse(TxtSearch.Text, out int _))
                {
                    if (MessageBox.Show("Please Entre Only a character", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error) == DialogResult.OK)
                    {
                        TxtSearch.ResetText();
                        TxtSearch.Focus();
                    }
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void bunifuFlatButton2_Click(object sender, EventArgs e)
        {
            AddNewPerson newPerson = new AddNewPerson();
            newPerson.DataBack += AddNewPersonForm_DataBack;
            newPerson.Show();
        }

        private void AddNewPersonForm_DataBack(object sender, clsPerson PersonInfo)
        {
            if (PersonInfo.PersonID != -1)
            {
                person = new clsPerson();
                person.PersonID = PersonInfo.PersonID;

                personCard1.lblPersonID.Text = person.PersonID.ToString();
                personCard1.TxtAddress.Text = PersonInfo.Address;
                personCard1.txtName.Text = PersonInfo.Name;
                personCard1.txtPhone.Text = PersonInfo.PhoneNumber;
                personCard1.TxtEmail.Text = PersonInfo.Email;
                personCard1.bunifuDatepicker1.Value = PersonInfo.DateOfBirth;

                if (PersonInfo.Gender == "M")
                {
                    personCard1.ChMale.Checked = true;
                }
                else
                {
                    personCard1.ChFemale.Checked = true;

                }

                if (string.IsNullOrEmpty(PersonInfo.Image))
                {
                    personCard1.pBImage.Image = Properties.Resources.QuestionMark;
                    personCard1.lblSetImage.Location = new Point(508, 132);

                     
                }
                else
                {
                    personCard1.pBImage.Load(PersonInfo.Image);
                   
                }

                _SetPersonCard_LargeNotEnabale();

            }
        }
        private void FrmFindPerson_Load_1(object sender, EventArgs e)
        {
            _SetPersonCard_LargeNotEnabale();

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (person!=null)
            {
                int Person_ID = person.PersonID;
                DataBack?.Invoke(this, Person_ID);
            }
            this.Close();

        }

        private void personCard1_Load(object sender, EventArgs e)
        {

        }
    }
}
