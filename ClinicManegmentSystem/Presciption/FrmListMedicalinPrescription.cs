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

namespace ClinicManegmentSystem.Presciption
{
    public partial class FrmListMedicalinPrescription : Form
    {
        int MedicalRecord_ID;
        public FrmListMedicalinPrescription(int MedicalRecord_ID)
        {
            InitializeComponent();
            this.MedicalRecord_ID = MedicalRecord_ID;
            _GetPrescriptionByMedicalRecordID();
        }

        DataTable dt = new DataTable();
        private void _GetPrescriptionByMedicalRecordID()
        {
            dataGridView1.Rows.Clear();
            dt = clsPrescription.FindPrescriptionInfoByMedicalRecord_ID(MedicalRecord_ID);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    dataGridView1.Rows.Add(dr["MedicationName"], dr["Dosage"], dr["Frequency"], DateTime.Parse(dr["StartDate"].ToString()).ToString("yyyy/MM/dd"), DateTime.Parse(dr["EndDate"].ToString()).ToString("yyyy/MM/dd"), dr["SpecialInstructions"]);
                }
            }
        }

        private void FrmListPrescription_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            FrmManagePrescription UpdatePrescription = new FrmManagePrescription(MedicalRecord_ID, DoctorAppointment.ManegeDoctoreAppointment.enMode.UpdateMode);
            UpdatePrescription.ShowDialog();
            
            _GetPrescriptionByMedicalRecordID();
        }
    }
}
