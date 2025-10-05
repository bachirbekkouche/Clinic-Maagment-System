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


namespace ClinicManegmentSystem.User
{
    public partial class UpdateUser : Form
    {
        ManageUser.stUserInfo userInfo;
        clsPerson person;

        public delegate void DataBackEventHandler(object sender);
        public event DataBackEventHandler DataBack;

        ManageUser.enType type;
        public UpdateUser(ManageUser.stUserInfo userInfo,ManageUser.enType type)
        {
            InitializeComponent();
           
            this.userInfo= userInfo;
            this.type = type;

        }

        private void GetPersonInfo()
        {
            person = clsPerson.Find(userInfo.Person_ID);
            if(person != null)
            {
                personCard_Large1._LoadPersonInfo(userInfo.Person_ID);

                           
            }
        }

        private void SetPermission()
        {

            if (userInfo.Permission == -1)
            {
                ChAll.Checked = true;
                ChakedAllCheckBox();
                return;
            }

            foreach (Control control in panel1.Controls)
            {
                if (control is Bunifu.Framework.UI.BunifuCheckbox Checkbox1)
                {
                    if (int.Parse(Checkbox1.Tag.ToString()) == (int.Parse(Checkbox1.Tag.ToString()) & userInfo.Permission ))
                    {
                        Checkbox1.Checked = true;
                    }
                }
            }

        }

        private void ChakedAllCheckBox()
        {
            foreach (Control control in panel1.Controls)
            {

                if (control is Bunifu.Framework.UI.BunifuCheckbox Checkbox1)
                {

                    if (ChAll.Checked)
                    {
                        Checkbox1.Checked = true;
                        //Checkbox1.Checked = chAll.Checked;
                    }



                }
            }
        }

        private void CheckInfoIsComplete()
        {
            if (!string.IsNullOrEmpty(TxtUserName.Text) && !string.IsNullOrEmpty(txtPassword.Text) && !string.IsNullOrEmpty(txtConfirmPassword.Text))
            {
                if (int.TryParse(personCard_Large1.lblPersonID.Text, out int _) && (int.Parse(txtPassword.Text.ToString()) == int.Parse(txtConfirmPassword.Text.ToString())))
                {
                    btnSave.Enabled = true;
                }
                else
                {
                    btnSave.Enabled = false;

                }
            }
        }


