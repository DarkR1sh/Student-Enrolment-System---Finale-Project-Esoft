namespace StudentEnrollmentSystem
{
    partial class Student_Registration
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lnkLogout = new System.Windows.Forms.LinkLabel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.lblRegNo = new System.Windows.Forms.Label();
            this.regnocombobox = new System.Windows.Forms.ComboBox();
            this.grpBasic = new System.Windows.Forms.GroupBox();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtfirstname = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtlastname = new System.Windows.Forms.TextBox();
            this.lblDob = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.lblGender = new System.Windows.Forms.Label();
            this.rbmale = new System.Windows.Forms.RadioButton();
            this.rbfemale = new System.Windows.Forms.RadioButton();
            this.grpContact = new System.Windows.Forms.GroupBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtaddress = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtemail = new System.Windows.Forms.TextBox();
            this.lblMobile = new System.Windows.Forms.Label();
            this.txtmobilenumber = new System.Windows.Forms.TextBox();
            this.lblHomePhone = new System.Windows.Forms.Label();
            this.txthomephone = new System.Windows.Forms.TextBox();
            this.grpParent = new System.Windows.Forms.GroupBox();
            this.lblParentName = new System.Windows.Forms.Label();
            this.txtparentname = new System.Windows.Forms.TextBox();
            this.lblNic = new System.Windows.Forms.Label();
            this.txtnic = new System.Windows.Forms.TextBox();
            this.lblContactNumber = new System.Windows.Forms.Label();
            this.txtcontactnumber = new System.Windows.Forms.TextBox();
            this.btnregister = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btnclera = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.lnkExit = new System.Windows.Forms.LinkLabel();
            this.grpBasic.SuspendLayout();
            this.grpContact.SuspendLayout();
            this.grpParent.SuspendLayout();
            this.SuspendLayout();
            //
            // lnkLogout
            //
            this.lnkLogout.AutoSize = true;
            this.lnkLogout.Location = new System.Drawing.Point(20, 15);
            this.lnkLogout.Name = "lnkLogout";
            this.lnkLogout.Size = new System.Drawing.Size(52, 17);
            this.lnkLogout.TabIndex = 0;
            this.lnkLogout.TabStop = true;
            this.lnkLogout.Text = "Logout";
            this.lnkLogout.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkLogout_LinkClicked);
            //
            // lblHeader
            //
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Bold);
            this.lblHeader.Location = new System.Drawing.Point(230, 8);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(330, 32);
            this.lblHeader.TabIndex = 1;
            this.lblHeader.Text = "Skills International";
            //
            // lblFormTitle
            //
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.Location = new System.Drawing.Point(20, 55);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(200, 21);
            this.lblFormTitle.TabIndex = 2;
            this.lblFormTitle.Text = "Student Registration";
            //
            // lblRegNo
            //
            this.lblRegNo.AutoSize = true;
            this.lblRegNo.Location = new System.Drawing.Point(30, 95);
            this.lblRegNo.Name = "lblRegNo";
            this.lblRegNo.Size = new System.Drawing.Size(60, 17);
            this.lblRegNo.TabIndex = 3;
            this.lblRegNo.Text = "Reg No";
            //
            // regnocombobox
            //
            this.regnocombobox.FormattingEnabled = true;
            this.regnocombobox.Location = new System.Drawing.Point(160, 92);
            this.regnocombobox.Name = "regnocombobox";
            this.regnocombobox.Size = new System.Drawing.Size(200, 25);
            this.regnocombobox.TabIndex = 4;
            this.regnocombobox.SelectedIndexChanged += new System.EventHandler(this.regnocombobox_SelectedIndexChanged);
            //
            // grpBasic
            //
            this.grpBasic.Controls.Add(this.lblFirstName);
            this.grpBasic.Controls.Add(this.txtfirstname);
            this.grpBasic.Controls.Add(this.lblLastName);
            this.grpBasic.Controls.Add(this.txtlastname);
            this.grpBasic.Controls.Add(this.lblDob);
            this.grpBasic.Controls.Add(this.dateTimePicker1);
            this.grpBasic.Controls.Add(this.lblGender);
            this.grpBasic.Controls.Add(this.rbmale);
            this.grpBasic.Controls.Add(this.rbfemale);
            this.grpBasic.Location = new System.Drawing.Point(30, 130);
            this.grpBasic.Name = "grpBasic";
            this.grpBasic.Size = new System.Drawing.Size(700, 200);
            this.grpBasic.TabIndex = 5;
            this.grpBasic.TabStop = false;
            this.grpBasic.Text = "Basic details";
            //
            // lblFirstName
            //
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Location = new System.Drawing.Point(20, 35);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(75, 17);
            this.lblFirstName.TabIndex = 0;
            this.lblFirstName.Text = "First Name";
            //
            // txtfirstname
            //
            this.txtfirstname.Location = new System.Drawing.Point(170, 32);
            this.txtfirstname.Name = "txtfirstname";
            this.txtfirstname.Size = new System.Drawing.Size(500, 25);
            this.txtfirstname.TabIndex = 1;
            //
            // lblLastName
            //
            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new System.Drawing.Point(20, 70);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(75, 17);
            this.lblLastName.TabIndex = 2;
            this.lblLastName.Text = "Last Name";
            //
            // txtlastname
            //
            this.txtlastname.Location = new System.Drawing.Point(170, 67);
            this.txtlastname.Name = "txtlastname";
            this.txtlastname.Size = new System.Drawing.Size(500, 25);
            this.txtlastname.TabIndex = 3;
            //
            // lblDob
            //
            this.lblDob.AutoSize = true;
            this.lblDob.Location = new System.Drawing.Point(20, 108);
            this.lblDob.Name = "lblDob";
            this.lblDob.Size = new System.Drawing.Size(97, 17);
            this.lblDob.TabIndex = 4;
            this.lblDob.Text = "Date Of Birth";
            //
            // dateTimePicker1
            //
            this.dateTimePicker1.Location = new System.Drawing.Point(170, 104);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(300, 25);
            this.dateTimePicker1.TabIndex = 5;
            //
            // lblGender
            //
            this.lblGender.AutoSize = true;
            this.lblGender.Location = new System.Drawing.Point(20, 148);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(56, 17);
            this.lblGender.TabIndex = 6;
            this.lblGender.Text = "Gender";
            //
            // rbmale
            //
            this.rbmale.AutoSize = true;
            this.rbmale.Location = new System.Drawing.Point(170, 147);
            this.rbmale.Name = "rbmale";
            this.rbmale.Size = new System.Drawing.Size(55, 21);
            this.rbmale.TabIndex = 7;
            this.rbmale.Text = "Male";
            this.rbmale.UseVisualStyleBackColor = true;
            //
            // rbfemale
            //
            this.rbfemale.AutoSize = true;
            this.rbfemale.Location = new System.Drawing.Point(260, 147);
            this.rbfemale.Name = "rbfemale";
            this.rbfemale.Size = new System.Drawing.Size(73, 21);
            this.rbfemale.TabIndex = 8;
            this.rbfemale.Text = "female";
            this.rbfemale.UseVisualStyleBackColor = true;
            //
            // grpContact
            //
            this.grpContact.Controls.Add(this.lblAddress);
            this.grpContact.Controls.Add(this.txtaddress);
            this.grpContact.Controls.Add(this.lblEmail);
            this.grpContact.Controls.Add(this.txtemail);
            this.grpContact.Controls.Add(this.lblMobile);
            this.grpContact.Controls.Add(this.txtmobilenumber);
            this.grpContact.Controls.Add(this.lblHomePhone);
            this.grpContact.Controls.Add(this.txthomephone);
            this.grpContact.Location = new System.Drawing.Point(30, 340);
            this.grpContact.Name = "grpContact";
            this.grpContact.Size = new System.Drawing.Size(700, 200);
            this.grpContact.TabIndex = 6;
            this.grpContact.TabStop = false;
            this.grpContact.Text = "Contact details";
            //
            // lblAddress
            //
            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new System.Drawing.Point(20, 30);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(58, 17);
            this.lblAddress.TabIndex = 0;
            this.lblAddress.Text = "Address";
            //
            // txtaddress
            //
            this.txtaddress.Location = new System.Drawing.Point(170, 27);
            this.txtaddress.Multiline = true;
            this.txtaddress.Name = "txtaddress";
            this.txtaddress.Size = new System.Drawing.Size(500, 45);
            this.txtaddress.TabIndex = 1;
            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(20, 88);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(42, 17);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Text = "Email";
            //
            // txtemail
            //
            this.txtemail.Location = new System.Drawing.Point(170, 85);
            this.txtemail.Name = "txtemail";
            this.txtemail.Size = new System.Drawing.Size(500, 25);
            this.txtemail.TabIndex = 3;
            //
            // lblMobile
            //
            this.lblMobile.AutoSize = true;
            this.lblMobile.Location = new System.Drawing.Point(20, 128);
            this.lblMobile.Name = "lblMobile";
            this.lblMobile.Size = new System.Drawing.Size(107, 17);
            this.lblMobile.TabIndex = 4;
            this.lblMobile.Text = "Mobile Number";
            //
            // txtmobilenumber
            //
            this.txtmobilenumber.Location = new System.Drawing.Point(170, 125);
            this.txtmobilenumber.Name = "txtmobilenumber";
            this.txtmobilenumber.Size = new System.Drawing.Size(220, 25);
            this.txtmobilenumber.TabIndex = 5;
            //
            // lblHomePhone
            //
            this.lblHomePhone.AutoSize = true;
            this.lblHomePhone.Location = new System.Drawing.Point(430, 128);
            this.lblHomePhone.Name = "lblHomePhone";
            this.lblHomePhone.Size = new System.Drawing.Size(93, 17);
            this.lblHomePhone.TabIndex = 6;
            this.lblHomePhone.Text = "Home Phone";
            //
            // txthomephone
            //
            this.txthomephone.Location = new System.Drawing.Point(540, 125);
            this.txthomephone.Name = "txthomephone";
            this.txthomephone.Size = new System.Drawing.Size(130, 25);
            this.txthomephone.TabIndex = 7;
            //
            // grpParent
            //
            this.grpParent.Controls.Add(this.lblParentName);
            this.grpParent.Controls.Add(this.txtparentname);
            this.grpParent.Controls.Add(this.lblNic);
            this.grpParent.Controls.Add(this.txtnic);
            this.grpParent.Controls.Add(this.lblContactNumber);
            this.grpParent.Controls.Add(this.txtcontactnumber);
            this.grpParent.Location = new System.Drawing.Point(30, 550);
            this.grpParent.Name = "grpParent";
            this.grpParent.Size = new System.Drawing.Size(700, 155);
            this.grpParent.TabIndex = 7;
            this.grpParent.TabStop = false;
            this.grpParent.Text = "Parent details";
            //
            // lblParentName
            //
            this.lblParentName.AutoSize = true;
            this.lblParentName.Location = new System.Drawing.Point(20, 30);
            this.lblParentName.Name = "lblParentName";
            this.lblParentName.Size = new System.Drawing.Size(93, 17);
            this.lblParentName.TabIndex = 0;
            this.lblParentName.Text = "Parent Name";
            //
            // txtparentname
            //
            this.txtparentname.Location = new System.Drawing.Point(170, 27);
            this.txtparentname.Name = "txtparentname";
            this.txtparentname.Size = new System.Drawing.Size(500, 25);
            this.txtparentname.TabIndex = 1;
            //
            // lblNic
            //
            this.lblNic.AutoSize = true;
            this.lblNic.Location = new System.Drawing.Point(20, 70);
            this.lblNic.Name = "lblNic";
            this.lblNic.Size = new System.Drawing.Size(32, 17);
            this.lblNic.TabIndex = 2;
            this.lblNic.Text = "NIC";
            //
            // txtnic
            //
            this.txtnic.Location = new System.Drawing.Point(170, 67);
            this.txtnic.Name = "txtnic";
            this.txtnic.Size = new System.Drawing.Size(500, 25);
            this.txtnic.TabIndex = 3;
            //
            // lblContactNumber
            //
            this.lblContactNumber.AutoSize = true;
            this.lblContactNumber.Location = new System.Drawing.Point(20, 110);
            this.lblContactNumber.Name = "lblContactNumber";
            this.lblContactNumber.Size = new System.Drawing.Size(122, 17);
            this.lblContactNumber.TabIndex = 4;
            this.lblContactNumber.Text = "Contact Number";
            //
            // txtcontactnumber
            //
            this.txtcontactnumber.Location = new System.Drawing.Point(170, 107);
            this.txtcontactnumber.Name = "txtcontactnumber";
            this.txtcontactnumber.Size = new System.Drawing.Size(220, 25);
            this.txtcontactnumber.TabIndex = 5;
            //
            // btnregister
            //
            this.btnregister.Location = new System.Drawing.Point(30, 725);
            this.btnregister.Name = "btnregister";
            this.btnregister.Size = new System.Drawing.Size(130, 38);
            this.btnregister.TabIndex = 8;
            this.btnregister.Text = "Register";
            this.btnregister.UseVisualStyleBackColor = true;
            this.btnregister.Click += new System.EventHandler(this.btnregister_Click);
            //
            // btnupdate
            //
            this.btnupdate.Location = new System.Drawing.Point(175, 725);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(130, 38);
            this.btnupdate.TabIndex = 9;
            this.btnupdate.Text = "Update";
            this.btnupdate.UseVisualStyleBackColor = true;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            //
            // btnclera
            //
            this.btnclera.Location = new System.Drawing.Point(320, 725);
            this.btnclera.Name = "btnclera";
            this.btnclera.Size = new System.Drawing.Size(130, 38);
            this.btnclera.TabIndex = 10;
            this.btnclera.Text = "Clear";
            this.btnclera.UseVisualStyleBackColor = true;
            this.btnclera.Click += new System.EventHandler(this.btnclera_Click);
            //
            // btndelete
            //
            this.btndelete.Location = new System.Drawing.Point(465, 725);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(130, 38);
            this.btndelete.TabIndex = 11;
            this.btndelete.Text = "Delete";
            this.btndelete.UseVisualStyleBackColor = true;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            //
            // lnkExit
            //
            this.lnkExit.AutoSize = true;
            this.lnkExit.Location = new System.Drawing.Point(660, 733);
            this.lnkExit.Name = "lnkExit";
            this.lnkExit.Size = new System.Drawing.Size(29, 20);
            this.lnkExit.TabIndex = 12;
            this.lnkExit.TabStop = true;
            this.lnkExit.Text = "Exit";
            this.lnkExit.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.btnexit_Click);
            //
            // Student_Registration
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(770, 788);
            this.Controls.Add(this.lnkLogout);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblFormTitle);
            this.Controls.Add(this.lblRegNo);
            this.Controls.Add(this.regnocombobox);
            this.Controls.Add(this.grpBasic);
            this.Controls.Add(this.grpContact);
            this.Controls.Add(this.grpParent);
            this.Controls.Add(this.btnregister);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.btnclera);
            this.Controls.Add(this.btndelete);
            this.Controls.Add(this.lnkExit);
            this.Name = "Student_Registration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Student_Registration";
            this.Load += new System.EventHandler(this.Student_Registration_Load);
            this.grpBasic.ResumeLayout(false);
            this.grpBasic.PerformLayout();
            this.grpContact.ResumeLayout(false);
            this.grpContact.PerformLayout();
            this.grpParent.ResumeLayout(false);
            this.grpParent.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.LinkLabel lnkLogout;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblRegNo;
        private System.Windows.Forms.ComboBox regnocombobox;
        private System.Windows.Forms.GroupBox grpBasic;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtfirstname;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtlastname;
        private System.Windows.Forms.Label lblDob;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.RadioButton rbmale;
        private System.Windows.Forms.RadioButton rbfemale;
        private System.Windows.Forms.GroupBox grpContact;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtaddress;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtemail;
        private System.Windows.Forms.Label lblMobile;
        private System.Windows.Forms.TextBox txtmobilenumber;
        private System.Windows.Forms.Label lblHomePhone;
        private System.Windows.Forms.TextBox txthomephone;
        private System.Windows.Forms.GroupBox grpParent;
        private System.Windows.Forms.Label lblParentName;
        private System.Windows.Forms.TextBox txtparentname;
        private System.Windows.Forms.Label lblNic;
        private System.Windows.Forms.TextBox txtnic;
        private System.Windows.Forms.Label lblContactNumber;
        private System.Windows.Forms.TextBox txtcontactnumber;
        private System.Windows.Forms.Button btnregister;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Button btnclera;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.LinkLabel lnkExit;
    }
}
