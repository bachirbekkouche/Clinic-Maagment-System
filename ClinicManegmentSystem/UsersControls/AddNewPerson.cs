using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClinicBusinessLayer;

namespace ClinicManegmentSystem.UsersControls
{
    public partial class AddNewPerson : UserControl
    {
        public AddNewPerson()
        {
            InitializeComponent();
        }

        private void bunifuThinButton21_Click(object sender, EventArgs e)
        {
            clsPerson Person= new clsPerson();

            Person.Name = personCard1.txtName.Text;
            Person.Email = personCard1.TxtEmail.Text;
            Person.Address = personCard1.TxtAddress.Text;
            Person.PhoneNumber = personCard1.txtPhone.Text;
            
            string FinalPath = $"C:\\Users\\دار الحاسوب\\Desktop\\1\\ClinicManegmentSystem\\Resources\\{personCard1.FileName}";
        
            Person.Image = FinalPath;

            File.Copy(personCard1.filePath, FinalPath);
           
            if (personCard1.ChMale.Checked)
            {
                Person.Gender = "M";
            }
            else
            {
                Person.Gender = "F";
            }

            Person.Save();


        }

        private void personCard1_Load(object sender, EventArgs e)
        {

        }

        private void AddNewPerson_Load(object sender, EventArgs e)
        {

        }
    }
}
