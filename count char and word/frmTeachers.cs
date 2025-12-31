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
    public partial class frmTeachers : Form
    {
        TeacherManager TeacherManager;
        public frmTeachers()
        {
            InitializeComponent();
            if (TeacherManager == null)
                TeacherManager = new TeacherManager();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmTeacher frmChangeData = new frmTeacher(FormMode.Add, FillDgv)
            {
                Text = "ثبت"
            };
            frmChangeData.Show();

        }
        public void FillDgv()
        {
            dgvTeacher.DataSource = TeacherManager.GetPerson().ToList();
        }


        private void frmDataPerson_Load(object sender, EventArgs e)
        {
            FillDgv();
            dgvTeacher.BuildColumns<Teacher>();
        }

        private void dgvTeacher_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            var Teacher = dgvTeacher.Rows[e.RowIndex].DataBoundItem as Teacher;

            if (e.ColumnIndex == dgvTeacher.Columns[delete.Name].Index)
            {
                var result = MessageBoxHelper.Question($"آیا مطمئنی میخوای {Teacher.FullName} رو حذف کنی؟");
                if (result == DialogResult.No)
                    return;

                if (Teacher != null)
                {
                    MessageBox.Show(TeacherManager.RemovePerson(Teacher));
                    FillDgv();
                }
            }

            else if (e.ColumnIndex == dgvTeacher.Columns[edit.Name].Index)
            {
                var frmNewPerson = new frmTeacher(FormMode.Edit, FillDgv)
                {
                    Text = $"ویرایش {Teacher.FullName}",
                    Teacher = Teacher
                };

                frmNewPerson.Show();
            }
        }
    }
}
