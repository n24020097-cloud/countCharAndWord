namespace count_char_and_word
{
    partial class Form1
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
            this.btnWordsList = new System.Windows.Forms.Button();
            this.btnCountChar = new System.Windows.Forms.Button();
            this.btnCountWord = new System.Windows.Forms.Button();
            this.txtText = new System.Windows.Forms.TextBox();
            this.txtChar = new System.Windows.Forms.TextBox();
            this.lblEnterText = new System.Windows.Forms.Label();
            this.lblEnterChar = new System.Windows.Forms.Label();
            this.listBoxWord = new System.Windows.Forms.ListBox();
            this.lblNumberOfWotd = new System.Windows.Forms.Label();
            this.lblNumberOfChar = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnWordsList
            // 
            this.btnWordsList.Location = new System.Drawing.Point(21, 134);
            this.btnWordsList.Name = "btnWordsList";
            this.btnWordsList.Size = new System.Drawing.Size(99, 38);
            this.btnWordsList.TabIndex = 0;
            this.btnWordsList.Text = "لیست کلمات";
            this.btnWordsList.UseVisualStyleBackColor = true;
            this.btnWordsList.Click += new System.EventHandler(this.BtnWordsList_Click);
            // 
            // btnCountChar
            // 
            this.btnCountChar.Location = new System.Drawing.Point(126, 134);
            this.btnCountChar.Name = "btnCountChar";
            this.btnCountChar.Size = new System.Drawing.Size(99, 38);
            this.btnCountChar.TabIndex = 0;
            this.btnCountChar.Text = "تعداد حرف";
            this.btnCountChar.UseVisualStyleBackColor = true;
            this.btnCountChar.Click += new System.EventHandler(this.BtnCountChar_Click);
            // 
            // btnCountWord
            // 
            this.btnCountWord.Location = new System.Drawing.Point(231, 134);
            this.btnCountWord.Name = "btnCountWord";
            this.btnCountWord.Size = new System.Drawing.Size(99, 38);
            this.btnCountWord.TabIndex = 0;
            this.btnCountWord.Text = "تعداد کلمه";
            this.btnCountWord.UseVisualStyleBackColor = true;
            this.btnCountWord.Click += new System.EventHandler(this.BtnCountWord_Click);
            // 
            // txtText
            // 
            this.txtText.Location = new System.Drawing.Point(21, 18);
            this.txtText.Multiline = true;
            this.txtText.Name = "txtText";
            this.txtText.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtText.Size = new System.Drawing.Size(204, 71);
            this.txtText.TabIndex = 1;
            // 
            // txtChar
            // 
            this.txtChar.Location = new System.Drawing.Point(21, 95);
            this.txtChar.MaxLength = 1;
            this.txtChar.Multiline = true;
            this.txtChar.Name = "txtChar";
            this.txtChar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtChar.Size = new System.Drawing.Size(204, 33);
            this.txtChar.TabIndex = 1;
            // 
            // lblEnterText
            // 
            this.lblEnterText.AutoSize = true;
            this.lblEnterText.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEnterText.Location = new System.Drawing.Point(255, 45);
            this.lblEnterText.Name = "lblEnterText";
            this.lblEnterText.Size = new System.Drawing.Size(66, 15);
            this.lblEnterText.TabIndex = 2;
            this.lblEnterText.Text = "وارد کردن متن";
            // 
            // lblEnterChar
            // 
            this.lblEnterChar.AutoSize = true;
            this.lblEnterChar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEnterChar.Location = new System.Drawing.Point(239, 102);
            this.lblEnterChar.Name = "lblEnterChar";
            this.lblEnterChar.Size = new System.Drawing.Size(83, 15);
            this.lblEnterChar.TabIndex = 2;
            this.lblEnterChar.Text = "وارد کردن کاراکتر";
            // 
            // listBoxWord
            // 
            this.listBoxWord.FormattingEnabled = true;
            this.listBoxWord.Location = new System.Drawing.Point(21, 178);
            this.listBoxWord.Name = "listBoxWord";
            this.listBoxWord.Size = new System.Drawing.Size(99, 147);
            this.listBoxWord.TabIndex = 3;
            // 
            // lblNumberOfWotd
            // 
            this.lblNumberOfWotd.AutoSize = true;
            this.lblNumberOfWotd.Location = new System.Drawing.Point(275, 192);
            this.lblNumberOfWotd.Name = "lblNumberOfWotd";
            this.lblNumberOfWotd.Size = new System.Drawing.Size(13, 13);
            this.lblNumberOfWotd.TabIndex = 4;
            this.lblNumberOfWotd.Text = "0";
            // 
            // lblNumberOfChar
            // 
            this.lblNumberOfChar.AutoSize = true;
            this.lblNumberOfChar.Location = new System.Drawing.Point(170, 192);
            this.lblNumberOfChar.Name = "lblNumberOfChar";
            this.lblNumberOfChar.Size = new System.Drawing.Size(13, 13);
            this.lblNumberOfChar.TabIndex = 4;
            this.lblNumberOfChar.Text = "0";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(360, 337);
            this.Controls.Add(this.lblNumberOfChar);
            this.Controls.Add(this.lblNumberOfWotd);
            this.Controls.Add(this.listBoxWord);
            this.Controls.Add(this.lblEnterChar);
            this.Controls.Add(this.lblEnterText);
            this.Controls.Add(this.txtChar);
            this.Controls.Add(this.txtText);
            this.Controls.Add(this.btnCountWord);
            this.Controls.Add(this.btnCountChar);
            this.Controls.Add(this.btnWordsList);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnWordsList;
        private System.Windows.Forms.Button btnCountChar;
        private System.Windows.Forms.Button btnCountWord;
        private System.Windows.Forms.TextBox txtText;
        private System.Windows.Forms.TextBox txtChar;
        private System.Windows.Forms.Label lblEnterText;
        private System.Windows.Forms.Label lblEnterChar;
        private System.Windows.Forms.ListBox listBoxWord;
        private System.Windows.Forms.Label lblNumberOfWotd;
        private System.Windows.Forms.Label lblNumberOfChar;
    }
}

