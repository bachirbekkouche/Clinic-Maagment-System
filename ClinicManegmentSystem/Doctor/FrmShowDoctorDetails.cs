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

namespace ClinicManegmentSystem.Doctor
{
    public partial class FrmShowDoctorDetails : Form
    {
        public FrmShowDoctorDetails(clsPerson Person,FrmManageDoctor.stDoctorInfo DoctorInfo)
        {
            InitializeComponent();
            personCard1._LoadPersonInfo(Person);
            lblSpecialityID.Text = DoctorInfo.Speciality_ID.ToString();
            LblSpecialityName.Text = DoctorInfo.Speciality_Name;
            LblDoctorID.Text=DoctorInfo.Doctor_ID.ToString();
        }

        private void FrmShowDoctorDetails_Load(object sender, EventArgs e)
        {

        }

        private void LblSpecialityName_Click(object sender, EventArgs e)
        {

        }
    }
}
