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

namespace ClinicManegmentSystem.specialty
{
    public partial class FrmManageSpecialty : Form
    {
        public FrmManageSpecialty()
        {
            InitializeComponent();
        }

        DataTable dt;
        private void GetAllSpecialities()
        {
            dt = clsSpeciality.GetAllSpecialties();
            dataGridView1.DataSource = dt;
            lblPatientCount.Text = "#Records " + dt.Rows.Count.ToString();

        }
        private void FrmManageSpecialty_Load(object sender, EventArgs e)
        {
            GetAllSpecialities();
            comboBox1.SelectedIndex = 0;
            dataGridView1.Columns[0].HeaderCell.Style.Font = new Font("calibri", 12, FontStyle.Bold);
            dataGridView1.Columns[1].HeaderCell.Style.Font = new Font("calibri", 12, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(113, 199, 236);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;

            dataGridView1.Columns[0].Width = dataGridView1.Width / 3;
            dataGridView1.Columns[1].Width = (dataGridView1.Width / 3)*2;

        }

        private void bunifuMetroTextbox1_OnValueChanged(object sender, EventArgs e)
        {
            DataView SpecialitydataView = dt.DefaultView;

            if (!string.IsNullOrEmpty(bunifuMetroTextbox1.Text))
            {


                switch (comboBox1.SelectedIndex)
                {
                    case 0:

                        if (!int.TryParse(bunifuMetroTextbox1.Text,out int a))
                        {
                            if(MessageBox.Show("Please Entre Only a Number", "", MessageBoxButtons.OK, MessageBoxIcon.Error) ==DialogResult.OK)
                            {
                                bunifuMetroTextbox1.ResetText();
                                bunifuMetroTextbox1.Focus();
                                return;
                            }

                        }
                        else if (!string.IsNullOrEmpty(bunifuMetroTextbox1.Text))
                        {
                             SpecialitydataView.RowFilter = "Speciality_ID=" + int.Parse(bunifuMetroTextbox1.Text);
                            dataGridView1.DataSource = SpecialitydataView;


                        }

                        break;

                    case 1:

                         SpecialitydataView.RowFilter = "Specialty_Name Like '%" + bunifuMetroTextbox1.Text + "%'";
                        dataGridView1.DataSource = SpecialitydataView;
                        break;
                }
            }
            else
            {
                dataGridView1.DataSource= clsSpeciality.GetAllSpecialties();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmAddNewSpeciality addNewSpeciality = new FrmAddNewSpeciality();
            addNewSpeciality.ShowDialog();
            dataGridView1.DataSource = clsSpeciality.GetAllSpecialties();

        }
    }
}