        private void _CheckifAllCheckBoxChaked()
        {
            bool isAllCahked = true;


            foreach (Control control in panel1.Controls)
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
                ChAll.Checked = true;

            }
        }
        private int _CalcPermission()
        {
            int Permission = 0;

            if (ChAll.Checked)
            {
                return -1;
            }

            foreach (Control control in panel1.Controls)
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


        private void button2_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(tabPage2);
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void UpdateUser_Load(object sender, EventArgs e)
        {
            if (type == ManageUser.enType.DoctorUser)
            {
                tbDoctor.Visible = true;
                tbDoctor.Text = userInfo.Name;
                CBisDoctor.Checked = true;
                panel4.Visible = false;
                panel1.Visible = false;


            }
            else
            {

                lblDoctor.Visible = false;
                tbDoctor.Visible = false;
                //CBisDoctor.Visible = false;
                //chIsActive.Location = new Point(242, 196);
            }


            TxtUserName.Text = userInfo.UserName;
            txtPassword.Text = userInfo.Password.ToString();
            txtConfirmPassword.Text = userInfo.Password.ToString();

            if (userInfo.isActive == 1)
            {
                chIsActive.Checked = true;
            }
            else
            {

                chIsActive.Checked = false;
            }

            GetPersonInfo();
            SetPermission();
            CheckInfoIsComplete();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DataBack?.Invoke(this);
        
            this.Close();
             
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtConfirmPassword.Text)|| string.IsNullOrEmpty(txtPassword.Text) || string.IsNullOrEmpty(TxtUserName.Text))
            {
                if (MessageBox.Show("Please Entre the Required Info") == DialogResult.OK)
                {
                    TxtUserName.Focus();
                }
            }
            else
            {
                person.Name = personCard_Large1.txtName.Text;
                person.Email = personCard_Large1.TxtEmail.Text;
                person.Address = personCard_Large1.TxtAddress.Text;
                person.PhoneNumber = personCard_Large1.txtPhone.Text;
                person.DateOfBirth = personCard_Large1.bunifuDatepicker1.Value;

                person.Image = personCard_Large1.pBImage.ImageLocation;

                if (personCard_Large1.ChMale.Checked)
                {
                    person.Gender = "M";
                }
                else
                {

                    person.Gender = "F";
                }

                // we will update person info and then we upadate user info
                // put in add user we add just user Info because person Info Already Added

                if (person.Save())
                {
                    
                    clsUser user = new clsUser();

                    user.User_ID = userInfo.User_ID;
                    user.UserName = TxtUserName.Text;
                    user.Password = txtPassword.Text;
                    user.Person_ID = person.PersonID;

                    if (chIsActive.Checked)
                    {
                        user.isActive = 1;
                    }
                    else
                    {
                        user.isActive = 0;
                    }

                    if (CBisDoctor.Checked)
                    {
                        // user.Doctor_ID = clsDoctor.GetDoctorIDbyName(CbDoctorList.SelectedItem.ToString());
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

                    if (user._UpdateUser1())
                    {
                        MessageBox.Show($"User  {personCard_Large1.txtName.Text} Updated Succefully", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
   
                    }
                    else
                    {
                        if (MessageBox.Show($"Sorry Try Again", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                        {
                            TxtUserName.Focus();
                        }
                    }
                }
                else
                {
                    if (MessageBox.Show($"Sorry Try Again", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                    {
                        TxtUserName.Focus();
                    }
                }
            }
        }

        private void btnSave_MouseUp(object sender, MouseEventArgs e)
        {
          
        }

        private void btnSave_MouseDown(object sender, MouseEventArgs e)
        {
        
        }

        private void btnSave_MouseClick(object sender, MouseEventArgs e)
        {
          
        }

        private void Checkbox_OnChange(object sender, EventArgs e)
        {

        }

        private void chAll_OnChange(object sender, EventArgs e)
        {

        }

        private void ChSpeciality_OnChange(object sender, EventArgs e)
        {

        }

        private void txtPassword_OnValueChanged(object sender, EventArgs e)
        {
             
        }

        private void txtPassword_Validated(object sender, EventArgs e)
        {
           


            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                errorProvider1.SetError(txtPassword, "This Field is Required");
                txtPassword.ResetText();
                txtPassword.Focus();
            }
            else
            {
                errorProvider1.SetError(txtPassword, "");
                CheckInfoIsComplete();

            }
        }

        private void TxtUserName_Validated(object sender, EventArgs e)
        {
            CheckInfoIsComplete();
        }

        private void txtConfirmPassword_OnValueChanged(object sender, EventArgs e)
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

        private void chIsActive_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void ChAll_OnChange_1(object sender, EventArgs e)
        {
            ChakedAllCheckBox();


        }

        private void CBisDoctor_CheckedChanged(object sender, EventArgs e)
        {
            if (CBisDoctor.Checked)
            {
                panel4.Visible = false;
                panel1.Visible = false;
                tbDoctor.Visible = true;
                tbDoctor.Text = userInfo.Name;
                lblDoctor.Visible = true;
            }
            else
            {

                panel4.Visible = true;
                panel1.Visible = true;
                tbDoctor.Visible = false;
                lblDoctor.Visible = false;
            }

            CheckInfoIsComplete();
        }

        private void txtConfirmPassword_Validated(object sender, EventArgs e)
        {
            
        }

        private void CheckBox_OnChange(object sender, EventArgs e)
        {
            Bunifu.Framework.UI.BunifuCheckbox ch = (Bunifu.Framework.UI.BunifuCheckbox)sender;
            if (!ch.Checked)
            {
                ChAll.Checked = false;
            }

            _CheckifAllCheckBoxChaked();
        }
    }
}
