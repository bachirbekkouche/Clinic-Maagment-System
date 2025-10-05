using System;
using System.Data;
using System.Windows.Forms;
using ClinicBusinessLayer;

namespace ClinicManegmentSystem.DoctorAppointment
{
    
    public partial class ManegeDoctoreAppointment : Form
    {
        public enum enMode { AddMode = 0, UpdateMode = 1, ShowInfoMode = 2 };
      
        int Doctor_ID = 0;
        public ManegeDoctoreAppointment(int DoctorID)
        {
            InitializeComponent();
            this.Doctor_ID = DoctorID;        
        }

        DataTable dt = new DataTable();
   
        private void _Refresh()
        {
            dt = clsAppointment.GetDoctorAppointmentsByDoctorID(Doctor_ID);
            dataGridView1.DataSource = dt;
            lblAppoitmentCount.Text = "#Records " + dt.Rows.Count.ToString();
        }

        private void ManegeDoctoreAppointment_Load(object sender, EventArgs e)
        {
            _Refresh();

            comboBox1.SelectedIndex = 0;
            comboBox2.Visible = false;
            if (dt.Rows.Count > 0)
            {
                dataGridView1.Columns["AppointmentID"].DisplayIndex = 0;
                dataGridView1.Columns["Patient Name"].DisplayIndex = 1;
                dataGridView1.Columns["Doctor Name"].DisplayIndex = 2;
                dataGridView1.Columns["Date"].DisplayIndex = 3;
                dataGridView1.Columns["Time"].DisplayIndex = 4;
                dataGridView1.Columns["Status"].DisplayIndex = 5;
                dataGridView1.Columns["MedicalRecordID"].DisplayIndex = 6;


                dataGridView1.Columns[0].Width = dataGridView1.Width / 7;
                dataGridView1.Columns[1].Width = dataGridView1.Width / 5;
                dataGridView1.Columns[2].Width = dataGridView1.Width / 5;
                dataGridView1.Columns[3].Width = dataGridView1.Width / 9;
                dataGridView1.Columns[4].Width = dataGridView1.Width / 11;
                dataGridView1.Columns[5].Width = dataGridView1.Width / 8;

                dataGridView1.ClearSelection();
            }
 
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox1.SelectedIndex)
            {

                case 0:
                    comboBox2.Visible = false;
                    bunifuMetroTextbox1.Visible = true;
                    break;

                case 1:
                    comboBox2.Visible = false;
                    bunifuMetroTextbox1.Visible = true;
                    break;

                case 2:
                    bunifuMetroTextbox1.Visible = false;
                    comboBox2.Visible = true;
                    break;
                case 3:
                    DataView AppointmentView = dt.DefaultView;
                    AppointmentView.RowFilter = "Date = '" + DateTime.Now.Date.ToString("dd-MM-yyyy") + "'";
                    dataGridView1.DataSource = AppointmentView;
                    break;
            }
        }

        private void bunifuMetroTextbox1_OnValueChanged(object sender, EventArgs e)
        {
            DataView AppointmentView = dt.DefaultView;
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
                            AppointmentView.RowFilter = "AppointmentID=" + int.Parse(bunifuMetroTextbox1.Text);
                            dataGridView1.DataSource = AppointmentView;
                        }

                        break;

                    case 1:
                        AppointmentView.RowFilter = "[Patient Name] Like '%" + bunifuMetroTextbox1.Text + "%'";
                        dataGridView1.DataSource = AppointmentView;

                        break;
 
                }
            }
            else
            {
                dataGridView1.DataSource = clsAppointment.GetDoctorAppointmentsByDoctorID(Doctor_ID); 

            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataView AppointmentView = dt.DefaultView;
            AppointmentView.RowFilter = "Status Like '%" + comboBox2.SelectedItem.ToString() + "%'";
            dataGridView1.DataSource = AppointmentView;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _Refresh();
            bunifuMetroTextbox1.ResetText();
            comboBox1.SelectedIndex = 0;
        }

        private void openMedicalRecordsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string PatientName = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            int Appointment_ID = int.Parse( dataGridView1.CurrentRow.Cells[0].Value.ToString());

            FrmMedicalRecord medicalRecord = new FrmMedicalRecord(Appointment_ID, PatientName,enMode.AddMode);
            medicalRecord.ShowDialog();
            _Refresh();
        }

        private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (string.IsNullOrEmpty(dataGridView1.CurrentRow.Cells[6].Value.ToString()))
            {
                dataGridView1.ContextMenuStrip = contextMenuStrip1;
            }
            else
            {
                   dataGridView1.ContextMenuStrip = contextMenuStrip2;
                
            }
        }

        private void hhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string PatientName = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            int Appointment_ID = int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString());

            FrmMedicalRecord medicalRecord = new FrmMedicalRecord(Appointment_ID, PatientName, enMode.UpdateMode);
            medicalRecord.ShowDialog();
        }

        private void medicalRecordDetailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string PatientName = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            int Appointment_ID = int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString());

            FrmMedicalRecord medicalRecord = new FrmMedicalRecord(Appointment_ID, PatientName, enMode.ShowInfoMode);
            medicalRecord.ShowDialog();
        }
    }
}
