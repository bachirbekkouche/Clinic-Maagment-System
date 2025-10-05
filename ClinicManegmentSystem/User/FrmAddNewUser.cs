using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClinicManegmentSystem.Person;
using ClinicBusinessLayer;

namespace ClinicManegmentSystem.User
{
    public partial class FrmAddNewUser : Form
    {
        public delegate void DataBackEventHandler();
        public event DataBackEventHandler DataBack;
        bool isUserNameExist = false;

        public FrmAddNewUser()
        {
            InitializeComponent();
        }

        

        private void _SetPersonCard_LargeNotEnabale()
        {
            personCard_Large1.lblSetImage.Hide();
            personCard_Large1.LblRemoveImage.Hide();
            personCard_Large1.txtName.Enabled = false;
            personCard_Large1.txtPhone.Enabled = false;
            personCard_Large1.TxtAddress.Enabled = false;
            personCard_Large1.TxtEmail.Enabled = false;
            personCard_Large1.ChFemale.Enabled = false;
            personCard_Large1.ChMale.Enabled = false;
        }

        private void CheckInfoIsComplete()
        {
            if (!string.IsNullOrEmpty(txtPassword.Text) && !string.IsNullOrEmpty(txtConfirmPassword.Text))
            {
                if (int.TryParse(personCard_Large1.lblPersonID.Text, out int _) && (!isUserNameExist) && (int.Parse(txtPassword.Text.ToString()) == int.Parse(txtConfirmPassword.Text.ToString())))
                {
                    btnSave.Enabled = true;
                }
                else
                {
                    btnSave.Enabled = false;

                }
            }
        }

        private int _CalcPermission()
        {
            int Permission = 0;

            if (chAll.Checked)
            {
                return -1;
            }

            foreach (Control control in panel3.Controls)
            {
                if (control is Bunifu.Framework.UI.BunifuCheckbox Checkbox1)
                {
                    if (Checkbox1.Checked)
                    {
                        Permission += int.Parse(Checkbox1.Tag.ToString());
                    }
                }     
            }
            return Permission;
        }

            private void _LoadDoctors()
        {
            DataTable dt = clsDoctor.GetAllDoctors();
            CbDoctorList.Items.Clear();
            CbDoctorList.ResetText();

            foreach (DataRow dr in dt.Rows)
            {
                CbDoctorList.Items.Add(dr["Name"]);
            }

            if (CbDoctorList.Items.Count > 0)
            {
                CbDoctorList.SelectedIndex = 0;

            }
        }
         
        private void Refresh()
        {
            txtConfirmPassword.ResetText();
            txtPassword.ResetText();
            TxtUserName.ResetText();
            personCard_Large1._LoadPersonInfo(-1);
            tbDoctor.ResetText();
            CBisDoctor.Checked = false;
            lblDoctor.Visible = false;
            tbDoctor.Visible = false;
            panel2.Visible = true;
            panel3.Visible = true;

        }

        private void _CheckifAllCheckBoxChaked()
        {
            bool isAllCahked = true;
             

            foreach(Control control in panel3.Controls)
            {
                if (control is Bunifu.Framework.UI.BunifuCheckbox Checkbox1)
                {
                    if (!Checkbox1.Checked)
                    {
                        isAllCahked = false;
                         return;
                    }
                  
                }
            }

            if (isAllCahked)
            {
                chAll.Checked = true;
                
            }
        }

        private void personCard1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmFindPerson findPerson = new FrmFindPerson();

            findPerson.DataBack += FindPersonForm_DataBack;
            findPerson.ShowDialog();
        }

        private void FindPersonForm_DataBack(object sender,int Person_ID)
        {
            if (Person_ID > 0)
            {
                personCard_Large1._LoadPersonInfo(Person_ID);
                CheckInfoIsComplete();
                _SetPersonCard_LargeNotEnabale();
            }
        }

        private void FrmAddNewUser_Load(object sender, EventArgs e)
        {
            btnSave.Enabled = false;
            PnlDocor.Visible = false;

            tbDoctor.Visible = false;
            lblDoctor.Visible = false;

            _SetPersonCard_LargeNotEnabale();
        }

