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

namespace ClinicManegmentSystem.Patient
{
    public partial class FrmPatientManage : Form
    {
        public FrmPatientManage()
        {
            InitializeComponent();
        }
        DataTable dt;
        private void GetAllPatients()
        {
            dt = clsPatient.GetAllPatients();
            dataGridView1.DataSource = dt;
            lblPatientCount.Text = "#Records " + dt.Rows.Count.ToString();

        }

        private void _SetIconInContexMenue()
        {
            contextMenuStrip1.Items[1].Image = Properties.Resources.icons8_edit_26;
            contextMenuStrip1.Items[0].Image = Properties.Resources.icons8_waste_26;
        }

        private void FrmPatientManage_Load(object sender, EventArgs e)
        {
            GetAllPatients();
            _SetIconInContexMenue();
            if (dt.Rows.Count > 0)
            {
                dataGridView1.Columns["PatientID"].DisplayIndex = 0;
                dataGridView1.Columns["PersonID"].DisplayIndex = 1;
                dataGridView1.Columns["Name"].DisplayIndex = 2;
                dataGridView1.Columns["DateOfBirth"].DisplayIndex = 3;
                dataGridView1.Columns["Gender"].DisplayIndex = 4;
                dataGridView1.Columns["PhoneNumber"].DisplayIndex = 5;
                dataGridView1.Columns["Email"].DisplayIndex = 6;
                dataGridView1.Columns["Edit"].DisplayIndex = 7;
                dataGridView1.Columns["Delete"].DisplayIndex = 8;
                dataGridView1.Columns["Address"].DisplayIndex = 9;


                dataGridView1.Columns["PersonID"].Visible = false;
                dataGridView1.Columns["Address"].Visible = false;
                // dataGridView1.Columns["Email"].Visible = false;


                dataGridView1.Columns["PatientID"].Width = dataGridView1.Width / 10;
                dataGridView1.Columns["Name"].Width = dataGridView1.Width / 6;
                dataGridView1.Columns["DateOfBirth"].Width = dataGridView1.Width / 9;
                dataGridView1.Columns["Gender"].Width = dataGridView1.Width / 12;
                dataGridView1.Columns["PhoneNumber"].Width = dataGridView1.Width / 7;
                dataGridView1.Columns["Email"].Width = dataGridView1.Width / 5;
                dataGridView1.Columns["Edit"].Width = dataGridView1.Width / 11;
                //dataGridView1.Columns["Delete"].Width = dataGridView1.Width / 11;
            }

            comboBox1.SelectedIndex = 0;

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
            GetAllPatients();
        }

        private void deletePatientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (clsPatient.DeletePatient(int.Parse(dataGridView1.CurrentRow.Cells["PatientID"].Value.ToString())))
            {
                if (MessageBox.Show("Patient Deleted Successefully", "Delete Patient", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                {
                    dataGridView1.DataSource = clsPatient.GetAllPatients();
                }
            }
            else
            {
                MessageBox.Show("Sorry this Patient We Can't To delete him", "Delete Patient", MessageBoxButtons.OK, MessageBoxIcon.Error);


            }

        }

        private void updatePatientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAddNewPatient updatedPatient=new FrmAddNewPatient(int.Parse(dataGridView1.CurrentRow.Cells["PersonID"].Value.ToString()));
            updatedPatient.ShowDialog();
            dataGridView1.DataSource = clsPatient.GetAllPatients();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                if (MessageBox.Show($"Are You Sure To Update Doctor {dataGridView1.CurrentRow.Cells["Name"].Value.ToString()}", "Update Doctor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    FrmAddNewPatient updatedPatient = new FrmAddNewPatient(int.Parse(dataGridView1.CurrentRow.Cells["PersonID"].Value.ToString()));
                    updatedPatient.ShowDialog();
                    dataGridView1.DataSource = clsPatient.GetAllPatients();
                }
            }
            else if (e.ColumnIndex == 1)
            {
                if (MessageBox.Show($"Are You Sure To Update Doctor {dataGridView1.CurrentRow.Cells["Name"].Value.ToString()}", "Update Doctor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    if (clsPatient.DeletePatient(int.Parse(dataGridView1.CurrentRow.Cells["PatientID"].Value.ToString())))
                    {
                        if (MessageBox.Show("Patient Deleted Successefully", "Delete Patient", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                        {
                            dataGridView1.DataSource = clsPatient.GetAllPatients();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Sorry this Patient We Can't To delete him", "Delete Patient", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }

                }

            }
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
