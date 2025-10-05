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
using ClinicManegmentSystem.Payment;

namespace ClinicManegmentSystem.Appointment
{
    public partial class FrmManageAppointment : Form
    {
    
        public FrmManageAppointment()
        {
            InitializeComponent();
        }

        DataTable dt = new DataTable();
        private void LoadAppointmentData()
        {
            dt = clsAppointment.GetAllAppointments();
            dataGridView1.DataSource = dt;
            lblAppoitmentCount.Text = "#Records " + dt.Rows.Count.ToString();
        }

        private void _SetIconInContexMenue()
        {
            contextMenuStrip1.Items[0].Image = Properties.Resources.icons8_edit_26;
            contextMenuStrip1.Items[1].Image = Properties.Resources.icons8_waste_26;
            contextMenuStrip1.Items[2].Image = Properties.Resources.icons8_edit_26;

            contextMenuStrip2.Items[0].Image = Properties.Resources.icons8_edit_26;
            contextMenuStrip2.Items[1].Image = Properties.Resources.icons8_waste_26;

        }

        private void FrmManageAppointment_Load(object sender, EventArgs e)
        {
            LoadAppointmentData();
            _SetIconInContexMenue();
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
                dataGridView1.Columns["Amount"].DisplayIndex = 6;
                dataGridView1.Columns["Edit"].DisplayIndex = 7;
                dataGridView1.Columns["Delete"].DisplayIndex = 8;
                dataGridView1.Columns["MedicalRecordID"].DisplayIndex = 9;
                dataGridView1.Columns["MedicalRecordID"].Visible = false;

                //////////////////

                dataGridView1.Columns["AppointmentID"].Width = dataGridView1.Width / 9;
                dataGridView1.Columns["Patient Name"].Width = dataGridView1.Width / 6;
                dataGridView1.Columns["Doctor Name"].Width = dataGridView1.Width / 6;
                dataGridView1.Columns["Date"].Width = dataGridView1.Width / 11;
                dataGridView1.Columns["Time"].Width = dataGridView1.Width / 12;
                dataGridView1.Columns["Status"].Width = dataGridView1.Width / 11;
                dataGridView1.Columns["Amount"].Width = dataGridView1.Width / 9;
                dataGridView1.Columns["Edit"].Width = dataGridView1.Width / 12;
                dataGridView1.Columns["Delete"].Width = dataGridView1.Width / 12;
            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           // dataGridView1.DataSource = clsAppointment.GetAllAppointments();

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
                    comboBox2.Visible = false;
                    bunifuMetroTextbox1.Visible = true;
                    break;

                case 3:
                    bunifuMetroTextbox1.Visible = false;
                    comboBox2.Visible = true;                   
                    break;
                case 4:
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

                    case 2:
                        AppointmentView.RowFilter = "[Doctor Name] Like '%" + bunifuMetroTextbox1.Text + "%'";
                        dataGridView1.DataSource = AppointmentView;

                        break;                  
                }
            }
            else
            {
                dataGridView1.DataSource = clsAppointment.GetAllAppointments();

            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataView AppointmentView = dt.DefaultView;
            AppointmentView.RowFilter = "StatusName Like '%" + comboBox2.SelectedItem.ToString() + "%'";
            dataGridView1.DataSource = AppointmentView;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmAddNewAppointment addNewAppointment = new FrmAddNewAppointment();
            addNewAppointment.ShowDialog();
            LoadAppointmentData();
        }

        private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
          

            if (string.IsNullOrEmpty( dataGridView1.CurrentRow.Cells["Amount"].Value.ToString()))
            {
                dataGridView1.ContextMenuStrip = contextMenuStrip1;
            }
            else
            {
                dataGridView1.ContextMenuStrip = contextMenuStrip2;

            }
        }

        private void payAppointmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmPayment frmPayment = new FrmPayment(int.Parse( dataGridView1.CurrentRow.Cells["AppointmentID"].Value.ToString()),FrmAddNewAppointment.enMode.enAddMode);
            frmPayment.ShowDialog();
            dataGridView1.DataSource = clsAppointment.GetAllAppointments();

        }

        private void deleteAppointmentToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void editAppointmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAddNewAppointment updateAppointment = new FrmAddNewAppointment(int.Parse(dataGridView1.CurrentRow.Cells["AppointmentID"].Value.ToString()));
            updateAppointment.ShowDialog();
            dataGridView1.DataSource = clsAppointment.GetAllAppointments();

        }

        private void editAppointmentToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmAddNewAppointment updateAppointment = new FrmAddNewAppointment(int.Parse(dataGridView1.CurrentRow.Cells["AppointmentID"].Value.ToString()));
            updateAppointment.ShowDialog();
            dataGridView1.DataSource = clsAppointment.GetAllAppointments();

        }

        private void deleteAppointmentToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex==0)
            {
                FrmAddNewAppointment updateAppointment = new FrmAddNewAppointment(int.Parse(dataGridView1.CurrentRow.Cells["AppointmentID"].Value.ToString()));
                updateAppointment.ShowDialog();
                LoadAppointmentData();


            }
            else if (e.ColumnIndex == 1)
            {
                if (MessageBox.Show("Are You Sure You Want To Delete This Appointment", "Delete Appointment", MessageBoxButtons.YesNo, MessageBoxIcon.Question)==DialogResult.Yes )
                {

               
                if (int.TryParse(dataGridView1.CurrentRow.Cells["Amount"].Value.ToString(), out int _))
                {

                    MessageBox.Show("We cannot delete this appointment because it is paid", "Delete Appointment", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }
                else if (dataGridView1.CurrentRow.Cells["Status"].Value.ToString() == "Completed")
                {
                    MessageBox.Show("We cannot delete this appointment because it is Completed", "Delete Appointment", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }
                else if (dataGridView1.CurrentRow.Cells["Status"].Value.ToString() == "Confirmed")
                {
                    MessageBox.Show("We cannot delete this appointment because it is Confirmed", "Delete Appointment", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        return;
                    }
                    else if (!string.IsNullOrEmpty(dataGridView1.CurrentRow.Cells["MedicalRecordID"].Value.ToString()))
                    {
                        MessageBox.Show("We cannot delete this appointment because it is Have Medical Record", "Delete Appointment", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        return;
                    }
                    else
                    {
                        if (clsAppointment.DeleteAppointment(int.Parse(dataGridView1.CurrentRow.Cells["AppointmentID"].Value.ToString())))
                    {
                        MessageBox.Show("Appointment Deleted Succefully", "Delete Appointment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                        LoadAppointmentData();
                }
                }

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show(dataGridView1.CurrentRow.Cells["MedicalRecordID"].Value.ToString());
        }
    }
}
