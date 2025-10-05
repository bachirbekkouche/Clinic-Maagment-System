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
using ClinicBusinessLayer;
namespace ClinicManegmentSystem.Home
{
    public partial class FrmHome : Form
    {
        public FrmHome()
        {
            InitializeComponent();
        }

        private void FrmHome_Load(object sender, EventArgs e)
        {
            int Doctors = clsDoctor.NumberOfDoctors();
            int Patients = clsPatient.NumberOfPatients();
            int Users = clsUser.NumberOfUsers();
            int Appoitments = clsAppointment.NumberOfAppointments();
            int Speciality = clsSpeciality.GetNumberOfSpecialties();
            int Payment = clsPayment.NumberOfPayments();


            statisticsDoctors.statistics_Load("Doctors", Doctors, Resources.doctor__1_);
            statisticsPatients.statistics_Load("Patients", Patients, Resources.patient__2_);
            statisticsUsers.statistics_Load("Users", Users, Resources.programmer__1_);
            statisticsAppoitment.statistics_Load("Appoitments", Appoitments, Resources.medical_appointment__1_);
            statisticsSpeciality.statistics_Load("Specialties", Speciality, Resources.patient__1_);
            statisticsPayment.statistics_Load("Payments", Payment, Resources.icons8_cash_in_hand_48);

        }
    }
}