        private void bunifuMetroTextbox3_OnValueChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                errorProvider1.SetError(txtConfirmPassword, "Please Entre Password First");
                txtConfirmPassword.ResetText();
                txtPassword.Focus();
            }
            else
            {
                errorProvider1.SetError(txtConfirmPassword, "");
                CheckInfoIsComplete();

            }
            
        }

        private void txtConfirmPassword_Validated(object sender, EventArgs e)
        {
 
        }

        private void TxtUserName_Validated(object sender, EventArgs e)
        {
            if (clsUser.isUserExist(TxtUserName.Text))
            {
                errorProvider1.SetError(TxtUserName,"This UserName is Already Exist");
                TxtUserName.ResetText();
                TxtUserName.Focus();
                isUserNameExist = true;
            }
            else
            {
                errorProvider1.SetError(TxtUserName, "");

                isUserNameExist = false;
            }
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(tabPage2);
        }

        private void TxtUserName_OnValueChanged(object sender, EventArgs e)
        {

        }

        private void personCard1_Load_1(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

    

        private void button4_Click(object sender, EventArgs e)
        {
            DataBack?.Invoke();
            this.Close();
        }

        private void txtPassword_Validated(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                errorProvider1.SetError(txtPassword,"This Field is Required");
                txtPassword.ResetText();
                txtPassword.Focus();
            }
            else
            {
                errorProvider1.SetError(txtPassword, "");
                CheckInfoIsComplete();

            }
           
        }

        private void btnSave_Click(object sender, EventArgs e)
        {


            if (!clsUser.CheckIfPersonIsAlreadyUser(int.Parse(personCard_Large1.lblPersonID.Text.ToString())))
            {
                clsUser user = new clsUser();

                user.Password = txtPassword.Text.ToString();
                user.UserName = TxtUserName.Text.ToString();
                //user.Person_ID = Person_ID;
                user.Person_ID = int.Parse(personCard_Large1.lblPersonID.Text.ToString());
                

                if (CBisActive.Checked)
                {
                    user.isActive = 1;
                }
                else
                {
                    user.isActive = 0;
                }


                if (CBisDoctor.Checked)
                {

                    user.Doctor_ID = clsDoctor.GetDoctorIDbyName(tbDoctor.Text);

                    if (user.Doctor_ID == 0)
                    {
                        if (MessageBox.Show($"{personCard_Large1.txtName.Text} is Not a Doctor", "", MessageBoxButtons.OK, MessageBoxIcon.Error) == DialogResult.OK)
                        {
                            CBisDoctor.Checked = false;
                            return;
                        }

                    }
                    user.Permission = -1;
                }
                else
                {
                    user.Doctor_ID = -1;
                    user.Permission = _CalcPermission();
                }

                if (user.Save())
                {
                    if (MessageBox.Show("User Added Successfully", "Add User", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                    {
                        Refresh();
                    }

                }
                else
                {
                    if (MessageBox.Show("User Dont't Added Successfully", "Add User", MessageBoxButtons.OK, MessageBoxIcon.Error) == DialogResult.OK)
                    {
                        Refresh();
                    }
                }
            }
            else
            {

                if (MessageBox.Show($"Person With ID {personCard_Large1.lblPersonID.Text} is Already User", "Add User", MessageBoxButtons.OK, MessageBoxIcon.Error) == DialogResult.OK)
                {
                    Refresh();

                }
            }
        }

        

        private void tabPage2_Click(object sender, EventArgs e)
        {
            TxtUserName.Focus();
        }

        private void r(object sender, EventArgs e)
        {

        }

        private void tabControl1_Enter(object sender, EventArgs e)
        {
             
        }

        private void tabPage2_Enter(object sender, EventArgs e)
        {
            TxtUserName.Focus();
        }

        private void tabPage2_MouseUp(object sender, MouseEventArgs e)
        {
            TxtUserName.Focus();

        }

        private void txtPassword_OnValueChanged(object sender, EventArgs e)
        {

        }

        private void CBisDoctor_CheckedChanged(object sender, EventArgs e)
        {
            if (CBisDoctor.Checked)
            {

                panel2.Visible = false;
                panel3.Visible = false;
                lblDoctor.Visible = true;
                lblDoctor.Location = new Point(22, 53);
                tbDoctor.Visible = true;
                tbDoctor.Location = new Point(177, 45);
                tbDoctor.Text = personCard_Large1.txtName.Text;
                panel4.Location = new Point(6, 100);


                //PnlDocor.Location = new Point(650, 12);
                //PnlDocor.Visible = true;
                //lblDoctor.Location = new Point(539, 34);
                //lblDoctor.Visible = true;
                //panel2.Visible = false;
                //panel3.Visible = false;
                //_LoadDoctors();
            }
            else
            {

                //PnlDocor.Visible = false;
                //lblDoctor.Visible = false;
                //CbDoctorList.Items.Clear();


                panel4.Location = new Point(9, 67);               
                lblDoctor.Visible = false;
                tbDoctor.Visible = false;
                panel2.Visible = true;
                panel3.Visible = true;
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void chAll_OnChange(object sender, EventArgs e)
        {

             
                foreach (Control control in panel3.Controls)
                {

                if (control is Bunifu.Framework.UI.BunifuCheckbox Checkbox1) {

                    if (chAll.Checked)
                    {
                         Checkbox1.Checked=true;
                        //Checkbox1.Checked = chAll.Checked;
                    }
                  
                       
                   
                }
            }
            
        }

        private void Checkbox_OnChange(object sender, EventArgs e)
        {
            Bunifu.Framework.UI.BunifuCheckbox ch = (Bunifu.Framework.UI.BunifuCheckbox)sender;
            if (!ch.Checked)
            {
                chAll.Checked=false;
            }

            _CheckifAllCheckBoxChaked();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
