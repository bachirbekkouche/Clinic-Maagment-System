namespace ClinicManegmentSystem.Patient
{
    partial class FrmAddNewPatient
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAddNewPatient));
            this.btnClose = new Bunifu.Framework.UI.BunifuThinButton2();
            this.btnSaveAdd = new Bunifu.Framework.UI.BunifuThinButton2();
            this.personCard1 = new ClinicManegmentSystem.UsersControls.PersonCard();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.ActiveBorderThickness = 1;
            this.btnClose.ActiveCornerRadius = 20;
            this.btnClose.ActiveFillColor = System.Drawing.Color.SeaGreen;
            this.btnClose.ActiveForecolor = System.Drawing.Color.White;
            this.btnClose.ActiveLineColor = System.Drawing.Color.White;
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnClose.BackgroundImage")));
            this.btnClose.ButtonText = "Close";
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnClose.IdleBorderThickness = 1;
            this.btnClose.IdleCornerRadius = 20;
            this.btnClose.IdleFillColor = System.Drawing.Color.Firebrick;
            this.btnClose.IdleForecolor = System.Drawing.Color.White;
            this.btnClose.IdleLineColor = System.Drawing.Color.SeaGreen;
            this.btnClose.Location = new System.Drawing.Point(429, 180);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(88, 37);
            this.btnClose.TabIndex = 11;
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSaveAdd
            // 
            this.btnSaveAdd.ActiveBorderThickness = 1;
            this.btnSaveAdd.ActiveCornerRadius = 20;
            this.btnSaveAdd.ActiveFillColor = System.Drawing.Color.SeaGreen;
            this.btnSaveAdd.ActiveForecolor = System.Drawing.Color.White;
            this.btnSaveAdd.ActiveLineColor = System.Drawing.Color.White;
            this.btnSaveAdd.BackColor = System.Drawing.Color.White;
            this.btnSaveAdd.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSaveAdd.BackgroundImage")));
            this.btnSaveAdd.ButtonText = "Save";
            this.btnSaveAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveAdd.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveAdd.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnSaveAdd.IdleBorderThickness = 1;
            this.btnSaveAdd.IdleCornerRadius = 20;
            this.btnSaveAdd.IdleFillColor = System.Drawing.Color.SeaGreen;
            this.btnSaveAdd.IdleForecolor = System.Drawing.Color.White;
            this.btnSaveAdd.IdleLineColor = System.Drawing.Color.SeaGreen;
            this.btnSaveAdd.Location = new System.Drawing.Point(525, 180);
            this.btnSaveAdd.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSaveAdd.Name = "btnSaveAdd";
            this.btnSaveAdd.Size = new System.Drawing.Size(88, 37);
            this.btnSaveAdd.TabIndex = 10;
            this.btnSaveAdd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSaveAdd.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // personCard1
            // 
            this.personCard1.Location = new System.Drawing.Point(2, 0);
            this.personCard1.MaximumSize = new System.Drawing.Size(624, 189);
            this.personCard1.Name = "personCard1";
            this.personCard1.Size = new System.Drawing.Size(611, 181);
            this.personCard1.TabIndex = 9;
            // 
            // FrmAddNewPatient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(615, 215);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSaveAdd);
            this.Controls.Add(this.personCard1);
            this.Name = "FrmAddNewPatient";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmAddNewPatient";
            this.Load += new System.EventHandler(this.FrmAddNewPatient_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Bunifu.Framework.UI.BunifuThinButton2 btnClose;
        private Bunifu.Framework.UI.BunifuThinButton2 btnSaveAdd;
        private UsersControls.PersonCard personCard1;
    }
}