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
namespace ClinicManegmentSystem.Medical_Record
{
    public partial class FrmManageMedicalRecord : Form
    {
        int DoctorID=0;
        public FrmManageMedicalRecord(int DoctorID)
        {
            InitializeComponent();
            this.DoctorID = DoctorID;
        }

        

        DataTable dt = new DataTable();
        private void _Refresh()
        {
            dt = clsMedicalRecord.GetAllMedicalRecords(DoctorID);
            dataGridView1.DataSource = dt;
            lblDoctorsCount.Text = "#Records " + dt.Rows.Count.ToString();
        }

        private void FrmManageMedicalRecord_Load(object sender, EventArgs e)
        {
            _Refresh();
            if (dt.Rows.Count>0) {
                dataGridView1.Columns[0].Width = dataGridView1.Width / 9;
                dataGridView1.Columns[1].Width = dataGridView1.Width / 6;
                dataGridView1.Columns[2].Width = dataGridView1.Width / 6;
                dataGridView1.Columns[3].Width = dataGridView1.Width / 6;
                dataGridView1.Columns[4].Width = dataGridView1.Width / 4;
                //dataGridView1.Columns[5].Width = dataGridView1.Width / 10;
            }
            comboBox1.SelectedIndex = 0; 
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int MedicalRecord_ID = int.Parse(dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString());

            FrmListMedicalinPrescription ListMedical = new FrmListMedicalinPrescription(MedicalRecord_ID);
            //FrmManagePrescription prescription = new FrmManagePrescription(MedicalRecord_ID);
            ListMedical.ShowDialog();

        }

        private void bunifuMetroTextbox1_OnValueChanged(object sender, EventArgs e)
        {
            DataView MedicalRecordView = dt.DefaultView;
            if (!string.IsNullOrEmpty(bunifuMetroTextbox1.Text))
            {
                switch (comboBox1.SelectedItem.ToString())
                {

                    case "Medical Record_ID":

                        if (!int.TryParse(bunifuMetroTextbox1.Text, out int _))
                        {
                            if (MessageBox.Show("Please Entre a Number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error) == DialogResult.OK)
                            {
                                bunifuMetroTextbox1.ResetText();
                                bunifuMetroTextbox1.Focus();
                                return;
                            }
                        }
                        else if (!string.IsNullOrEmpty(bunifuMetroTextbox1.Text))
                        {
                            MedicalRecordView.RowFilter = "ID=" + int.Parse(bunifuMetroTextbox1.Text);
                            dataGridView1.DataSource = MedicalRecordView;
                        }

                        break;

                    case "Patient Name":
                        MedicalRecordView.RowFilter = "Patient Like '%" + bunifuMetroTextbox1.Text + "%'";
                        dataGridView1.DataSource = MedicalRecordView;

                        break;

                    case "Doctor Name":
                        MedicalRecordView.RowFilter = "Doctor Like '%" + bunifuMetroTextbox1.Text + "%'";
                        dataGridView1.DataSource = MedicalRecordView;

                        break;
                }
            }
            else
            {
                _Refresh();

            }
        }
    }
}
