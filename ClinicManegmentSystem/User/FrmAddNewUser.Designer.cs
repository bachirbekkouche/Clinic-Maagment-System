namespace ClinicManegmentSystem.User
{
    partial class FrmAddNewUser
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.personCard_Large1 = new ClinicManegmentSystem.UsersControls.PersonCard_Large();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.panel4 = new System.Windows.Forms.Panel();
            this.TxtUserName = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.CBisActive = new System.Windows.Forms.CheckBox();
            this.txtPassword = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.txtConfirmPassword = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.CBisDoctor = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tbDoctor = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.lblDoctor = new System.Windows.Forms.Label();
            this.PnlDocor = new System.Windows.Forms.Panel();
            this.CbDoctorList = new System.Windows.Forms.ComboBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label11 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.ChSpeciality = new Bunifu.Framework.UI.BunifuCheckbox();
            this.ChUser = new Bunifu.Framework.UI.BunifuCheckbox();
            this.ChAppointment = new Bunifu.Framework.UI.BunifuCheckbox();
            this.ChPatient = new Bunifu.Framework.UI.BunifuCheckbox();
            this.ChDoctor = new Bunifu.Framework.UI.BunifuCheckbox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.chAll = new Bunifu.Framework.UI.BunifuCheckbox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.button4 = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.panel4.SuspendLayout();
            this.PnlDocor.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(12, 47);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(941, 369);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.Enter += new System.EventHandler(this.tabControl1_Enter);
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.White;
            this.tabPage1.Controls.Add(this.personCard_Large1);
            this.tabPage1.Controls.Add(this.button2);
            this.tabPage1.Controls.Add(this.button1);
            this.tabPage1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage1.Location = new System.Drawing.Point(4, 27);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(933, 338);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Add Person";
            this.tabPage1.Click += new System.EventHandler(this.tabPage1_Click);
            // 
            // personCard_Large1
            // 
            this.personCard_Large1.BackColor = System.Drawing.Color.White;
            this.personCard_Large1.Location = new System.Drawing.Point(26, 53);
            this.personCard_Large1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.personCard_Large1.Name = "personCard_Large1";
            this.personCard_Large1.Size = new System.Drawing.Size(890, 240);
            this.personCard_Large1.TabIndex = 3;
            // 
            // button2
            // 
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errorProvider1.SetIconAlignment(this.button2, System.Windows.Forms.ErrorIconAlignment.TopLeft);
            this.button2.Image = global::ClinicManegmentSystem.Properties.Resources.icons8_circled_right_32;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button2.Location = new System.Drawing.Point(831, 299);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(83, 34);
            this.button2.TabIndex = 2;
            this.button2.Text = "Next";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(806, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(108, 30);
            this.button1.TabIndex = 1;
            this.button1.Text = "Select Person";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.White;
            this.tabPage2.Controls.Add(this.panel4);
            this.tabPage2.Controls.Add(this.tbDoctor);
            this.tabPage2.Controls.Add(this.lblDoctor);
            this.tabPage2.Controls.Add(this.PnlDocor);
            this.tabPage2.Controls.Add(this.panel3);
            this.tabPage2.Controls.Add(this.panel2);
            this.tabPage2.Location = new System.Drawing.Point(4, 27);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(933, 338);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Add User";
            this.tabPage2.Click += new System.EventHandler(this.tabPage2_Click);
            this.tabPage2.Enter += new System.EventHandler(this.tabPage2_Enter);
            this.tabPage2.MouseUp += new System.Windows.Forms.MouseEventHandler(this.tabPage2_MouseUp);
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.TxtUserName);
            this.panel4.Controls.Add(this.CBisActive);
            this.panel4.Controls.Add(this.txtPassword);
            this.panel4.Controls.Add(this.txtConfirmPassword);
            this.panel4.Controls.Add(this.CBisDoctor);
            this.panel4.Controls.Add(this.label2);
            this.panel4.Controls.Add(this.label4);
            this.panel4.Controls.Add(this.label3);
            this.panel4.Location = new System.Drawing.Point(9, 67);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(431, 232);
            this.panel4.TabIndex = 14;
            // 
            // TxtUserName
            // 
            this.TxtUserName.BorderColorFocused = System.Drawing.Color.Blue;
            this.TxtUserName.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.TxtUserName.BorderColorMouseHover = System.Drawing.Color.Blue;
            this.TxtUserName.BorderThickness = 3;
            this.TxtUserName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TxtUserName.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.TxtUserName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.TxtUserName.isPassword = false;
            this.TxtUserName.Location = new System.Drawing.Point(171, 14);
            this.TxtUserName.Margin = new System.Windows.Forms.Padding(4);
            this.TxtUserName.Name = "TxtUserName";
            this.TxtUserName.Size = new System.Drawing.Size(254, 44);
            this.TxtUserName.TabIndex = 2;
            this.TxtUserName.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.TxtUserName.OnValueChanged += new System.EventHandler(this.TxtUserName_OnValueChanged);
            this.TxtUserName.Enter += new System.EventHandler(this.r);
            this.TxtUserName.Validated += new System.EventHandler(this.TxtUserName_Validated);
            // 
            // CBisActive
            // 
            this.CBisActive.AutoSize = true;
            this.CBisActive.Checked = true;
            this.CBisActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.CBisActive.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CBisActive.Location = new System.Drawing.Point(171, 202);
            this.CBisActive.Name = "CBisActive";
            this.CBisActive.Size = new System.Drawing.Size(90, 27);
            this.CBisActive.TabIndex = 0;
            this.CBisActive.Text = "isActive";
            this.CBisActive.UseVisualStyleBackColor = true;
            // 
            // txtPassword
            // 
            this.txtPassword.BorderColorFocused = System.Drawing.Color.Blue;
            this.txtPassword.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtPassword.BorderColorMouseHover = System.Drawing.Color.Blue;
            this.txtPassword.BorderThickness = 3;
            this.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPassword.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtPassword.isPassword = false;
            this.txtPassword.Location = new System.Drawing.Point(171, 76);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(4);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(254, 44);
            this.txtPassword.TabIndex = 3;
            this.txtPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtPassword.Validated += new System.EventHandler(this.txtPassword_Validated);
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.BorderColorFocused = System.Drawing.Color.Blue;
            this.txtConfirmPassword.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtConfirmPassword.BorderColorMouseHover = System.Drawing.Color.Blue;
            this.txtConfirmPassword.BorderThickness = 3;
            this.txtConfirmPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtConfirmPassword.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtConfirmPassword.isPassword = false;
            this.txtConfirmPassword.Location = new System.Drawing.Point(171, 138);
            this.txtConfirmPassword.Margin = new System.Windows.Forms.Padding(4);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(254, 44);
            this.txtConfirmPassword.TabIndex = 5;
            this.txtConfirmPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtConfirmPassword.OnValueChanged += new System.EventHandler(this.bunifuMetroTextbox3_OnValueChanged);
            this.txtConfirmPassword.Validated += new System.EventHandler(this.txtConfirmPassword_Validated);
            // 
            // CBisDoctor
            // 
            this.CBisDoctor.AutoSize = true;
            this.CBisDoctor.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CBisDoctor.Location = new System.Drawing.Point(329, 202);
            this.CBisDoctor.Name = "CBisDoctor";
            this.CBisDoctor.Size = new System.Drawing.Size(96, 27);
            this.CBisDoctor.TabIndex = 10;
            this.CBisDoctor.Text = "isDoctor";
            this.CBisDoctor.UseVisualStyleBackColor = true;
            this.CBisDoctor.CheckedChanged += new System.EventHandler(this.CBisDoctor_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(13, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 23);
            this.label2.TabIndex = 4;
            this.label2.Text = "UserName";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(13, 152);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(159, 23);
            this.label4.TabIndex = 7;
            this.label4.Text = "Confirm Password";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(13, 88);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(88, 23);
            this.label3.TabIndex = 6;
            this.label3.Text = "Password";
            // 
            // tbDoctor
            // 
            this.tbDoctor.BorderColorFocused = System.Drawing.Color.Blue;
            this.tbDoctor.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.tbDoctor.BorderColorMouseHover = System.Drawing.Color.Blue;
            this.tbDoctor.BorderThickness = 3;
            this.tbDoctor.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbDoctor.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.tbDoctor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.tbDoctor.isPassword = false;
            this.tbDoctor.Location = new System.Drawing.Point(180, 14);
            this.tbDoctor.Margin = new System.Windows.Forms.Padding(4);
            this.tbDoctor.Name = "tbDoctor";
            this.tbDoctor.Size = new System.Drawing.Size(254, 44);
            this.tbDoctor.TabIndex = 13;
            this.tbDoctor.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // lblDoctor
            // 
            this.lblDoctor.AutoSize = true;
            this.lblDoctor.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoctor.ForeColor = System.Drawing.Color.Black;
            this.lblDoctor.Location = new System.Drawing.Point(22, 22);
            this.lblDoctor.Name = "lblDoctor";
            this.lblDoctor.Size = new System.Drawing.Size(65, 23);
            this.lblDoctor.TabIndex = 12;
            this.lblDoctor.Text = "Doctor";
            // 
            // PnlDocor
            // 
            this.PnlDocor.Controls.Add(this.CbDoctorList);
            this.PnlDocor.Location = new System.Drawing.Point(528, 32);
            this.PnlDocor.Name = "PnlDocor";
            this.PnlDocor.Size = new System.Drawing.Size(134, 44);
            this.PnlDocor.TabIndex = 11;
            // 
            // CbDoctorList
            // 
            this.CbDoctorList.FormattingEnabled = true;
            this.CbDoctorList.ItemHeight = 18;
            this.CbDoctorList.Location = new System.Drawing.Point(18, 8);
            this.CbDoctorList.Name = "CbDoctorList";
            this.CbDoctorList.Size = new System.Drawing.Size(99, 26);
            this.CbDoctorList.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.label11);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.ChSpeciality);
            this.panel3.Controls.Add(this.ChUser);
            this.panel3.Controls.Add(this.ChAppointment);
            this.panel3.Controls.Add(this.ChPatient);
            this.panel3.Controls.Add(this.ChDoctor);
            this.panel3.Location = new System.Drawing.Point(714, 108);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(200, 211);
            this.panel3.TabIndex = 9;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(43, 48);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(67, 23);
            this.label11.TabIndex = 11;
            this.label11.Text = "Patient";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(43, 186);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(88, 23);
            this.label9.TabIndex = 9;
            this.label9.Text = "Speciality";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(43, 139);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(47, 23);
            this.label8.TabIndex = 8;
            this.label8.Text = "User";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(43, 94);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(117, 23);
            this.label7.TabIndex = 7;
            this.label7.Text = "Appointment";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(43, 2);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 23);
            this.label6.TabIndex = 6;
            this.label6.Text = "Doctor";
            // 
            // ChSpeciality
            // 
            this.ChSpeciality.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(135)))), ((int)(((byte)(140)))));
            this.ChSpeciality.ChechedOffColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(135)))), ((int)(((byte)(140)))));
            this.ChSpeciality.Checked = false;
            this.ChSpeciality.CheckedOnColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(205)))), ((int)(((byte)(117)))));
            this.ChSpeciality.ForeColor = System.Drawing.Color.White;
            this.ChSpeciality.Location = new System.Drawing.Point(5, 188);
            this.ChSpeciality.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.ChSpeciality.Name = "ChSpeciality";
            this.ChSpeciality.Size = new System.Drawing.Size(20, 20);
            this.ChSpeciality.TabIndex = 5;
            this.ChSpeciality.Tag = "16";
            this.ChSpeciality.OnChange += new System.EventHandler(this.Checkbox_OnChange);
            // 
            // ChUser
            // 
            this.ChUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(135)))), ((int)(((byte)(140)))));
            this.ChUser.ChechedOffColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(135)))), ((int)(((byte)(140)))));
            this.ChUser.Checked = false;
            this.ChUser.CheckedOnColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(205)))), ((int)(((byte)(117)))));
            this.ChUser.ForeColor = System.Drawing.Color.White;
            this.ChUser.Location = new System.Drawing.Point(5, 143);
            this.ChUser.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.ChUser.Name = "ChUser";
            this.ChUser.Size = new System.Drawing.Size(20, 20);
            this.ChUser.TabIndex = 4;
            this.ChUser.Tag = "8";
            this.ChUser.OnChange += new System.EventHandler(this.Checkbox_OnChange);
            // 
            // ChAppointment
            // 
            this.ChAppointment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(135)))), ((int)(((byte)(140)))));
            this.ChAppointment.ChechedOffColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(135)))), ((int)(((byte)(140)))));
            this.ChAppointment.Checked = false;
            this.ChAppointment.CheckedOnColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(205)))), ((int)(((byte)(117)))));
            this.ChAppointment.ForeColor = System.Drawing.Color.White;
            this.ChAppointment.Location = new System.Drawing.Point(5, 97);
            this.ChAppointment.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.ChAppointment.Name = "ChAppointment";
            this.ChAppointment.Size = new System.Drawing.Size(20, 20);
            this.ChAppointment.TabIndex = 3;
            this.ChAppointment.Tag = "4";
            this.ChAppointment.OnChange += new System.EventHandler(this.Checkbox_OnChange);
            // 
            // ChPatient
            // 
            this.ChPatient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(135)))), ((int)(((byte)(140)))));
            this.ChPatient.ChechedOffColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(135)))), ((int)(((byte)(140)))));
            this.ChPatient.Checked = false;
            this.ChPatient.CheckedOnColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(205)))), ((int)(((byte)(117)))));
            this.ChPatient.ForeColor = System.Drawing.Color.White;
            this.ChPatient.Location = new System.Drawing.Point(5, 51);
            this.ChPatient.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.ChPatient.Name = "ChPatient";
            this.ChPatient.Size = new System.Drawing.Size(20, 20);
            this.ChPatient.TabIndex = 2;
            this.ChPatient.Tag = "2";
            this.ChPatient.OnChange += new System.EventHandler(this.Checkbox_OnChange);
            // 
            // ChDoctor
            // 
            this.ChDoctor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(135)))), ((int)(((byte)(140)))));
            this.ChDoctor.ChechedOffColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(135)))), ((int)(((byte)(140)))));
            this.ChDoctor.Checked = false;
            this.ChDoctor.CheckedOnColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(205)))), ((int)(((byte)(117)))));
            this.ChDoctor.ForeColor = System.Drawing.Color.White;
            this.ChDoctor.Location = new System.Drawing.Point(5, 6);
            this.ChDoctor.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.ChDoctor.Name = "ChDoctor";
            this.ChDoctor.Size = new System.Drawing.Size(20, 20);
            this.ChDoctor.TabIndex = 1;
            this.ChDoctor.Tag = "1";
            this.ChDoctor.OnChange += new System.EventHandler(this.Checkbox_OnChange);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Silver;
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.chAll);
            this.panel2.Location = new System.Drawing.Point(714, 49);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(200, 58);
            this.panel2.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(43, 4);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(123, 23);
            this.label5.TabIndex = 5;
            this.label5.Text = "All Permission";
            // 
            // chAll
            // 
            this.chAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(135)))), ((int)(((byte)(140)))));
            this.chAll.ChechedOffColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(135)))), ((int)(((byte)(140)))));
            this.chAll.Checked = false;
            this.chAll.CheckedOnColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(205)))), ((int)(((byte)(117)))));
            this.chAll.ForeColor = System.Drawing.Color.White;
            this.chAll.Location = new System.Drawing.Point(4, 7);
            this.chAll.Margin = new System.Windows.Forms.Padding(4);
            this.chAll.Name = "chAll";
            this.chAll.Size = new System.Drawing.Size(20, 20);
            this.chAll.TabIndex = 0;
            this.chAll.Tag = "-1";
            this.chAll.OnChange += new System.EventHandler(this.chAll_OnChange);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(160)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(965, 42);
            this.panel1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(400, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(165, 29);
            this.label1.TabIndex = 2;
            this.label1.Text = "Add New User";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // button4
            // 
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Image = global::ClinicManegmentSystem.Properties.Resources.icons8_close_32;
            this.button4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button4.Location = new System.Drawing.Point(749, 422);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(83, 34);
            this.button4.TabIndex = 3;
            this.button4.Text = "     Close";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // btnSave
            // 
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = global::ClinicManegmentSystem.Properties.Resources.icons8_save_32;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(847, 422);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(83, 34);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "Save";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // FrmAddNewUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(965, 462);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.tabControl1);
            this.Name = "FrmAddNewUser";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmAddNewUser";
            this.Load += new System.EventHandler(this.FrmAddNewUser_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.PnlDocor.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private Bunifu.Framework.UI.BunifuMetroTextbox txtPassword;
        private Bunifu.Framework.UI.BunifuMetroTextbox TxtUserName;
        private System.Windows.Forms.CheckBox CBisActive;
        public System.Windows.Forms.Label label4;
        public System.Windows.Forms.Label label3;
        private Bunifu.Framework.UI.BunifuMetroTextbox txtConfirmPassword;
        public System.Windows.Forms.Label label2;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel panel3;
        private Bunifu.Framework.UI.BunifuCheckbox ChSpeciality;
        private Bunifu.Framework.UI.BunifuCheckbox ChUser;
        private Bunifu.Framework.UI.BunifuCheckbox ChAppointment;
        private Bunifu.Framework.UI.BunifuCheckbox ChPatient;
        private Bunifu.Framework.UI.BunifuCheckbox ChDoctor;
        private System.Windows.Forms.Panel panel2;
        public System.Windows.Forms.Label label5;
        private Bunifu.Framework.UI.BunifuCheckbox chAll;
        private System.Windows.Forms.Panel PnlDocor;
        private System.Windows.Forms.ComboBox CbDoctorList;
        private System.Windows.Forms.CheckBox CBisDoctor;
        public System.Windows.Forms.Label lblDoctor;
        private Bunifu.Framework.UI.BunifuMetroTextbox tbDoctor;
        public System.Windows.Forms.Label label11;
        public System.Windows.Forms.Label label9;
        public System.Windows.Forms.Label label8;
        public System.Windows.Forms.Label label7;
        public System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel4;
        private UsersControls.PersonCard_Large personCard_Large1;
    }
}