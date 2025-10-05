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
using ClinicManegmentSystem.Patient;
using ClinicManegmentSystem.Payment;
namespace ClinicManegmentSystem.Appointment
{
    public partial class FrmAddNewAppointment : Form
    {
        int AppointmentID;

        public enum enMode { enAddMode = 0, enUpdateMode };
        enMode _Mode;
        public FrmAddNewAppointment(int Appointment_ID = 0)
        {
            InitializeComponent();

            if (Appointment_ID>0)
            {
                this.AppointmentID = Appointment_ID;
                _Mode = enMode.enUpdateMode;
            }
            else
            {
                _Mode = enMode.enAddMode;
            }

        }

        DataTable dt;
        private void GetAllPatients()
        {
            dt = clsPatient.GetAllPatientsShortInfo();
            dataGridView1.DataSource = dt;
        }

        private void _AddNewAppointment()
        {
            if (!string.IsNullOrEmpty(CbDoctor.Text) && dataGridView1.SelectedRows.Count == 1)
            {

                if (MessageBox.Show($"You choose this Date {dateTimePicker1.Value}", "Date", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {


                    clsAppointment Appointment = new clsAppointment();
                    int Doctor_ID = clsDoctor.GetDoctorIDbyName(CbDoctor.Text);
                    Appointment.DoctorID = Doctor_ID;
                    Appointment.PatientID = int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString());
                    Appointment.AppointmentDateTime = dateTimePicker1.Value;
                    Appointment.AppointmentStatus = cbStatus.SelectedIndex + 1;
                    Appointment.User_ID = UserGlobale.GlobalUser1.User_ID;

                    if (!clsAppointment.isDoctorIsBusy(Doctor_ID, Appointment.AppointmentDateTime))
                    {
                        if (Appointment.Save())
                        {
                            if (MessageBox.Show("Appoitment Added Succsfully,Do you Want To Pay Now", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            {
                                FrmPayment frmPayment = new FrmPayment(Appointment.AppointmentID, _Mode);
                                frmPayment.ShowDialog();
                            }
                            else
                            {
                                return;
                            }
                        }
                    }

                    else
                    {
                        if (MessageBox.Show($"Doctor's appointments are full at {dateTimePicker1.Value.Hour} o'clock", "", MessageBoxButtons.OK, MessageBoxIcon.Error) == DialogResult.OK)
                        {
                            dateTimePicker1.Focus();
                            return;
                        }
                    }
                }
                else
                {
                    dateTimePicker1.Focus();
                    return;
                }
            }
            else
            {
                if (MessageBox.Show("Please Check if You choose Doctor and Patient ", "", MessageBoxButtons.OK, MessageBoxIcon.Question) == DialogResult.OK)
                {

                    tabControl1.SelectTab(tabPage2);

                }
            }
        }


        private void _UpdateAppointment()
        {


            if (!string.IsNullOrEmpty(CbDoctor.Text) && dataGridView1.SelectedRows.Count == 1)
            {

                clsAppointment Appointment = clsAppointment.Find(AppointmentID);
                Appointment.DoctorID = clsDoctor.GetDoctorIDbyName(CbDoctor.Text);
                //Appointment.PatientID = int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString());
                Appointment.PatientID = int.Parse(dataGridView1.SelectedRows[0].Cells[0].Value.ToString());

                Appointment.AppointmentDateTime = dateTimePicker1.Value;
                Appointment.AppointmentStatus = cbStatus.SelectedIndex + 1;

                if (!clsAppointment.isDoctorIsBusy(Appointment.DoctorID, Appointment.AppointmentDateTime))
                {

                
                if (Appointment.Save())
                {
                if (MessageBox.Show("Appoitment Updated Succsfully", "", MessageBoxButtons.OK, MessageBoxIcon.Question) == DialogResult.OK)
                        {
                            if (Appointment.PaymentID != -1)
                            {
                                if (MessageBox.Show("Do you Want To Update Payment Also", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                                {
                                    FrmPayment frmPayment = new FrmPayment(Appointment.AppointmentID, _Mode);
                                    frmPayment.ShowDialog();
                                }
                                else
                                {
                                    return;
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (MessageBox.Show($"Doctor's appointments are full at {dateTimePicker1.Value.Hour} o'clock", "", MessageBoxButtons.OK, MessageBoxIcon.Error) == DialogResult.OK)
                    {
                        dateTimePicker1.Focus();
                        return;
                    }
                }
            }
            else
            {
                if (MessageBox.Show("Please Check if You choose Doctor and Patient ", "", MessageBoxButtons.OK, MessageBoxIcon.Question) == DialogResult.OK)
                {
                
                    tabControl1.SelectTab(tabPage2);

                }
            }
        }

        private void FrmAddNewAppointment_Load(object sender, EventArgs e)
        {
            GetAllPatients();
            dataGridView1.ClearSelection();
            cbStatus.SelectedIndex = 0;
            comboBox1.SelectedIndex = 0;
           
            DataTable dt = clsSpeciality.GetAllSpecialties();

            foreach(DataRow dr in dt.Rows)
            {
                cbSpeciality.Items.Add(dr[1]);
            }
            cbSpeciality.SelectedIndex = 0;

            

        }

        private void cbSpeciality_SelectedIndexChanged(object sender, EventArgs e)
        {
            // this clsDoctor.GetSpecialityID should be in Speciality class
            DataTable dt = clsDoctor.GetDoctorsBySpeciality(clsDoctor.GetSpecialityID(cbSpeciality.SelectedItem.ToString()));
            CbDoctor.Items.Clear();
            CbDoctor.ResetText();

            foreach (DataRow dr in dt.Rows)
            {
                CbDoctor.Items.Add(dr[0]);
            }

            if (CbDoctor.Items.Count>0)
            {
                CbDoctor.SelectedIndex = 0;

            }


        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void bunifuMetroTextbox1_OnValueChanged(object sender, EventArgs e)
        {
            DataView PatientdataView = dt.DefaultView;
            if (!string.IsNullOrEmpty(bunifuMetroTextbox1.Text))
            {
                switch (comboBox1.SelectedIndex)
                {
                    case 0:
                        if (!int.TryParse(bunifuMetroTextbox1.Text, out int a))
                        {
                            if (MessageBox.Show("Please Entre Only a Number", "", MessageBoxButtons.OK, MessageBoxIcon.Error) == DialogResult.OK)
                            {
                                bunifuMetroTextbox1.ResetText();
                                bunifuMetroTextbox1.Focus();
                                return;
                            }
                        }
                        else if (!string.IsNullOrEmpty(bunifuMetroTextbox1.Text))
                        {
                            PatientdataView.RowFilter = "PatientID=" + int.Parse(bunifuMetroTextbox1.Text);
                            dataGridView1.DataSource = PatientdataView;
                        }



                        break;

                    case 1:
                        PatientdataView.RowFilter = "Name Like '%" + bunifuMetroTextbox1.Text + "%'";
                        dataGridView1.DataSource = PatientdataView;

                        break;
                }
            }
            else
            {
                dataGridView1.DataSource = clsPatient.GetAllPatients();

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmAddNewPatient addNewPatient = new FrmAddNewPatient();
            addNewPatient.ShowDialog();
            dataGridView1.DataSource = clsPatient.GetAllPatients();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count>0)
            {
                MessageBox.Show("sds");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
           
        }

        private void button5_Click(object sender, EventArgs e)
        {
         
                tabControl1.SelectTab(tabPage2);
           
           
        }

        private void tabPage2_Enter(object sender, EventArgs e)
        {
           
            
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (_Mode == enMode.enAddMode)
            {
                _AddNewAppointment();
            }
            else
            {
                _UpdateAppointment();

            }
        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }
    }
}
