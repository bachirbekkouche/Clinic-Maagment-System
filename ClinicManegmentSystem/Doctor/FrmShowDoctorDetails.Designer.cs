namespace ClinicManegmentSystem.Doctor
{
    partial class FrmShowDoctorDetails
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
            this.personCard1 = new ClinicManegmentSystem.UsersControls.PersonCard();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblSpecialityID = new System.Windows.Forms.Label();
            this.LblSpecialityName = new System.Windows.Forms.Label();
            this.LblDoctorID = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // personCard1
            // 
            this.personCard1.Location = new System.Drawing.Point(3, 6);
            this.personCard1.MaximumSize = new System.Drawing.Size(624, 189);
            this.personCard1.Name = "personCard1";
            this.personCard1.Size = new System.Drawing.Size(624, 189);
            this.personCard1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(12, 249);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(125, 23);
            this.label1.TabIndex = 2;
            this.label1.Text = "Speciality_ID:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(12, 291);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(154, 23);
            this.label2.TabIndex = 3;
            this.label2.Text = "Speciality_Name:";
            // 
            // lblSpecialityID
            // 
            this.lblSpecialityID.AutoSize = true;
            this.lblSpecialityID.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSpecialityID.ForeColor = System.Drawing.Color.Black;
            this.lblSpecialityID.Location = new System.Drawing.Point(193, 249);
            this.lblSpecialityID.Name = "lblSpecialityID";
            this.lblSpecialityID.Size = new System.Drawing.Size(64, 23);
            this.lblSpecialityID.TabIndex = 4;
            this.lblSpecialityID.Text = "??????";
            // 
            // LblSpecialityName
            // 
            this.LblSpecialityName.AutoSize = true;
            this.LblSpecialityName.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblSpecialityName.ForeColor = System.Drawing.Color.Black;
            this.LblSpecialityName.Location = new System.Drawing.Point(193, 291);
            this.LblSpecialityName.Name = "LblSpecialityName";
            this.LblSpecialityName.Size = new System.Drawing.Size(64, 23);
            this.LblSpecialityName.TabIndex = 5;
            this.LblSpecialityName.Text = "??????";
            this.LblSpecialityName.Click += new System.EventHandler(this.LblSpecialityName_Click);
            // 
            // LblDoctorID
            // 
            this.LblDoctorID.AutoSize = true;
            this.LblDoctorID.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblDoctorID.ForeColor = System.Drawing.Color.Black;
            this.LblDoctorID.Location = new System.Drawing.Point(193, 207);
            this.LblDoctorID.Name = "LblDoctorID";
            this.LblDoctorID.Size = new System.Drawing.Size(64, 23);
            this.LblDoctorID.TabIndex = 7;
            this.LblDoctorID.Text = "??????";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(12, 207);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(102, 23);
            this.label4.TabIndex = 6;
            this.label4.Text = "Doctor_ID:";
            // 
            // FrmShowDoctorDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(622, 327);
            this.Controls.Add(this.LblDoctorID);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.LblSpecialityName);
            this.Controls.Add(this.lblSpecialityID);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.personCard1);
            this.Name = "FrmShowDoctorDetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmShowDoctorDetails";
            this.Load += new System.EventHandler(this.FrmShowDoctorDetails_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private UsersControls.PersonCard personCard1;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.Label lblSpecialityID;
        public System.Windows.Forms.Label LblSpecialityName;
        public System.Windows.Forms.Label LblDoctorID;
        public System.Windows.Forms.Label label4;
    }
}