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
using ClinicManegmentSystem.User;

namespace ClinicManegmentSystem.User
{
    public partial class ManageUser : Form
    {

        public enum enType { NormalUser = 0, DoctorUser = 1 };
        private enType Type;
        public ManageUser()
        {
            InitializeComponent();
        }


        public struct stUserInfo
        {
            public int Person_ID;
            public int User_ID;
            public int Password;
            public int Permission;
            public int isActive;
            public string UserName;
            public string Name;


        }

        DataTable dt = new DataTable();
        private void LoadUsersData()
        {
            dt = clsUser.GetAllUsers();
         
            dataGridView1.DataSource = dt;       
            lblUserCount.Text ="#Records "+dt.Rows.Count.ToString();
        }

        private void _SetIconInContexMenue()
        {
            contextMenuStrip1.Items[0].Image = Properties.Resources.icons8_edit_26;
            contextMenuStrip1.Items[1].Image = Properties.Resources.icons8_edit_26;
            contextMenuStrip1.Items[2].Image = Properties.Resources.icons8_waste_26;
        }
        private void ManageUser_Load(object sender, EventArgs e)
        {
            LoadUsersData();
            _SetIconInContexMenue();
            if (dt.Rows.Count > 0)
            {
                dataGridView1.Columns["User_ID"].DisplayIndex = 0;
                dataGridView1.Columns["Person_ID"].DisplayIndex = 1;
                dataGridView1.Columns["Name"].DisplayIndex = 2;
                dataGridView1.Columns["UserName"].DisplayIndex = 3;
                dataGridView1.Columns["Password"].DisplayIndex = 4;
                dataGridView1.Columns["isActive"].DisplayIndex = 5;
                dataGridView1.Columns["Edit"].DisplayIndex = 6;
                dataGridView1.Columns["Delete"].DisplayIndex = 7;
                dataGridView1.Columns["DoctorID"].DisplayIndex = 8;
                dataGridView1.Columns["Permission"].DisplayIndex = 9;


                ////////////////////////////////////////////////////////

                dataGridView1.Columns["User_ID"].Width = dataGridView1.Width / 10;
                dataGridView1.Columns["Name"].Width = dataGridView1.Width / 5;
                dataGridView1.Columns["UserName"].Width = dataGridView1.Width / 6;
                dataGridView1.Columns["Password"].Width = dataGridView1.Width / 7;

                dataGridView1.Columns["Person_ID"].Visible = false;
                dataGridView1.Columns["DoctorID"].Visible = false;
                dataGridView1.Columns["Permission"].Visible = false;
            }
            comboBox1.SelectedIndex = 0;
            ChActive.Hide();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void bunifuMetroTextbox1_OnValueChanged(object sender, EventArgs e)
        {
            DataView UserdataView = dt.DefaultView;
            if (!string.IsNullOrEmpty(bunifuMetroTextbox1.Text)) { 
            switch (comboBox1.SelectedItem.ToString())
            {
                case "User_ID":

                    if (!int.TryParse(bunifuMetroTextbox1.Text, out int _) )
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
                        UserdataView.RowFilter = "User_ID=" + int.Parse(bunifuMetroTextbox1.Text);
                        dataGridView1.DataSource = UserdataView;
                    }

                        break;
                    case "Name":
                        UserdataView.RowFilter = "Name Like '%"+bunifuMetroTextbox1.Text+"%'" ;
                        dataGridView1.DataSource = UserdataView;

                        break;
                }
            }
            else
            {
                dataGridView1.DataSource = clsUser.GetAllUsers();

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmAddNewUser newUser = new FrmAddNewUser();
            //newUser.DataBack += UpdateListUser_DataBack;
            // we don't need Delegation in this case We edd Him if we want to return id or somthing like this
            newUser.ShowDialog();
            LoadUsersData();
        }
      
        private void UpdateListUser_DataBack()
        {
            LoadUsersData();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            stUserInfo userInfo = new stUserInfo();

            if (dataGridView1.CurrentRow.Cells["isActive"].Value.ToString() == "Yes")
            {
                userInfo.isActive = 1;
            }
            else
            {
                userInfo.isActive = 0;
            }
            userInfo.Person_ID = int.Parse(dataGridView1.CurrentRow.Cells["Person_ID"].Value.ToString());
            userInfo.UserName = dataGridView1.CurrentRow.Cells["UserName"].Value.ToString();
            userInfo.Password = int.Parse(dataGridView1.CurrentRow.Cells["Password"].Value.ToString());
            userInfo.Name = dataGridView1.CurrentRow.Cells["Name"].Value.ToString();

            FtmShowUserDetails userDetails = new FtmShowUserDetails(userInfo);
            userDetails.ShowDialog();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 2)
            {
                bunifuMetroTextbox1.Hide();
                ChActive.Show();
                ChActive.SelectedIndex = 0;
            }
            else
            {
                LoadUsersData();
                bunifuMetroTextbox1.Show();
                ChActive.Hide();
            }
        }

        private void ChActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataView UserdataView = dt.DefaultView;

            if (ChActive.SelectedIndex == 0)
            {
                UserdataView.RowFilter = "isActive='Yes'";
                dataGridView1.DataSource = UserdataView;
            }
            else
            {
                UserdataView.RowFilter = "isActive='No'";
                dataGridView1.DataSource = UserdataView;
            }
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            stUserInfo userInfo = new stUserInfo();
            if (dataGridView1.CurrentRow.Cells["isActive"].Value.ToString()=="Yes")
            {
                userInfo.isActive = 1;
            }
            else
            {
                userInfo.isActive = 0;
            }

