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
        IDataSourceOperation<Student> _dataSourceOperation;
        public frmStudents()
        {
            InitializeComponent();
            StaticData.SelectedEntity = EntityType.Student;
            _dataSourceOperation =DataSourceFactory.CreateInstance<Student>();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmStudent frmChangeData = new frmStudent(FillDgv,-1);
            frmChangeData.Show();

        }
        public void FillDgv()
        {
            string search = txtSearch.Text;
            dgvStudent.DataSource = _dataSourceOperation.Select(search);
        }


        private void frmDataStudent_Load(object sender, EventArgs e)
        {
            FillDgv();
            dgvStudent.BuildColumns<Student>();
        }

        private void dgvStudent_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            var id = (int)dgvStudent.Rows[e.RowIndex].Cells["id"].Value;
            if (e.ColumnIndex == dgvStudent.Columns[delete.Name].Index)
            {
                var result = MessageBoxHelper.Question($"آیا مطمئنی میخوای رو حذف کنی؟");
                if (result == DialogResult.No)
                    return;
                _dataSourceOperation.Delete(id);
                FillDgv();
            }

            else if (e.ColumnIndex == dgvStudent.Columns[edit.Name].Index)
            {
                frmStudent frmChangeData = new frmStudent(FillDgv,id);
                frmChangeData.Show();
            }
        }

        private void dgvStudent_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvStudent.Rows[e.RowIndex].Cells[row.Name].Value = e.RowIndex+1;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FillDgv();
        }
    }
}
