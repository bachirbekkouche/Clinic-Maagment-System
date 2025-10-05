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
using ClinicManegmentSystem.DoctorAppointment;

namespace ClinicManegmentSystem.Presciption
{
    public partial class FrmManagePrescription : Form
    {
        ManegeDoctoreAppointment.enMode _Mode;
        int MedicalRecord_ID;

      
        public FrmManagePrescription(int MedicalRecord_ID,ManegeDoctoreAppointment.enMode mode)
        {
            InitializeComponent();
            this.MedicalRecord_ID = MedicalRecord_ID;
            _Mode = mode;
        }

       


        private void _Refresh()
        {
            tbMedicationName.ResetText();
            TbInstruction.ResetText();
            nUdDosage.Value = 0;
            nUdFrequency.Value = 0;
            DtpStart.ResetText();
            DtpEnd.ResetText();
        }

        DataTable dt = new DataTable();
        private void _GetPrescriptionByMedicalRecordID()
        {
            dt = clsPrescription.FindPrescriptionInfoByMedicalRecord_ID(MedicalRecord_ID);
            if (dt.Rows.Count>0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    dataGridView1.Rows.Add(dr["MedicationName"], dr["Dosage"], dr["Frequency"], DateTime.Parse(dr["StartDate"].ToString()).ToString("yyyy/MM/dd"), DateTime.Parse(dr["EndDate"].ToString()).ToString("yyyy/MM/dd"), dr["SpecialInstructions"]);
                }
            }

        }

        private void _AddNewPrescription()
        {
            if (dataGridView1.Rows.Count > 0)
            {
                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    string MedicationName = dataGridView1.Rows[i].Cells[0].Value.ToString();
                    string Dosage = dataGridView1.Rows[i].Cells[1].Value.ToString();
                    string Frequency = dataGridView1.Rows[i].Cells[2].Value.ToString();
                    DateTime StartDate = DateTime.Parse(dataGridView1.Rows[i].Cells[3].Value.ToString());
                    DateTime EndDate = DateTime.Parse(dataGridView1.Rows[i].Cells[4].Value.ToString());
                    string SpecialInstructions = dataGridView1.Rows[i].Cells[5].Value.ToString();
                    int MedicalRecordID = MedicalRecord_ID;

                    if (!clsPrescription._AddNewPrescription1(MedicalRecordID, MedicationName, Dosage, Frequency, StartDate, EndDate, SpecialInstructions))
                    {
                        if (MessageBox.Show("Prescription Don't Added Sucssfully,try Again", " Add Prescription", MessageBoxButtons.OK, MessageBoxIcon.Error) == DialogResult.OK)
                        {
                            tbMedicationName.Focus();
                        }
                    }
                    
                }
                if (MessageBox.Show("Prescription Added Sucssfully", " Add Prescription", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                {
                    dataGridView1.Rows.Clear();
                }
            }
        }


        private bool _DeletePrescriptionByMedicalRecordID()
        {
           return clsPrescription.DeletePrescriptionByMedicalRecordID(MedicalRecord_ID);
        
        }

        private void _UpdatePrescription()
        {
            if (_DeletePrescriptionByMedicalRecordID())
            {
                _AddNewPrescription();
                MessageBox.Show("Prescription Updated Succsfulley", "Update Prescription", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Prescription Don't Updated Succsfulley", "Update Prescription", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmManagePrescription_Load(object sender, EventArgs e)
        {
         

            if (_Mode == ManegeDoctoreAppointment.enMode.UpdateMode)
            {
                _GetPrescriptionByMedicalRecordID();
                
              
            }
          

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_Mode == ManegeDoctoreAppointment.enMode.AddMode)
            {
                _AddNewPrescription();
            }
            else if (_Mode == ManegeDoctoreAppointment.enMode.UpdateMode)
            {
                _UpdatePrescription();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(tbMedicationName.Text, nUdDosage.Value, nUdFrequency.Value, DtpStart.Value.ToString("dd/MM/yyyy"), DtpEnd.Value.ToString("dd/MM/yyyy"), TbInstruction.Text);
            _Refresh();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void deleteMedicalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.dataGridView1.SelectedRows.Count > 0)
            {
                dataGridView1.Rows.RemoveAt(this.dataGridView1.SelectedRows[0].Index);
            }
        }
    }
}
