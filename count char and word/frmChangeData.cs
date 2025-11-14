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
    public partial class frmChangeData : Form
    {
        public List<Person> Persons = new List<Person>();
        public frmChangeData()
        {
            InitializeComponent();
        }

        private Person BuildPerson()
        {
            Person Person = new Person();
            Person.FirstName = txtFirsName.Text;
            Person.LastName = txtLastName.Text;
            Person.NationalCode = int.Parse(txtNationalCode.Text);
            Person.Gender = txtGender.Text;
            return Person;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            bool exists=false;
            if (CheckNationalCode(txtNationalCode.Text, out string msg) == true)
            {
                for (int i = 0; i < Persons.Count; i++)
                {
                    if (Persons[i].NationalCode == int.Parse(txtNationalCode.Text))
                    {
                        exists = true;
                        MessageBox.Show("کد ملی تکراری است.");
                        break;
                    }
                }
                if (!exists)
                {
                    Person newPerson = BuildPerson();
                    Persons.Add(newPerson);
                    FillDvg();
                }
            }
            else
                txtNationalCode.Text = msg;
        }

        public void FillDvg()
        {
            frmDataPerson frmDataPerson = Application.OpenForms[nameof(frmDataPerson)] as frmDataPerson;
            if (frmDataPerson != null)
            {
                frmDataPerson.dgvPerson.DataSource = null;
                frmDataPerson.dgvPerson.DataSource = this.Persons.ToList();
            }
        }

        bool CheckNationalCode(string nationalCode,out string msg)
        {
            int codeToDelete;
            if (string.IsNullOrEmpty(nationalCode))
            {
                msg = "لطفا کد ملی را وارد کنید";
                return false;
            }
            else if (!int.TryParse(nationalCode, out codeToDelete))
            {
                msg = "کد ملی معتبر وارد کنید!";
                return false;
            }
            else
            {
                msg = "";
                return true;
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (CheckNationalCode(txtNationalCode.Text, out string msg))
            {
                int codeToDelete = int.Parse(txtNationalCode.Text);
                for (int i = 0; i < Persons.Count; i++)
                {
                    if (Persons[i].NationalCode == codeToDelete)
                    {
                        Persons.RemoveAt(i);
                        FillDvg();
                        MessageBox.Show("شخص حذف شد!");
                        return;
                    }
                }
                MessageBox.Show("شخصی با این کد ملی پیدا نشد!");
            }
            else
                txtNationalCode.Text = msg;
        }
    }
}
