namespace ClinicManegmentSystem.User
{
    partial class FmChangePassword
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
            this.txtCurrentPassword = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.txtNewPassword = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.stxtConfirmPassword = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button4 = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.CurrentPassword = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.NewPassword = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.ConfirmPassword = new Bunifu.Framework.UI.BunifuMetroTextbox();
            this.userDetails2 = new ClinicManegmentSystem.UsersControls.UserDetails();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtCurrentPassword
            // 
            this.txtCurrentPassword.BorderColorFocused = System.Drawing.Color.Blue;
            this.txtCurrentPassword.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtCurrentPassword.BorderColorMouseHover = System.Drawing.Color.Blue;
            this.txtCurrentPassword.BorderThickness = 3;
            this.txtCurrentPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCurrentPassword.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtCurrentPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtCurrentPassword.isPassword = false;
            this.txtCurrentPassword.Location = new System.Drawing.Point(149, 301);
            this.txtCurrentPassword.Margin = new System.Windows.Forms.Padding(4);
            this.txtCurrentPassword.Name = "txtCurrentPassword";
            this.txtCurrentPassword.Size = new System.Drawing.Size(284, 37);
            this.txtCurrentPassword.TabIndex = 2;
            this.txtCurrentPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtCurrentPassword.OnValueChanged += new System.EventHandler(this.bunifuMetroTextbox1_OnValueChanged);
            this.txtCurrentPassword.Validated += new System.EventHandler(this.bunifuMetroTextbox1_Validated);
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.BorderColorFocused = System.Drawing.Color.Blue;
            this.txtNewPassword.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtNewPassword.BorderColorMouseHover = System.Drawing.Color.Blue;
            this.txtNewPassword.BorderThickness = 3;
            this.txtNewPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNewPassword.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtNewPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtNewPassword.isPassword = false;
            this.txtNewPassword.Location = new System.Drawing.Point(149, 346);
            this.txtNewPassword.Margin = new System.Windows.Forms.Padding(4);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.Size = new System.Drawing.Size(284, 37);
            this.txtNewPassword.TabIndex = 3;
            this.txtNewPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtNewPassword.Validated += new System.EventHandler(this.txtNewPassword_Validated);
            // 
            // stxtConfirmPassword
            // 
            this.stxtConfirmPassword.BorderColorFocused = System.Drawing.Color.Blue;
            this.stxtConfirmPassword.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.stxtConfirmPassword.BorderColorMouseHover = System.Drawing.Color.Blue;
            this.stxtConfirmPassword.BorderThickness = 3;
            this.stxtConfirmPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.stxtConfirmPassword.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.stxtConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.stxtConfirmPassword.isPassword = false;
            this.stxtConfirmPassword.Location = new System.Drawing.Point(149, 391);
            this.stxtConfirmPassword.Margin = new System.Windows.Forms.Padding(4);
            this.stxtConfirmPassword.Name = "stxtConfirmPassword";
            this.stxtConfirmPassword.Size = new System.Drawing.Size(284, 37);
            this.stxtConfirmPassword.TabIndex = 4;
            this.stxtConfirmPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.stxtConfirmPassword.OnValueChanged += new System.EventHandler(this.stxtConfirmPassword_OnValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(12, 307);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 19);
            this.label1.TabIndex = 5;
            this.label1.Text = "Current Password";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(12, 355);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 19);
            this.label2.TabIndex = 6;
            this.label2.Text = "New Password";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(12, 401);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(138, 19);
            this.label3.TabIndex = 7;
            this.label3.Text = "Confirm Password";
            // 
            // button4
            // 
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Image = global::ClinicManegmentSystem.Properties.Resources.icons8_close_32;
            this.button4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button4.Location = new System.Drawing.Point(443, 440);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(83, 34);
            this.button4.TabIndex = 9;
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
            this.btnSave.Location = new System.Drawing.Point(541, 440);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(83, 34);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "Save";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // CurrentPassword
            // 
            this.CurrentPassword.BorderColorFocused = System.Drawing.Color.Blue;
            this.CurrentPassword.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.CurrentPassword.BorderColorMouseHover = System.Drawing.Color.Blue;
            this.CurrentPassword.BorderThickness = 3;
            this.CurrentPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.CurrentPassword.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.CurrentPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.CurrentPassword.isPassword = false;
            this.CurrentPassword.Location = new System.Drawing.Point(171, 269);
            this.CurrentPassword.Margin = new System.Windows.Forms.Padding(4);
            this.CurrentPassword.Name = "CurrentPassword";
            this.CurrentPassword.Size = new System.Drawing.Size(306, 44);
            this.CurrentPassword.TabIndex = 1;
            this.CurrentPassword.Text = " ";
            this.CurrentPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.CurrentPassword.Validated += new System.EventHandler(this.bunifuMetroTextbox1_Validated);
            // 
            // NewPassword
            // 
            this.NewPassword.BorderColorFocused = System.Drawing.Color.Blue;
            this.NewPassword.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.NewPassword.BorderColorMouseHover = System.Drawing.Color.Blue;
            this.NewPassword.BorderThickness = 3;
            this.NewPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.NewPassword.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.NewPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.NewPassword.isPassword = false;
            this.NewPassword.Location = new System.Drawing.Point(171, 333);
            this.NewPassword.Margin = new System.Windows.Forms.Padding(4);
            this.NewPassword.Name = "NewPassword";
            this.NewPassword.Size = new System.Drawing.Size(306, 44);
            this.NewPassword.TabIndex = 2;
            this.NewPassword.Text = " ";
            this.NewPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.NewPassword.Validated += new System.EventHandler(this.txtNewPassword_Validated);
            // 
            // ConfirmPassword
            // 
            this.ConfirmPassword.BorderColorFocused = System.Drawing.Color.Blue;
            this.ConfirmPassword.BorderColorIdle = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ConfirmPassword.BorderColorMouseHover = System.Drawing.Color.Blue;
            this.ConfirmPassword.BorderThickness = 3;
            this.ConfirmPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.ConfirmPassword.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.ConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ConfirmPassword.isPassword = false;
            this.ConfirmPassword.Location = new System.Drawing.Point(171, 392);
            this.ConfirmPassword.Margin = new System.Windows.Forms.Padding(4);
            this.ConfirmPassword.Name = "ConfirmPassword";
            this.ConfirmPassword.Size = new System.Drawing.Size(306, 44);
            this.ConfirmPassword.TabIndex = 3;
            this.ConfirmPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // userDetails2
            // 
            this.userDetails2.Location = new System.Drawing.Point(7, 1);
            this.userDetails2.Name = "userDetails2";
            this.userDetails2.Size = new System.Drawing.Size(617, 261);
            this.userDetails2.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Image = global::ClinicManegmentSystem.Properties.Resources.icons8_close_32;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(443, 443);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(83, 34);
            this.button1.TabIndex = 5;
            this.button1.Text = "     Close";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button4_Click);
            // 
            // button2
            // 
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Image = global::ClinicManegmentSystem.Properties.Resources.icons8_save_32;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(541, 443);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(83, 34);
            this.button2.TabIndex = 4;
            this.button2.Text = "Save";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // FmChangePassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(630, 477);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.ConfirmPassword);
            this.Controls.Add(this.NewPassword);
            this.Controls.Add(this.CurrentPassword);
            this.Controls.Add(this.userDetails2);
            this.Name = "FmChangePassword";
            this.Text = "FmChangePassword";
            this.Load += new System.EventHandler(this.FmChangePassword_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private UsersControls.UserDetails userDetails1;
        private Bunifu.Framework.UI.BunifuMetroTextbox txtCurrentPassword;
        private Bunifu.Framework.UI.BunifuMetroTextbox txtNewPassword;
        private Bunifu.Framework.UI.BunifuMetroTextbox stxtConfirmPassword;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private Bunifu.Framework.UI.BunifuMetroTextbox ConfirmPassword;
        private Bunifu.Framework.UI.BunifuMetroTextbox NewPassword;
        private Bunifu.Framework.UI.BunifuMetroTextbox CurrentPassword;
        private UsersControls.UserDetails userDetails2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}