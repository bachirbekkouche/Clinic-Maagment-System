namespace ClinicManegmentSystem.DoctorAppointment
{
    partial class FrmMedicalRecord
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
            this.label2 = new System.Windows.Forms.Label();
            this.LblPatientName = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tbDiagnosis = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.tbDescription = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.label1 = new System.Windows.Forms.Label();
            this.tbAdditionelNote1 = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.tbAdditionelNote = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.btnShowPrescription = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(199, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(129, 23);
            this.label2.TabIndex = 4;
            this.label2.Text = "Patient Name:";
            // 
            // LblPatientName
            // 
            this.LblPatientName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.LblPatientName.AutoSize = true;
            this.LblPatientName.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblPatientName.ForeColor = System.Drawing.Color.Black;
            this.LblPatientName.Location = new System.Drawing.Point(322, 64);
            this.LblPatientName.Name = "LblPatientName";
            this.LblPatientName.Size = new System.Drawing.Size(46, 23);
            this.LblPatientName.TabIndex = 5;
            this.LblPatientName.Text = "????";
            this.LblPatientName.Click += new System.EventHandler(this.LblPatientName_Click);
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(48, 113);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 23);
            this.label3.TabIndex = 6;
            this.label3.Text = "Diagnosis";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // tbDiagnosis
            // 
            this.tbDiagnosis.BorderColorFocused = System.Drawing.Color.Blue;
            this.tbDiagnosis.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.tbDiagnosis.BorderColorMouseHover = System.Drawing.Color.Blue;
            this.tbDiagnosis.BorderThickness = 3;
            this.tbDiagnosis.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbDiagnosis.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.tbDiagnosis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.tbDiagnosis.isPassword = false;
            this.tbDiagnosis.Location = new System.Drawing.Point(144, 102);
            this.tbDiagnosis.Margin = new System.Windows.Forms.Padding(4);
            this.tbDiagnosis.Name = "tbDiagnosis";
            this.tbDiagnosis.Size = new System.Drawing.Size(330, 44);
            this.tbDiagnosis.TabIndex = 10;
            this.tbDiagnosis.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // tbDescription
            // 
            this.tbDescription.BorderColorFocused = System.Drawing.Color.Blue;
            this.tbDescription.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.tbDescription.BorderColorMouseHover = System.Drawing.Color.Blue;
            this.tbDescription.BorderThickness = 3;
            this.tbDescription.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbDescription.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.tbDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.tbDescription.isPassword = false;
            this.tbDescription.Location = new System.Drawing.Point(144, 159);
            this.tbDescription.Margin = new System.Windows.Forms.Padding(4);
            this.tbDescription.Name = "tbDescription";
            this.tbDescription.Size = new System.Drawing.Size(330, 44);
            this.tbDescription.TabIndex = 12;
            this.tbDescription.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(5, 168);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(142, 23);
            this.label1.TabIndex = 11;
            this.label1.Text = "Visit Description";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // tbAdditionelNote1
            // 
            this.tbAdditionelNote1.BorderColorFocused = System.Drawing.Color.Blue;
            this.tbAdditionelNote1.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.tbAdditionelNote1.BorderColorMouseHover = System.Drawing.Color.Blue;
            this.tbAdditionelNote1.BorderThickness = 3;
            this.tbAdditionelNote1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.tbAdditionelNote1.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.tbAdditionelNote1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.tbAdditionelNote1.isPassword = false;
            this.tbAdditionelNote1.Location = new System.Drawing.Point(144, 216);
            this.tbAdditionelNote1.Margin = new System.Windows.Forms.Padding(4);
            this.tbAdditionelNote1.Name = "tbAdditionelNote1";
            this.tbAdditionelNote1.Size = new System.Drawing.Size(330, 90);
            this.tbAdditionelNote1.TabIndex = 14;
            this.tbAdditionelNote1.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // tbAdditionelNote
            // 
            this.tbAdditionelNote.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.tbAdditionelNote.AutoSize = true;
            this.tbAdditionelNote.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbAdditionelNote.ForeColor = System.Drawing.Color.Black;
            this.tbAdditionelNote.Location = new System.Drawing.Point(5, 254);
            this.tbAdditionelNote.Name = "tbAdditionelNote";
            this.tbAdditionelNote.Size = new System.Drawing.Size(137, 23);
            this.tbAdditionelNote.TabIndex = 13;
            this.tbAdditionelNote.Text = "Additionel Note";
            this.tbAdditionelNote.Click += new System.EventHandler(this.tbAdditionelNote_Click);
            // 
            // btnSave
            // 
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = global::ClinicManegmentSystem.Properties.Resources.icons8_save_32;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(256, 314);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(97, 34);
            this.btnSave.TabIndex = 15;
            this.btnSave.Text = "Save";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(71)))), ((int)(((byte)(160)))));
            this.panel1.Controls.Add(this.label4);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(566, 44);
            this.panel1.TabIndex = 16;
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(196, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(174, 29);
            this.label4.TabIndex = 1;
            this.label4.Text = "Medical Record";
            // 
            // btnShowPrescription
            // 
            this.btnShowPrescription.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowPrescription.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowPrescription.Image = global::ClinicManegmentSystem.Properties.Resources.icons8_save_32;
            this.btnShowPrescription.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnShowPrescription.Location = new System.Drawing.Point(191, 354);
            this.btnShowPrescription.Name = "btnShowPrescription";
            this.btnShowPrescription.Size = new System.Drawing.Size(214, 34);
            this.btnShowPrescription.TabIndex = 17;
            this.btnShowPrescription.Text = "Show Prescription";
            this.btnShowPrescription.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnShowPrescription.UseVisualStyleBackColor = true;
            this.btnShowPrescription.Click += new System.EventHandler(this.btnShowPrescription_Click);
            // 
            // FrmMedicalRecord
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(566, 392);
            this.Controls.Add(this.btnShowPrescription);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.tbAdditionelNote1);
            this.Controls.Add(this.tbAdditionelNote);
            this.Controls.Add(this.tbDescription);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbDiagnosis);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.LblPatientName);
            this.Controls.Add(this.label2);
            this.MaximumSize = new System.Drawing.Size(582, 431);
            this.MinimumSize = new System.Drawing.Size(582, 431);
            this.Name = "FrmMedicalRecord";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmMedicalRecord";
            this.Load += new System.EventHandler(this.FrmMedicalRecord_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.Label LblPatientName;
        public System.Windows.Forms.Label label3;
        private Bunifu.Framework.UI.BunifuMetroTextbox tbDiagnosis;
        private Bunifu.Framework.UI.BunifuMetroTextbox tbDescription;
        public System.Windows.Forms.Label label1;
        private Bunifu.Framework.UI.BunifuMetroTextbox tbAdditionelNote1;
        public System.Windows.Forms.Label tbAdditionelNote;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnShowPrescription;
    }
}