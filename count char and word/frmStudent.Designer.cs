namespace count_char_and_word
{
    partial class frmStudent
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
            this.lblName = new System.Windows.Forms.Label();
            this.lblLastName = new System.Windows.Forms.Label();
            this.lblNationalCode = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.groupBoxGender = new System.Windows.Forms.GroupBox();
            this.rbtnMale = new System.Windows.Forms.RadioButton();
            this.rbtnFemale = new System.Windows.Forms.RadioButton();
            this.rbtnUnknown = new System.Windows.Forms.RadioButton();
            this.lblStudentCode = new System.Windows.Forms.Label();
            this.lblGrade = new System.Windows.Forms.Label();
            this.btnSaveAndBack = new System.Windows.Forms.Button();
            this.txtGrade = new count_char_and_word.CustomTextBox();
            this.txtStudentCode = new count_char_and_word.CustomTextBox();
            this.txtNationalCode = new count_char_and_word.CustomTextBox();
            this.txtFirsName = new count_char_and_word.CustomTextBox();
            this.txtLastName = new count_char_and_word.CustomTextBox();
            this.groupBoxGender.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(375, 42);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(20, 13);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "نام";
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new System.Drawing.Point(375, 92);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(69, 13);
            this.lblLastName.TabIndex = 1;
            this.lblLastName.Text = "نام خانوادگی";
            // 
            // lblNationalCode
            // 
            this.lblNationalCode.AutoSize = true;
            this.lblNationalCode.Location = new System.Drawing.Point(375, 143);
            this.lblNationalCode.Name = "lblNationalCode";
            this.lblNationalCode.Size = new System.Drawing.Size(40, 13);
            this.lblNationalCode.TabIndex = 1;
            this.lblNationalCode.Text = "کد ملی";
            // 
            // btnSave
            // 
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnSave.Location = new System.Drawing.Point(56, 227);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(105, 36);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = " ذخیره و ثبت جدید";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.ForeColor = System.Drawing.Color.Red;
            this.btnCancel.Location = new System.Drawing.Point(56, 144);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(105, 36);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "انصراف";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // groupBoxGender
            // 
            this.groupBoxGender.Controls.Add(this.rbtnMale);
            this.groupBoxGender.Controls.Add(this.rbtnFemale);
            this.groupBoxGender.Controls.Add(this.rbtnUnknown);
            this.groupBoxGender.Location = new System.Drawing.Point(38, 32);
            this.groupBoxGender.Name = "groupBoxGender";
            this.groupBoxGender.Size = new System.Drawing.Size(151, 106);
            this.groupBoxGender.TabIndex = 3;
            this.groupBoxGender.TabStop = false;
            this.groupBoxGender.Text = "جنسیت";
            // 
            // rbtnMale
            // 
            this.rbtnMale.AutoSize = true;
            this.rbtnMale.Location = new System.Drawing.Point(66, 19);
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
            this.rbtnFemale.Location = new System.Drawing.Point(60, 42);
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
            this.rbtnUnknown.Location = new System.Drawing.Point(40, 66);
            this.rbtnUnknown.Name = "rbtnUnknown";
            this.rbtnUnknown.Size = new System.Drawing.Size(65, 17);
            this.rbtnUnknown.TabIndex = 2;
            this.rbtnUnknown.TabStop = true;
            this.rbtnUnknown.Text = "نامشخص";
            this.rbtnUnknown.UseVisualStyleBackColor = true;
            // 
            // lblStudentCode
            // 
            this.lblStudentCode.AutoSize = true;
            this.lblStudentCode.Location = new System.Drawing.Point(375, 193);
            this.lblStudentCode.Name = "lblStudentCode";
            this.lblStudentCode.Size = new System.Drawing.Size(76, 13);
            this.lblStudentCode.TabIndex = 1;
            this.lblStudentCode.Text = "کد دانش آموزی";
            // 
            // lblGrade
            // 
            this.lblGrade.AutoSize = true;
            this.lblGrade.Location = new System.Drawing.Point(375, 250);
            this.lblGrade.Name = "lblGrade";
            this.lblGrade.Size = new System.Drawing.Size(64, 13);
            this.lblGrade.TabIndex = 1;
            this.lblGrade.Text = "پایه تحصیلی";
            // 
            // btnSaveAndBack
            // 
            this.btnSaveAndBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnSaveAndBack.Location = new System.Drawing.Point(56, 186);
            this.btnSaveAndBack.Name = "btnSaveAndBack";
            this.btnSaveAndBack.Size = new System.Drawing.Size(105, 36);
            this.btnSaveAndBack.TabIndex = 3;
            this.btnSaveAndBack.Text = " ذخیره و بازگشت";
            this.btnSaveAndBack.UseVisualStyleBackColor = true;
            this.btnSaveAndBack.Click += new System.EventHandler(this.btnSaveAndBack_Click);
            // 
            // txtGrade
            // 
            this.txtGrade.Location = new System.Drawing.Point(211, 236);
            this.txtGrade.MaxLength = 2;
            this.txtGrade.Multiline = true;
            this.txtGrade.Name = "txtGrade";
            this.txtGrade.NextTextBox = this.txtFirsName;
            this.txtGrade.Size = new System.Drawing.Size(146, 33);
            this.txtGrade.TabIndex = 5;
            // 
            // txtStudentCode
            // 
            this.txtStudentCode.Location = new System.Drawing.Point(211, 186);
            this.txtStudentCode.MaxLength = 5;
            this.txtStudentCode.Multiline = true;
            this.txtStudentCode.Name = "txtStudentCode";
            this.txtStudentCode.NextTextBox = this.txtGrade;
            this.txtStudentCode.Size = new System.Drawing.Size(146, 33);
            this.txtStudentCode.TabIndex = 5;
            // 
            // txtNationalCode
            // 
            this.txtNationalCode.Location = new System.Drawing.Point(211, 134);
            this.txtNationalCode.MaxLength = 10;
            this.txtNationalCode.Multiline = true;
            this.txtNationalCode.Name = "txtNationalCode";
            this.txtNationalCode.NextTextBox = this.txtStudentCode;
            this.txtNationalCode.Size = new System.Drawing.Size(146, 33);
            this.txtNationalCode.TabIndex = 5;
            // 
            // txtFirsName
            // 
            this.txtFirsName.Location = new System.Drawing.Point(211, 32);
            this.txtFirsName.Multiline = true;
            this.txtFirsName.Name = "txtFirsName";
            this.txtFirsName.NextTextBox = this.txtLastName;
            this.txtFirsName.Size = new System.Drawing.Size(146, 33);
            this.txtFirsName.TabIndex = 5;
            // 
            // txtLastName
            // 
            this.txtLastName.Location = new System.Drawing.Point(211, 82);
            this.txtLastName.Multiline = true;
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.NextTextBox = this.txtNationalCode;
            this.txtLastName.Size = new System.Drawing.Size(146, 33);
            this.txtLastName.TabIndex = 5;
            // 
            // frmChangeData
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(491, 300);
            this.Controls.Add(this.txtGrade);
            this.Controls.Add(this.txtStudentCode);
            this.Controls.Add(this.txtNationalCode);
            this.Controls.Add(this.txtLastName);
            this.Controls.Add(this.txtFirsName);
            this.Controls.Add(this.groupBoxGender);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.lblGrade);
            this.Controls.Add(this.btnSaveAndBack);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblStudentCode);
            this.Controls.Add(this.lblNationalCode);
            this.Controls.Add(this.lblLastName);
            this.Controls.Add(this.lblName);
            this.Name = "frmChangeData";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "frmChangeData";
            this.Load += new System.EventHandler(this.frmChangeData_Load);
            this.groupBoxGender.ResumeLayout(false);
            this.groupBoxGender.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.Label lblNationalCode;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox groupBoxGender;
        private System.Windows.Forms.RadioButton rbtnMale;
        private System.Windows.Forms.RadioButton rbtnFemale;
        private System.Windows.Forms.RadioButton rbtnUnknown;
        private CustomTextBox txtFirsName;
        private CustomTextBox txtLastName;
        private CustomTextBox txtNationalCode;
        private System.Windows.Forms.Label lblStudentCode;
        private System.Windows.Forms.Label lblGrade;
        private CustomTextBox txtStudentCode;
        private CustomTextBox txtGrade;
        private System.Windows.Forms.Button btnSaveAndBack;
    }
}