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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmStudents student = new frmStudents();
            student.Show();
        }

        private void btnShowTeacher_Click(object sender, EventArgs e)
        {
            frmTeachers teachers = new frmTeachers();
            teachers.Show();
        }
    }
}
