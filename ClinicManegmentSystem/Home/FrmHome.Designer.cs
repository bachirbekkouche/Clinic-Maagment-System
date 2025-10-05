namespace ClinicManegmentSystem.Home
{
    partial class FrmHome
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
            this.statisticsDoctors = new ClinicManegmentSystem.UsersControls.statistics();
            this.statisticsPatients = new ClinicManegmentSystem.UsersControls.statistics();
            this.statisticsUsers = new ClinicManegmentSystem.UsersControls.statistics();
            this.statisticsPayment = new ClinicManegmentSystem.UsersControls.statistics();
            this.statisticsSpeciality = new ClinicManegmentSystem.UsersControls.statistics();
            this.statisticsAppoitment = new ClinicManegmentSystem.UsersControls.statistics();
            this.SuspendLayout();
            // 
            // statisticsDoctors
            // 
            this.statisticsDoctors.Location = new System.Drawing.Point(87, 15);
            this.statisticsDoctors.Name = "statisticsDoctors";
            this.statisticsDoctors.Size = new System.Drawing.Size(200, 170);
            this.statisticsDoctors.TabIndex = 0;
            // 
            // statisticsPatients
            // 
            this.statisticsPatients.Location = new System.Drawing.Point(411, 15);
            this.statisticsPatients.Name = "statisticsPatients";
            this.statisticsPatients.Size = new System.Drawing.Size(200, 170);
            this.statisticsPatients.TabIndex = 1;
            // 
            // statisticsUsers
            // 
            this.statisticsUsers.Location = new System.Drawing.Point(735, 15);
            this.statisticsUsers.Name = "statisticsUsers";
            this.statisticsUsers.Size = new System.Drawing.Size(200, 170);
            this.statisticsUsers.TabIndex = 2;
            // 
            // statisticsPayment
            // 
            this.statisticsPayment.Location = new System.Drawing.Point(735, 207);
            this.statisticsPayment.Name = "statisticsPayment";
            this.statisticsPayment.Size = new System.Drawing.Size(200, 170);
            this.statisticsPayment.TabIndex = 5;
            // 
            // statisticsSpeciality
            // 
            this.statisticsSpeciality.Location = new System.Drawing.Point(411, 207);
            this.statisticsSpeciality.Name = "statisticsSpeciality";
            this.statisticsSpeciality.Size = new System.Drawing.Size(200, 170);
            this.statisticsSpeciality.TabIndex = 4;
            // 
            // statisticsAppoitment
            // 
            this.statisticsAppoitment.Location = new System.Drawing.Point(87, 207);
            this.statisticsAppoitment.Name = "statisticsAppoitment";
            this.statisticsAppoitment.Size = new System.Drawing.Size(200, 170);
            this.statisticsAppoitment.TabIndex = 3;
            // 
            // FrmHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1022, 393);
            this.Controls.Add(this.statisticsPayment);
            this.Controls.Add(this.statisticsSpeciality);
            this.Controls.Add(this.statisticsAppoitment);
            this.Controls.Add(this.statisticsUsers);
            this.Controls.Add(this.statisticsPatients);
            this.Controls.Add(this.statisticsDoctors);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmHome";
            this.Text = "FrmHome";
            this.Load += new System.EventHandler(this.FrmHome_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private UsersControls.statistics statisticsDoctors;
        private UsersControls.statistics statisticsPatients;
        private UsersControls.statistics statisticsUsers;
        private UsersControls.statistics statisticsPayment;
        private UsersControls.statistics statisticsSpeciality;
        private UsersControls.statistics statisticsAppoitment;
    }
}