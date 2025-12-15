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
    public partial class frmStudents : Form
    {
        StudentManager StudentManager;
        public frmStudents()
        {
            InitializeComponent();
            if(StudentManager == null)
                StudentManager = new StudentManager();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmStudent frmChangeData = new frmStudent(FormMode.Add,FillDgv)
            {
                Text = "ثبت"
            };
            frmChangeData.Show();

        }
        public void FillDgv()
        {
            dgvStudent.DataSource = StudentManager.GetPerson().ToList();
        }


        private void frmDataStudent_Load(object sender, EventArgs e)
        {
            FillDgv();
        }

        private void dgvStudent_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            var student = dgvStudent.Rows[e.RowIndex].DataBoundItem as Student;

            if (e.ColumnIndex == dgvStudent.Columns[delete.Name].Index)
            {
                var result = MessageBoxHelper.Question($"آیا مطمئنی میخوای {student.FullName} رو حذف کنی؟");
                if (result == DialogResult.No)
                    return;

                if (student != null)
                {
                    StudentManager.RemovePerson(student);
                    FillDgv();
                }
            }

            else if (e.ColumnIndex == dgvStudent.Columns[edit.Name].Index)
            {
                var frmNewPerson = new frmStudent(FormMode.Edit,FillDgv)
                {
                    Text = $"ویرایش {student.FullName}",
                    Student = student
                };

                if (frmNewPerson.ShowDialog() == DialogResult.OK)
                {
                    FillDgv();
                }
            }
        }
    }
}
