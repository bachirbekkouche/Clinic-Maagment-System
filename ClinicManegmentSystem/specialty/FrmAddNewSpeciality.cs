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


namespace ClinicManegmentSystem.specialty
{
    public partial class FrmAddNewSpeciality : Form
    {
        public FrmAddNewSpeciality()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(TxtSpecialityName.Text))
            {
                clsSpeciality Speciality = new clsSpeciality();
                Speciality.Specialty_Name = TxtSpecialityName.Text;

                if (Speciality._AddNewSpecialtie() != -1)
                {
                    if (MessageBox.Show("Speciality Add successfully", " Add Speciality", MessageBoxButtons.OK) == DialogResult.OK)
                    {

                        LblSpecialityID.Text = Speciality.Speciality_ID.ToString();
                    }
                }
            }
            else
            {
                if (MessageBox.Show("Please Entre Speciality First", " Add Speciality", MessageBoxButtons.OK, MessageBoxIcon.Error) == DialogResult.OK)
                {

                }
            }
        }
    }
}
