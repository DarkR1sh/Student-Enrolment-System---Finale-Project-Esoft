namespace StudentEnrollmentSystem
{
    partial class SignUp
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblCreate = new System.Windows.Forms.Label();
            this.txtusername = new System.Windows.Forms.TextBox();
            this.txtpassword = new System.Windows.Forms.TextBox();
            this.lblPwdHint = new System.Windows.Forms.Label();
            this.txtfirstname = new System.Windows.Forms.TextBox();
            this.txtlastname = new System.Windows.Forms.TextBox();
            this.txtemail = new System.Windows.Forms.TextBox();
            this.txtmobilenumber = new System.Windows.Forms.TextBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.lblHaveAccount = new System.Windows.Forms.Label();
            this.btnlogin = new System.Windows.Forms.Button();
            this.lblCreateAccount = new System.Windows.Forms.Label();
            this.btnsignup = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblCreate
            //
            this.lblCreate.AutoSize = true;
            this.lblCreate.Font = new System.Drawing.Font("Consolas", 16F, System.Drawing.FontStyle.Bold);
            this.lblCreate.Location = new System.Drawing.Point(40, 30);
            this.lblCreate.Name = "lblCreate";
            this.lblCreate.Size = new System.Drawing.Size(280, 26);
            this.lblCreate.TabIndex = 0;
            this.lblCreate.Text = "Create Your Account";
            //
            // txtusername
            //
            this.txtusername.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtusername.Location = new System.Drawing.Point(40, 80);
            this.txtusername.Name = "txtusername";
            this.txtusername.Size = new System.Drawing.Size(280, 27);
            this.txtusername.TabIndex = 1;
            //
            // txtpassword
            //
            this.txtpassword.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtpassword.Location = new System.Drawing.Point(340, 80);
            this.txtpassword.MaxLength = 8;
            this.txtpassword.Name = "txtpassword";
            this.txtpassword.PasswordChar = '*';
            this.txtpassword.Size = new System.Drawing.Size(280, 27);
            this.txtpassword.TabIndex = 2;
            //
            // lblPwdHint
            //
            this.lblPwdHint.AutoSize = true;
            this.lblPwdHint.ForeColor = System.Drawing.Color.Red;
            this.lblPwdHint.Location = new System.Drawing.Point(430, 110);
            this.lblPwdHint.Name = "lblPwdHint";
            this.lblPwdHint.Size = new System.Drawing.Size(180, 17);
            this.lblPwdHint.TabIndex = 3;
            this.lblPwdHint.Text = "Only 8 Characters Allowed*";
            //
            // txtfirstname
            //
            this.txtfirstname.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtfirstname.Location = new System.Drawing.Point(40, 140);
            this.txtfirstname.Name = "txtfirstname";
            this.txtfirstname.Size = new System.Drawing.Size(580, 27);
            this.txtfirstname.TabIndex = 4;
            //
            // txtlastname
            //
            this.txtlastname.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtlastname.Location = new System.Drawing.Point(40, 190);
            this.txtlastname.Name = "txtlastname";
            this.txtlastname.Size = new System.Drawing.Size(580, 27);
            this.txtlastname.TabIndex = 5;
            //
            // txtemail
            //
            this.txtemail.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtemail.Location = new System.Drawing.Point(40, 240);
            this.txtemail.Name = "txtemail";
            this.txtemail.Size = new System.Drawing.Size(580, 27);
            this.txtemail.TabIndex = 6;
            //
            // txtmobilenumber
            //
            this.txtmobilenumber.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtmobilenumber.Location = new System.Drawing.Point(40, 300);
            this.txtmobilenumber.Name = "txtmobilenumber";
            this.txtmobilenumber.Size = new System.Drawing.Size(280, 27);
            this.txtmobilenumber.TabIndex = 7;
            //
            // dateTimePicker1
            //
            this.dateTimePicker1.Font = new System.Drawing.Font("Consolas", 10F);
            this.dateTimePicker1.Location = new System.Drawing.Point(340, 300);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(280, 27);
            this.dateTimePicker1.TabIndex = 8;
            //
            // lblHaveAccount
            //
            this.lblHaveAccount.AutoSize = true;
            this.lblHaveAccount.Location = new System.Drawing.Point(60, 420);
            this.lblHaveAccount.Name = "lblHaveAccount";
            this.lblHaveAccount.Size = new System.Drawing.Size(160, 17);
            this.lblHaveAccount.TabIndex = 9;
            this.lblHaveAccount.Text = "Already Have an Account?";
            //
            // btnlogin
            //
            this.btnlogin.BackColor = System.Drawing.Color.White;
            this.btnlogin.Location = new System.Drawing.Point(40, 445);
            this.btnlogin.Name = "btnlogin";
            this.btnlogin.Size = new System.Drawing.Size(280, 42);
            this.btnlogin.TabIndex = 10;
            this.btnlogin.Text = "Log In";
            this.btnlogin.UseVisualStyleBackColor = false;
            this.btnlogin.Click += new System.EventHandler(this.btnlogin_Click);
            //
            // lblCreateAccount
            //
            this.lblCreateAccount.AutoSize = true;
            this.lblCreateAccount.Location = new System.Drawing.Point(430, 420);
            this.lblCreateAccount.Name = "lblCreateAccount";
            this.lblCreateAccount.Size = new System.Drawing.Size(120, 17);
            this.lblCreateAccount.TabIndex = 11;
            this.lblCreateAccount.Text = "Create your Account";
            //
            // btnsignup
            //
            this.btnsignup.BackColor = System.Drawing.Color.White;
            this.btnsignup.Location = new System.Drawing.Point(340, 445);
            this.btnsignup.Name = "btnsignup";
            this.btnsignup.Size = new System.Drawing.Size(280, 42);
            this.btnsignup.TabIndex = 12;
            this.btnsignup.Text = "Sign Up";
            this.btnsignup.UseVisualStyleBackColor = false;
            this.btnsignup.Click += new System.EventHandler(this.btnsignup_Click);
            //
            // SignUp
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(150, 200, 230);
            this.ClientSize = new System.Drawing.Size(660, 520);
            this.Controls.Add(this.lblCreate);
            this.Controls.Add(this.txtusername);
            this.Controls.Add(this.txtpassword);
            this.Controls.Add(this.lblPwdHint);
            this.Controls.Add(this.txtfirstname);
            this.Controls.Add(this.txtlastname);
            this.Controls.Add(this.txtemail);
            this.Controls.Add(this.txtmobilenumber);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.lblHaveAccount);
            this.Controls.Add(this.btnlogin);
            this.Controls.Add(this.lblCreateAccount);
            this.Controls.Add(this.btnsignup);
            this.Name = "SignUp";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SignUp";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblCreate;
        private System.Windows.Forms.TextBox txtusername;
        private System.Windows.Forms.TextBox txtpassword;
        private System.Windows.Forms.Label lblPwdHint;
        private System.Windows.Forms.TextBox txtfirstname;
        private System.Windows.Forms.TextBox txtlastname;
        private System.Windows.Forms.TextBox txtemail;
        private System.Windows.Forms.TextBox txtmobilenumber;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label lblHaveAccount;
        private System.Windows.Forms.Button btnlogin;
        private System.Windows.Forms.Label lblCreateAccount;
        private System.Windows.Forms.Button btnsignup;
    }
}
