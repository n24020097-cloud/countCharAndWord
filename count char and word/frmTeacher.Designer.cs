namespace count_char_and_word
{
    partial class frmTeacher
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
            this.groupBoxGender = new System.Windows.Forms.GroupBox();
            this.rbtnMale = new System.Windows.Forms.RadioButton();
            this.rbtnFemale = new System.Windows.Forms.RadioButton();
            this.rbtnUnknown = new System.Windows.Forms.RadioButton();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblFieldOfStudy = new System.Windows.Forms.Label();
            this.btnSaveAndBack = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblPhoneNumber = new System.Windows.Forms.Label();
            this.lblNationalCode = new System.Windows.Forms.Label();
            this.lblLastName = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtFieldOfStudy = new count_char_and_word.CustomTextBox();
            this.txtFirsName = new count_char_and_word.CustomTextBox();
            this.txtLastName = new count_char_and_word.CustomTextBox();
            this.txtNationalCode = new count_char_and_word.CustomTextBox();
            this.txtPhoneNumber = new count_char_and_word.CustomTextBox();
            this.txtAddress = new count_char_and_word.CustomTextBox();
            this.groupBoxGender.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxGender
            // 
            this.groupBoxGender.Controls.Add(this.rbtnMale);
            this.groupBoxGender.Controls.Add(this.rbtnFemale);
            this.groupBoxGender.Controls.Add(this.rbtnUnknown);
            this.groupBoxGender.Location = new System.Drawing.Point(27, 29);
            this.groupBoxGender.Name = "groupBoxGender";
            this.groupBoxGender.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBoxGender.Size = new System.Drawing.Size(151, 106);
            this.groupBoxGender.TabIndex = 11;
            this.groupBoxGender.TabStop = false;
            this.groupBoxGender.Text = "جنسیت";
            // 
            // rbtnMale
            // 
            this.rbtnMale.AutoSize = true;
            this.rbtnMale.Location = new System.Drawing.Point(54, 19);
            this.rbtnMale.Name = "rbtnMale";
            this.rbtnMale.Size = new System.Drawing.Size(39, 17);
            this.rbtnMale.TabIndex = 0;
            this.rbtnMale.TabStop = true;
            this.rbtnMale.Text = "آقا";
            this.rbtnMale.UseVisualStyleBackColor = true;
            // 
            // rbtnFemale
            // 
            this.rbtnFemale.AutoSize = true;
            this.rbtnFemale.Location = new System.Drawing.Point(48, 42);
            this.rbtnFemale.Name = "rbtnFemale";
            this.rbtnFemale.Size = new System.Drawing.Size(45, 17);
            this.rbtnFemale.TabIndex = 1;
            this.rbtnFemale.TabStop = true;
            this.rbtnFemale.Text = "خانم";
            this.rbtnFemale.UseVisualStyleBackColor = true;
            // 
            // rbtnUnknown
            // 
            this.rbtnUnknown.AutoSize = true;
            this.rbtnUnknown.Location = new System.Drawing.Point(28, 66);
            this.rbtnUnknown.Name = "rbtnUnknown";
            this.rbtnUnknown.Size = new System.Drawing.Size(65, 17);
            this.rbtnUnknown.TabIndex = 2;
            this.rbtnUnknown.TabStop = true;
            this.rbtnUnknown.Text = "نامشخص";
            this.rbtnUnknown.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.ForeColor = System.Drawing.Color.Red;
            this.btnCancel.Location = new System.Drawing.Point(41, 240);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(105, 36);
            this.btnCancel.TabIndex = 14;
            this.btnCancel.Text = "انصراف";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblFieldOfStudy
            // 
            this.lblFieldOfStudy.AutoSize = true;
            this.lblFieldOfStudy.Location = new System.Drawing.Point(364, 247);
            this.lblFieldOfStudy.Name = "lblFieldOfStudy";
            this.lblFieldOfStudy.Size = new System.Drawing.Size(30, 13);
            this.lblFieldOfStudy.TabIndex = 6;
            this.lblFieldOfStudy.Text = "رشته";
            // 
            // btnSaveAndBack
            // 
            this.btnSaveAndBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnSaveAndBack.Location = new System.Drawing.Point(41, 291);
            this.btnSaveAndBack.Name = "btnSaveAndBack";
            this.btnSaveAndBack.Size = new System.Drawing.Size(105, 36);
            this.btnSaveAndBack.TabIndex = 12;
            this.btnSaveAndBack.Text = " ذخیره و بازگشت";
            this.btnSaveAndBack.UseVisualStyleBackColor = true;
            this.btnSaveAndBack.Click += new System.EventHandler(this.btnSaveAndBack_Click);
            // 
            // btnSave
            // 
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnSave.Location = new System.Drawing.Point(41, 344);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(105, 36);
            this.btnSave.TabIndex = 13;
            this.btnSave.Text = " ذخیره و ثبت جدید";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblPhoneNumber
            // 
            this.lblPhoneNumber.AutoSize = true;
            this.lblPhoneNumber.Location = new System.Drawing.Point(364, 190);
            this.lblPhoneNumber.Name = "lblPhoneNumber";
            this.lblPhoneNumber.Size = new System.Drawing.Size(37, 13);
            this.lblPhoneNumber.TabIndex = 7;
            this.lblPhoneNumber.Text = "موبایل";
            // 
            // lblNationalCode
            // 
            this.lblNationalCode.AutoSize = true;
            this.lblNationalCode.Location = new System.Drawing.Point(364, 140);
            this.lblNationalCode.Name = "lblNationalCode";
            this.lblNationalCode.Size = new System.Drawing.Size(40, 13);
            this.lblNationalCode.TabIndex = 8;
            this.lblNationalCode.Text = "کد ملی";
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new System.Drawing.Point(364, 89);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(69, 13);
            this.lblLastName.TabIndex = 9;
            this.lblLastName.Text = "نام خانوادگی";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(364, 39);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(20, 13);
            this.lblName.TabIndex = 10;
            this.lblName.Text = "نام";
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new System.Drawing.Point(364, 328);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(30, 13);
            this.lblAddress.TabIndex = 6;
            this.lblAddress.Text = "آدرس";
            // 
            // txtFieldOfStudy
            // 
            this.txtFieldOfStudy.Location = new System.Drawing.Point(200, 233);
            this.txtFieldOfStudy.MaxLength = 20;
            this.txtFieldOfStudy.Multiline = true;
            this.txtFieldOfStudy.Name = "txtFieldOfStudy";
            this.txtFieldOfStudy.NextTextBox = this.txtAddress;
            this.txtFieldOfStudy.Size = new System.Drawing.Size(146, 33);
            this.txtFieldOfStudy.TabIndex = 15;
            // 
            // txtFirsName
            // 
            this.txtFirsName.Location = new System.Drawing.Point(200, 29);
            this.txtFirsName.Multiline = true;
            this.txtFirsName.Name = "txtFirsName";
            this.txtFirsName.NextTextBox = this.txtLastName;
            this.txtFirsName.Size = new System.Drawing.Size(146, 33);
            this.txtFirsName.TabIndex = 19;
            // 
            // txtLastName
            // 
            this.txtLastName.Location = new System.Drawing.Point(200, 79);
            this.txtLastName.Multiline = true;
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.NextTextBox = this.txtNationalCode;
            this.txtLastName.Size = new System.Drawing.Size(146, 33);
            this.txtLastName.TabIndex = 18;
            // 
            // txtNationalCode
            // 
            this.txtNationalCode.Location = new System.Drawing.Point(200, 131);
            this.txtNationalCode.MaxLength = 10;
            this.txtNationalCode.Multiline = true;
            this.txtNationalCode.Name = "txtNationalCode";
            this.txtNationalCode.NextTextBox = this.txtPhoneNumber;
            this.txtNationalCode.Size = new System.Drawing.Size(146, 33);
            this.txtNationalCode.TabIndex = 17;
            // 
            // txtPhoneNumber
            // 
            this.txtPhoneNumber.Location = new System.Drawing.Point(200, 183);
            this.txtPhoneNumber.MaxLength = 11;
            this.txtPhoneNumber.Multiline = true;
            this.txtPhoneNumber.Name = "txtPhoneNumber";
            this.txtPhoneNumber.NextTextBox = this.txtFieldOfStudy;
            this.txtPhoneNumber.Size = new System.Drawing.Size(146, 33);
            this.txtPhoneNumber.TabIndex = 16;
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(200, 291);
            this.txtAddress.MaxLength = 2500;
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.NextTextBox = this.txtFirsName;
            this.txtAddress.Size = new System.Drawing.Size(146, 89);
            this.txtAddress.TabIndex = 15;
            // 
            // frmTeacher
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(455, 401);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.txtFieldOfStudy);
            this.Controls.Add(this.txtPhoneNumber);
            this.Controls.Add(this.txtNationalCode);
            this.Controls.Add(this.txtLastName);
            this.Controls.Add(this.txtFirsName);
            this.Controls.Add(this.groupBoxGender);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.lblFieldOfStudy);
            this.Controls.Add(this.btnSaveAndBack);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblPhoneNumber);
            this.Controls.Add(this.lblNationalCode);
            this.Controls.Add(this.lblLastName);
            this.Controls.Add(this.lblName);
            this.Name = "frmTeacher";
            this.Text = "frmTeacher";
            this.Load += new System.EventHandler(this.frmChangeData_Load);
            this.groupBoxGender.ResumeLayout(false);
            this.groupBoxGender.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CustomTextBox txtFieldOfStudy;
        private CustomTextBox txtFirsName;
        private CustomTextBox txtLastName;
        private CustomTextBox txtNationalCode;
        private CustomTextBox txtPhoneNumber;
        private System.Windows.Forms.GroupBox groupBoxGender;
        private System.Windows.Forms.RadioButton rbtnMale;
        private System.Windows.Forms.RadioButton rbtnFemale;
        private System.Windows.Forms.RadioButton rbtnUnknown;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblFieldOfStudy;
        private System.Windows.Forms.Button btnSaveAndBack;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblPhoneNumber;
        private System.Windows.Forms.Label lblNationalCode;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblAddress;
        private CustomTextBox txtAddress;
    }
}