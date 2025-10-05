namespace ClinicManegmentSystem.User
{
    partial class FtmShowUserDetails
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
            this.userDetails1 = new ClinicManegmentSystem.UsersControls.UserDetails();
            this.SuspendLayout();
            // 
            // userDetails1
            // 
            this.userDetails1.Location = new System.Drawing.Point(2, 8);
            this.userDetails1.Name = "userDetails1";
            this.userDetails1.Size = new System.Drawing.Size(617, 254);
            this.userDetails1.TabIndex = 0;
            this.userDetails1.Load += new System.EventHandler(this.userDetails1_Load);
            // 
            // FtmShowUserDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(618, 274);
            this.Controls.Add(this.userDetails1);
            this.Name = "FtmShowUserDetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FtmShowUserDetails";
            this.Load += new System.EventHandler(this.FtmShowUserDetails_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private UsersControls.UserDetails userDetails1;
    }
}