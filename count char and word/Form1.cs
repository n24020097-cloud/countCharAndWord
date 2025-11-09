using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace count_char_and_word
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        bool CheckEmptyInput(string txt,string ch) 
        {
            if (string.IsNullOrWhiteSpace(txt) || string.IsNullOrWhiteSpace(ch))
            {
                MessageBox.Show("لطفا تمام تکست باکس ها را پرکنید");
                return false;
            }
            else
                return true;
        }


        private void BtnCountWord_Click(object sender, EventArgs e)
        {
            int num = 0;
            if (CheckEmptyInput(txtText.Text, txtChar.Text))
            {
                string[] words = txtText.Text.Split(' ');
                foreach (string word in words)
                {
                    foreach (char c in word)
                    {
                        if (c.ToString() == txtChar.Text)
                        {
                            num++;
                            break;
                        }
                    }
                }
                lblNumberOfWotd.Text = num.ToString();
            }
        }

        private void BtnCountChar_Click(object sender, EventArgs e)
        {
            int numChar=0;
            if (CheckEmptyInput(txtText.Text, txtChar.Text))
            {
                foreach (char c in txtText.Text)
                    if (c.ToString() == txtChar.Text)
                        numChar++;
                lblNumberOfChar.Text = numChar.ToString();
            }
        }

        private void BtnWordsList_Click(object sender, EventArgs e)
        {
            listBoxWord.Items.Clear();
            if (CheckEmptyInput(txtText.Text, txtChar.Text))
            {
                string[] words = txtText.Text.Split(' ');
                foreach (string word in words)
                {
                    foreach (char c in word)
                    {
                        if (c.ToString() == txtChar.Text)
                        {
                            listBoxWord.Items.Add(word);
                            break;
                        }
                    }
                }
            }
        }

    }
}
