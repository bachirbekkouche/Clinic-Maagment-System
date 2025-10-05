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
using ClinicManegmentSystem.Presciption;
using ClinicManegmentSystem.DoctorAppointment;
namespace ClinicManegmentSystem.DoctorAppointment
{
    public partial class FrmMedicalRecord : Form
    {

        ManegeDoctoreAppointment.enMode _Mode;
        int Appoitment_ID = 0;

        public FrmMedicalRecord(int AppoitmentID, string PatientName, ManegeDoctoreAppointment.enMode mode)
        {
            InitializeComponent();
            LblPatientName.Text = PatientName;
            this.Appoitment_ID = AppoitmentID;
            this._Mode = mode;
        }

        private void _Refresh()
        {
            tbDescription.ResetText();
            tbDiagnosis.ResetText();
            tbAdditionelNote1.ResetText();
        }

        private void _ShowMedicalRecordInfo()
        {
            clsMedicalRecord medicalRecord = clsMedicalRecord.Find(clsAppointment.Find(Appoitment_ID).MedicalRecordID);
            tbAdditionelNote1.Text = medicalRecord.AdditionalNotes;
            tbDescription.Text = medicalRecord.VisitDescription;
            tbDiagnosis.Text = medicalRecord.Diagnosis;
        }
        private void _AddNewMedicalRecord()
        {
            int MedicalRecordID = clsMedicalRecord._AddNewMedicalRecord(tbDescription.Text, tbDiagnosis.Text, tbAdditionelNote1.Text);
            if (MedicalRecordID != -1)
            {
                clsAppointment.AddMedicalRecordIdToAppointmentTable(Appoitment_ID, MedicalRecordID);
                if (MessageBox.Show("Medical Record Added Succsefully,Do you Want to Add Prescription", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    FrmManagePrescription prescription = new FrmManagePrescription(MedicalRecordID, ManegeDoctoreAppointment.enMode.AddMode);
                    prescription.ShowDialog();
                }

            }
            else
            {
                MessageBox.Show("Medical Record Don't Add Succsefully,Try Again", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void _UpdateMedicalRecord()
        {

            clsMedicalRecord medicalRecord = clsMedicalRecord.Find(clsAppointment.Find(Appoitment_ID).MedicalRecordID);
            medicalRecord.VisitDescription = tbDescription.Text;
            medicalRecord.AdditionalNotes = tbAdditionelNote1.Text;
            medicalRecord.Diagnosis = tbDiagnosis.Text;

            if (medicalRecord.Save())
            {
                if (MessageBox.Show("Medical Record Updated Succsefully", "Update", MessageBoxButtons.OK) == DialogResult.OK)
                {
                    _Refresh();
                    if (MessageBox.Show("Do tou Want Also Update Prescription", "Update Prescription", MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        FrmManagePrescription prescription = new FrmManagePrescription(medicalRecord.MedicalRecordID, ManegeDoctoreAppointment.enMode.UpdateMode);
                        prescription.ShowDialog();
                    }

                }

            }
            else
            {
                MessageBox.Show("Medical Record Don't Add Succsefully,Try Again", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (_Mode == ManegeDoctoreAppointment.enMode.AddMode)
            {
                _AddNewMedicalRecord();
            }
            else if (_Mode == ManegeDoctoreAppointment.enMode.UpdateMode)
            {
                _UpdateMedicalRecord();
            }

        }

        private void LblPatientName_Click(object sender, EventArgs e)
        {

        }

        private void tbAdditionelNote_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void FrmMedicalRecord_Load(object sender, EventArgs e)
        {
            if (_Mode == ManegeDoctoreAppointment.enMode.ShowInfoMode)
            {
                btnSave.Visible = false;
                btnShowPrescription.Visible = true;
                btnShowPrescription.Location = new Point(210, 314);
                _ShowMedicalRecordInfo();

            }
            else if(_Mode == ManegeDoctoreAppointment.enMode.UpdateMode)
            {
                btnSave.Visible = true;
                btnShowPrescription.Text = "Update Prescription";
                btnShowPrescription.Visible = true;
                _ShowMedicalRecordInfo();
            }
            else
            {
                btnSave.Visible = true;
                btnShowPrescription.Visible = false;
            }

            
        }

        private void btnShowPrescription_Click(object sender, EventArgs e)
        {
            clsMedicalRecord medicalRecord = clsMedicalRecord.Find(clsAppointment.Find(Appoitment_ID).MedicalRecordID);

            if (_Mode == ManegeDoctoreAppointment.enMode.ShowInfoMode)
            {
                FrmListMedicalinPrescription prescription = new FrmListMedicalinPrescription(medicalRecord.MedicalRecordID);
                prescription.ShowDialog();
            }
            else if (_Mode == ManegeDoctoreAppointment.enMode.UpdateMode)
            {
                FrmManagePrescription prescription = new FrmManagePrescription(medicalRecord.MedicalRecordID, ManegeDoctoreAppointment.enMode.UpdateMode);
                prescription.ShowDialog();
            }

        }
    }
}
