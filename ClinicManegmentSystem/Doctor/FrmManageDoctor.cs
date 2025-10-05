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
    public partial class FrmManageDoctor : Form
    {
        public struct stDoctorInfo
        {
            public int Doctor_ID;
            public int Speciality_ID;
            public string Speciality_Name;

        }

        public FrmManageDoctor()
        {
            InitializeComponent();
        }

        DataTable dt = new DataTable();
        private void LoadDoctorsData()
        {
            dt = clsDoctor.GetAllDoctors();
            dataGridView1.DataSource = dt;
            lblDoctorsCount.Text = "#Records " + dt.Rows.Count.ToString();
        }

        private void _SetIconInContexMenue()
        {
            contextMenuStrip1.Items[0].Image = Properties.Resources.icons8_edit_26;
            contextMenuStrip1.Items[1].Image = Properties.Resources.icons8_edit_26;
            contextMenuStrip1.Items[2].Image = Properties.Resources.icons8_waste_26;
        }

        private void FrmManageDoctor_Load(object sender, EventArgs e)
        {
            LoadDoctorsData();
            _SetIconInContexMenue();
            if (dt.Rows.Count > 0)
            {

            dataGridView1.Columns["DoctorID"].DisplayIndex = 0;
            dataGridView1.Columns["PersonID"].DisplayIndex = 1;
            dataGridView1.Columns["Name"].DisplayIndex = 2;
            dataGridView1.Columns["DateOfBirth"].DisplayIndex = 3;
            dataGridView1.Columns["Gender"].DisplayIndex = 4;
            dataGridView1.Columns["Specialty_Name"].DisplayIndex = 6;
            dataGridView1.Columns["PhoneNumber"].DisplayIndex = 5;
            dataGridView1.Columns["Edit"].DisplayIndex = 7;
            dataGridView1.Columns["Delete"].DisplayIndex = 8;
            dataGridView1.Columns["Address"].DisplayIndex = 9;
            dataGridView1.Columns["Email"].DisplayIndex = 10;
            dataGridView1.Columns["Speciality_ID"].DisplayIndex = 11;
            

            dataGridView1.Columns["PersonID"].Visible = false;
            dataGridView1.Columns["Address"].Visible = false;
            dataGridView1.Columns["Email"].Visible = false;
            dataGridView1.Columns["Speciality_ID"].Visible = false;
          

            ///////////////////////////////////////////////////////////////////////////////////////////
             
                dataGridView1.Columns["DoctorID"].Width = dataGridView1.Width / 9;
                dataGridView1.Columns["Name"].Width = dataGridView1.Width / 5;
                dataGridView1.Columns["DateOfBirth"].Width = dataGridView1.Width / 8;
                dataGridView1.Columns["Gender"].Width = dataGridView1.Width / 13;
                dataGridView1.Columns["Specialty_Name"].Width = dataGridView1.Width / 6;
                dataGridView1.Columns["PhoneNumber"].Width = dataGridView1.Width / 7;
                dataGridView1.Columns["Edit"].Width = dataGridView1.Width / 11;
                dataGridView1.Columns["Delete"].Width = dataGridView1.Width / 11;
            }

            comboBox1.SelectedIndex = 0;

        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {

            clsPerson person = new clsPerson();

            person.PersonID = int.Parse(dataGridView1.CurrentRow.Cells["PersonID"].Value.ToString());
            person.Name = dataGridView1.CurrentRow.Cells["Name"].Value.ToString();
            person.DateOfBirth = (!string.IsNullOrEmpty(dataGridView1.CurrentRow.Cells["DateOfBirth"].Value.ToString())) ? (DateTime)dataGridView1.CurrentRow.Cells["DateOfBirth"].Value : DateTime.Now;
            person.Gender = (!string.IsNullOrEmpty(dataGridView1.CurrentRow.Cells["Gender"].Value.ToString())) ? dataGridView1.CurrentRow.Cells["Gender"].Value.ToString() : " ";
            person.PhoneNumber = (!string.IsNullOrEmpty(dataGridView1.CurrentRow.Cells["PhoneNumber"].Value.ToString())) ? dataGridView1.CurrentRow.Cells["PhoneNumber"].Value.ToString() : " ";
            person.Email = (!string.IsNullOrEmpty(dataGridView1.CurrentRow.Cells["Email"].Value.ToString())) ? dataGridView1.CurrentRow.Cells["Email"].Value.ToString() : " ";
            person.Address = (!string.IsNullOrEmpty(dataGridView1.CurrentRow.Cells["Address"].Value.ToString())) ? dataGridView1.CurrentRow.Cells["Address"].Value.ToString() : " ";

            stDoctorInfo DoctorInfo;

            DoctorInfo.Doctor_ID = int.Parse(dataGridView1.CurrentRow.Cells["DoctorID"].Value.ToString());
            DoctorInfo.Speciality_Name = dataGridView1.CurrentRow.Cells["Specialty_Name"].Value.ToString();
            DoctorInfo.Speciality_ID = int.Parse(dataGridView1.CurrentRow.Cells["Speciality_ID"].Value.ToString());



            FrmShowDoctorDetails showDoctorDetails = new FrmShowDoctorDetails(person, DoctorInfo);
            showDoctorDetails.ShowDialog();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            clsPerson person = new clsPerson();

            person.PersonID = int.Parse(dataGridView1.CurrentRow.Cells["PersonID"].Value.ToString());
            person.Name = dataGridView1.CurrentRow.Cells["Name"].Value.ToString();
            person.DateOfBirth = (!string.IsNullOrEmpty(dataGridView1.CurrentRow.Cells["DateOfBirth"].Value.ToString())) ? (DateTime)dataGridView1.CurrentRow.Cells["DateOfBirth"].Value : DateTime.Now;
            person.Gender = (!string.IsNullOrEmpty(dataGridView1.CurrentRow.Cells["Gender"].Value.ToString())) ? dataGridView1.CurrentRow.Cells["Gender"].Value.ToString() : " ";
            person.PhoneNumber = (!string.IsNullOrEmpty(dataGridView1.CurrentRow.Cells["PhoneNumber"].Value.ToString())) ? dataGridView1.CurrentRow.Cells["PhoneNumber"].Value.ToString() : " ";
            person.Email = (!string.IsNullOrEmpty(dataGridView1.CurrentRow.Cells["Email"].Value.ToString())) ? dataGridView1.CurrentRow.Cells["Email"].Value.ToString() : " ";
            person.Address = (!string.IsNullOrEmpty(dataGridView1.CurrentRow.Cells["Address"].Value.ToString())) ? dataGridView1.CurrentRow.Cells["Address"].Value.ToString() : " ";

            stDoctorInfo DoctorInfo;

            DoctorInfo.Doctor_ID = int.Parse(dataGridView1.CurrentRow.Cells["DoctorID"].Value.ToString());
            DoctorInfo.Speciality_Name = dataGridView1.CurrentRow.Cells["Specialty_Name"].Value.ToString();
            DoctorInfo.Speciality_ID = int.Parse(dataGridView1.CurrentRow.Cells["Speciality_ID"].Value.ToString());



            FrmShowDoctorDetails showDoctorDetails = new FrmShowDoctorDetails(person, DoctorInfo);
            showDoctorDetails.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmAddNewDoctor AddNewDoctor = new FrmAddNewDoctor();
            AddNewDoctor.ShowDialog();
            LoadDoctorsData();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    dataGridView1.DataSource = clsDoctor.GetAllDoctors();
                    bunifuMetroTextbox1.Visible = true;
                    comboBox2.Visible = false;
                    break;

                case 1:

                    bunifuMetroTextbox1.Visible = false;
                    comboBox2.Visible = true;

                    DataTable dt = clsSpeciality.GetAllSpecialties();

                    foreach (DataRow dr in dt.Rows)
                    {
                        comboBox2.Items.Add(dr["Specialty_Name"]);
                    }
                                                 

                    //comboBox2.SelectedIndex = 0;
                    break;
            }

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataView UserdataView = dt.DefaultView;
            UserdataView.RowFilter = "Specialty_Name Like '%" + comboBox2.SelectedItem.ToString() + "%'";
            dataGridView1.DataSource = UserdataView;

        }

        private void bunifuMetroTextbox1_OnValueChanged(object sender, EventArgs e)
        {
            DataView DoctordataView = dt.DefaultView;
            if (!string.IsNullOrEmpty(bunifuMetroTextbox1.Text))
            {
                switch (comboBox1.SelectedItem.ToString())
                {
 
                    //case "Doctor_ID":

                    //    if (!int.TryParse(bunifuMetroTextbox1.Text, out int _))
                    //    {
                    //        if (MessageBox.Show("Please Entre a Number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error) == DialogResult.OK)
                    //        {
                    //            bunifuMetroTextbox1.ResetText();
                    //            bunifuMetroTextbox1.Focus();
                    //            return;
                    //        }
                    //    }
                    //    else if (!string.IsNullOrEmpty(bunifuMetroTextbox1.Text))
                    //    {
                    //        DoctordataView.RowFilter = "DoctorID=" + int.Parse(bunifuMetroTextbox1.Text);
                    //        dataGridView1.DataSource = DoctordataView;
                    //    }

                    //    break;
                    case "Name":
                        DoctordataView.RowFilter = "Name Like '%" + bunifuMetroTextbox1.Text + "%'";
                        dataGridView1.DataSource = DoctordataView;

                        break;
                }
            }
            else
            {
                dataGridView1.DataSource = clsDoctor.GetAllDoctors();

            }
        }

        private void updateDoctorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = int.Parse(dataGridView1.CurrentRow.Cells["PersonID"].Value.ToString());
            int Doctor_ID = int.Parse(dataGridView1.CurrentRow.Cells["DoctorID"].Value.ToString());
            string Speciality_Name = dataGridView1.CurrentRow.Cells["Specialty_Name"].Value.ToString();
            FrmAddNewDoctor AddNewDoctor = new FrmAddNewDoctor(Doctor_ID, Speciality_Name,PersonID);
            AddNewDoctor.ShowDialog();
            LoadDoctorsData();
        }

        private void deleteDoctorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int DoctorID = int.Parse(dataGridView1.CurrentRow.Cells["DoctorID"].Value.ToString());
           if (clsDoctor.DeleteDoctor(DoctorID))
            {
                MessageBox.Show($"Doctor With ID {DoctorID} Deleted Sucssefully");
                LoadDoctorsData();
            }
            else
            {
                MessageBox.Show($"We can to Delete this Doctor ", "Delete Doctor",MessageBoxButtons.OK,MessageBoxIcon.Error);

            }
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
                    int PersonID = int.Parse(dataGridView1.CurrentRow.Cells["PersonID"].Value.ToString());
                    int Doctor_ID = int.Parse(dataGridView1.CurrentRow.Cells["DoctorID"].Value.ToString());
                    string Speciality_Name = dataGridView1.CurrentRow.Cells["Specialty_Name"].Value.ToString();
                    FrmAddNewDoctor AddNewDoctor = new FrmAddNewDoctor(Doctor_ID, Speciality_Name, PersonID);
                    AddNewDoctor.ShowDialog();
                    LoadDoctorsData();
                }
            }
            else if (e.ColumnIndex == 1)
            {
                if (MessageBox.Show($"Are You Sure To Delete Doctor {dataGridView1.CurrentRow.Cells["Name"].Value.ToString()}", "Delete Doctor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {


                    int DoctorID = int.Parse(dataGridView1.CurrentRow.Cells["DoctorID"].Value.ToString());
                    if (clsDoctor.DeleteDoctor(DoctorID))
                    {
                        MessageBox.Show($"Doctor With ID {DoctorID} Deleted Sucssefully");
                        LoadDoctorsData();
                    }
                    else
                    {
                        MessageBox.Show($"We can to Delete this Doctor ", "Delete Doctor", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
                }
            }
        }
    }
}
