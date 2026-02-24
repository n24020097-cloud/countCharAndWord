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
        IDataSourceOperation<Teacher> _dataSourceOperation;
        public frmTeachers()
        {
            InitializeComponent();
            StaticData.SelectedEntity = EntityType.Teacher;
            _dataSourceOperation = DataSourceFactory.CreateInstance<Teacher>();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmTeacher frmChangeData = new frmTeacher(FillDgv,-1);
            frmChangeData.Show();
        }
        public void FillDgv()
        {
            string search = txtSearch.Text;
            dgvTeacher.DataSource = _dataSourceOperation.Select(search);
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
            var id = (int)dgvTeacher.Rows[e.RowIndex].Cells["id"].Value;
            if (e.ColumnIndex == dgvTeacher.Columns[delete.Name].Index)
            {
                var result = MessageBoxHelper.Question($"آیا مطمئنی میخوای حذف کنی؟");
                if (result == DialogResult.No)
                    return;
                _dataSourceOperation.Delete(id);
                FillDgv();
            }

            else if (e.ColumnIndex == dgvTeacher.Columns[edit.Name].Index)
            {
                frmTeacher frmChangeData = new frmTeacher(FillDgv,id);
                frmChangeData.Show();
            }
        }

        private void dgvTeacher_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvTeacher.Rows[e.RowIndex].Cells[row.Name].Value = e.RowIndex + 1;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FillDgv();
        }
    }
}
