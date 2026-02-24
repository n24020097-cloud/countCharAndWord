namespace count_char_and_word
{
    partial class MainForm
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
            this.button1 = new System.Windows.Forms.Button();
            this.btnShowTeacher = new System.Windows.Forms.Button();
            this.rdoDb = new System.Windows.Forms.RadioButton();
            this.rdoList = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(96, 138);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(107, 39);
            this.button1.TabIndex = 0;
            this.button1.Text = "مدیریت دانش آموز";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnShowTeacher
            // 
            this.btnShowTeacher.Location = new System.Drawing.Point(96, 193);
            this.btnShowTeacher.Name = "btnShowTeacher";
            this.btnShowTeacher.Size = new System.Drawing.Size(107, 39);
            this.btnShowTeacher.TabIndex = 0;
            this.btnShowTeacher.Text = "مدیریت معلم";
            this.btnShowTeacher.UseVisualStyleBackColor = true;
            this.btnShowTeacher.Click += new System.EventHandler(this.btnShowTeacher_Click);
            // 
            // rdoDb
            // 
            this.rdoDb.AutoSize = true;
            this.rdoDb.Location = new System.Drawing.Point(122, 98);
            this.rdoDb.Name = "rdoDb";
            this.rdoDb.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.rdoDb.Size = new System.Drawing.Size(59, 17);
            this.rdoDb.TabIndex = 1;
            this.rdoDb.TabStop = true;
            this.rdoDb.Text = "دیتابیس";
            this.rdoDb.UseVisualStyleBackColor = true;
            this.rdoDb.CheckedChanged += new System.EventHandler(this.rdoDb_CheckedChanged);
            // 
            // rdoList
            // 
            this.rdoList.AutoSize = true;
            this.rdoList.Location = new System.Drawing.Point(132, 63);
            this.rdoList.Name = "rdoList";
            this.rdoList.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.rdoList.Size = new System.Drawing.Size(49, 17);
            this.rdoList.TabIndex = 1;
            this.rdoList.TabStop = true;
            this.rdoList.Text = "لیست";
            this.rdoList.UseVisualStyleBackColor = true;
            this.rdoList.CheckedChanged += new System.EventHandler(this.rdoList_CheckedChanged);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(307, 295);
            this.Controls.Add(this.rdoList);
            this.Controls.Add(this.rdoDb);
            this.Controls.Add(this.btnShowTeacher);
            this.Controls.Add(this.button1);
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnShowTeacher;
        private System.Windows.Forms.RadioButton rdoDb;
        private System.Windows.Forms.RadioButton rdoList;
    }
}