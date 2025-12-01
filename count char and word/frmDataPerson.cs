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
    public partial class frmDataPerson : Form
    {
        Person p;
        PersonManager PersonsList;
        public frmDataPerson()
        {
            InitializeComponent();
            if(PersonsList == null)
                PersonsList = new PersonManager();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmChangeData frmChangeData = new frmChangeData(this)
            {
                Text = "ثبت"
            };
            frmChangeData.Show();

        }
        public void FillDgv()
        {
            dgvPerson.DataSource = PersonsList.GetPerson().ToList();
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            if (p != null)
            {
                frmChangeData frmChangeData = new frmChangeData(this)
                {
                    Text = "ویرایش شخص",
                    Person = p
                };
                frmChangeData.Show();
            }
            else
                MessageBox.Show("لطفا یک سطر را انتخاب کنید");
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {

            if (p != null)
            {
                var result = MessageBoxHelper.Question($"آیا از حذف {p.FullName} مطمئنید؟");
                if (result == DialogResult.No)
                    return;
                PersonsList.RemovePerson(p);
                FillDgv();
            }
            else
                MessageBox.Show("لطفا یک سطر را انتخاب کنید");
        }

        private void frmDataPerson_Load(object sender, EventArgs e)
        {
            FillDgv();
        }

        private void dgvPerson_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            p = dgvPerson.Rows[e.RowIndex].DataBoundItem as Person;
        }
    }
}