            userInfo.Person_ID = int.Parse(dataGridView1.CurrentRow.Cells["Person_ID"].Value.ToString());
            userInfo.UserName = dataGridView1.CurrentRow.Cells["UserName"].Value.ToString();
            userInfo.Password = int.Parse(dataGridView1.CurrentRow.Cells["Password"].Value.ToString());
 

            FtmShowUserDetails showUserDetails = new FtmShowUserDetails(userInfo);
            showUserDetails.ShowDialog();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

            stUserInfo userInfo = new stUserInfo();
            if (dataGridView1.CurrentRow.Cells["isActive"].Value.ToString() == "Yes")
            {
                userInfo.isActive = 1;
            }
            else
            {
                userInfo.isActive = 0;
            }
            userInfo.Person_ID = int.Parse(dataGridView1.CurrentRow.Cells["Person_ID"].Value.ToString());
            userInfo.UserName = dataGridView1.CurrentRow.Cells["UserName"].Value.ToString();
            userInfo.Password = int.Parse(dataGridView1.CurrentRow.Cells["Password"].Value.ToString());
            userInfo.User_ID = int.Parse(dataGridView1.CurrentRow.Cells["User_ID"].Value.ToString());
            userInfo.Name = dataGridView1.CurrentRow.Cells["Name"].Value.ToString();
            userInfo.Permission =int.Parse( dataGridView1.CurrentRow.Cells["Permission"].Value.ToString());

            UpdateUser updateUser;
            if (int.TryParse(dataGridView1.CurrentRow.Cells["DoctorID"].Value.ToString(), out int a))
            {
                updateUser = new UpdateUser(userInfo, enType.DoctorUser);
            }
            else
            {
                updateUser = new UpdateUser(userInfo, enType.NormalUser);
            }
            updateUser.DataBack += RefreshUser_DataBack;
            updateUser.ShowDialog();
        }
     

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            stUserInfo userInfo = new stUserInfo();

            if (dataGridView1.CurrentRow.Cells["isActive"].Value.ToString() == "Yes")
            {
                userInfo.isActive = 1;
            }
            else
            {
                userInfo.isActive = 0;
            }
            userInfo.Person_ID = int.Parse(dataGridView1.CurrentRow.Cells["Person_ID"].Value.ToString());
            userInfo.UserName = dataGridView1.CurrentRow.Cells["UserName"].Value.ToString();
            userInfo.Password = int.Parse(dataGridView1.CurrentRow.Cells["Password"].Value.ToString());
            userInfo.User_ID = int.Parse(dataGridView1.CurrentRow.Cells["User_ID"].Value.ToString());

            FmChangePassword changePassword = new FmChangePassword(userInfo);
            changePassword.DataBack += RefreshUser_DataBack;
            changePassword.ShowDialog();
        }


        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                if (MessageBox.Show($"Are You Sure To Update User {dataGridView1.CurrentRow.Cells["Name"].Value.ToString()}", "Update User", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    stUserInfo userInfo = new stUserInfo();

                    if (dataGridView1.CurrentRow.Cells["isActive"].Value.ToString() == "Yes")
                    {
                        userInfo.isActive = 1;
                    }
                    else
                    {
                        userInfo.isActive = 0;
                    }
                    userInfo.Person_ID = int.Parse(dataGridView1.CurrentRow.Cells["Person_ID"].Value.ToString());
                    userInfo.UserName = dataGridView1.CurrentRow.Cells["UserName"].Value.ToString();
                    userInfo.Password = int.Parse(dataGridView1.CurrentRow.Cells["Password"].Value.ToString());
                    userInfo.User_ID = int.Parse(dataGridView1.CurrentRow.Cells["User_ID"].Value.ToString());
                    userInfo.Name = dataGridView1.CurrentRow.Cells["Name"].Value.ToString();
                    userInfo.Permission = int.Parse(dataGridView1.CurrentRow.Cells["Permission"].Value.ToString());

                    UpdateUser updateUser;
                    if (int.TryParse(dataGridView1.CurrentRow.Cells["DoctorID"].Value.ToString(), out int a))
                    {
                        updateUser = new UpdateUser(userInfo, enType.DoctorUser);
                    }
                    else
                    {
                        updateUser = new UpdateUser(userInfo, enType.NormalUser);
                    }
                    updateUser.DataBack += RefreshUser_DataBack;
                    updateUser.ShowDialog();

                }
            }
            else if (e.ColumnIndex == 1)
            {
                if (MessageBox.Show($"Are You Sure To Delete Doctor {dataGridView1.CurrentRow.Cells["Name"].Value.ToString()}", "Delete Doctor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (clsUser.DeleteUser(int.Parse(dataGridView1.CurrentRow.Cells["User_ID"].Value.ToString())))
                    {
                        MessageBox.Show("User Deleted Succsfully", "Delete User", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    else
                    {
                        if (clsUser.DeleteUserBySetActiveEqualFalse(int.Parse(dataGridView1.CurrentRow.Cells["User_ID"].Value.ToString())))
                        {
                            MessageBox.Show("this User has Appointments in his name so he cannot to be Deleted", "Delete User", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            notifyIcon1.BalloonTipText = dataGridView1.CurrentRow.Cells["UserName"].Value.ToString()+" is Not Active Now";
                            notifyIcon1.ShowBalloonTip(30000);
                        }

                    }
                }
                LoadUsersData();
            }
        }

        private void RefreshUser_DataBack(object sender)
        {
            LoadUsersData();
        }
    }
}


