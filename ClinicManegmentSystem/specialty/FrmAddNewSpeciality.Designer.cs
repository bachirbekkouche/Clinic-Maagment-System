namespace ClinicManegmentSystem.specialty
{
    partial class FrmAddNewSpeciality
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
            this.button4 = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.LblSpecialityID = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.TxtSpecialityName = new Bunifu.Framework.UI.BunifuMaterialTextbox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // button4
            // 
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Image = global::ClinicManegmentSystem.Properties.Resources.icons8_close_32;
            this.button4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button4.Location = new System.Drawing.Point(203, 224);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(83, 34);
            this.button4.TabIndex = 5;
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
            this.btnSave.Location = new System.Drawing.Point(301, 224);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(83, 34);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Save";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightBlue;
            this.panel1.Controls.Add(this.TxtSpecialityName);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.LblSpecialityID);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(20, 23);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(364, 189);
            this.panel1.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 19);
            this.label1.TabIndex = 7;
            this.label1.Text = "Speciality_ID:";
            // 
            // LblSpecialityID
            // 
            this.LblSpecialityID.AutoSize = true;
            this.LblSpecialityID.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblSpecialityID.Location = new System.Drawing.Point(134, 31);
            this.LblSpecialityID.Name = "LblSpecialityID";
            this.LblSpecialityID.Size = new System.Drawing.Size(41, 19);
            this.LblSpecialityID.TabIndex = 8;
            this.LblSpecialityID.Text = "????";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(127, 19);
            this.label2.TabIndex = 9;
            this.label2.Text = "Speciality Name:";
            // 
            // TxtSpecialityName
            // 
            this.TxtSpecialityName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TxtSpecialityName.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.TxtSpecialityName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.TxtSpecialityName.HintForeColor = System.Drawing.Color.Empty;
            this.TxtSpecialityName.HintText = "";
            this.TxtSpecialityName.isPassword = false;
            this.TxtSpecialityName.LineFocusedColor = System.Drawing.Color.Blue;
            this.TxtSpecialityName.LineIdleColor = System.Drawing.Color.Gray;
            this.TxtSpecialityName.LineMouseHoverColor = System.Drawing.Color.Blue;
            this.TxtSpecialityName.LineThickness = 3;
            this.TxtSpecialityName.Location = new System.Drawing.Point(135, 77);
            this.TxtSpecialityName.Margin = new System.Windows.Forms.Padding(4);
            this.TxtSpecialityName.Name = "TxtSpecialityName";
            this.TxtSpecialityName.Size = new System.Drawing.Size(199, 33);
            this.TxtSpecialityName.TabIndex = 10;
            this.TxtSpecialityName.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // FrmAddNewSpeciality
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(400, 266);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.btnSave);
            this.Name = "FrmAddNewSpeciality";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmAddNewSpeciality";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel panel1;
        private Bunifu.Framework.UI.BunifuMaterialTextbox TxtSpecialityName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label LblSpecialityID;
        private System.Windows.Forms.Label label1;
    }
}