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
            return new Person
            {
                FirstName = txtFirsName.Text,
                LastName = txtLastName.Text,
                NationalCode = txtNationalCode.Text,
                Gender = txtGender.Text
            };
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Person newPerson = BuildPerson();
            bool exists = false;
            if (newPerson.Validate().IsSuccess)
            {
                if (txtNationalCode.Text.ValidateNationalCode().IsSuccess)
                {
                    for (int i = 0; i < Persons.Count; i++)
                    {
                        if (Persons[i].NationalCode ==txtNationalCode.Text)
                        {
                            exists = true;
                            MessageBox.Show("کد ملی تکراری است.");
                            break;
                        }
                    }
                    if (exists==false)
                    {
                        Persons.Add(newPerson);
                        FillDvg();
                    }
                }
                else
                    txtNationalCode.Text = txtNationalCode.Text.ValidateNationalCode().message;
            }
            else
                MessageBox.Show(newPerson.Validate().message);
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

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (txtNationalCode.Text.ValidateNationalCode().IsSuccess)
            {
                string codeToDelete = txtNationalCode.Text;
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
                txtNationalCode.Text = txtNationalCode.Text.ValidateNationalCode().message;
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            Person newPerson = BuildPerson();
            if (newPerson.Validate().IsSuccess)
            {
                if (txtNationalCode.Text.ValidateNationalCode().IsSuccess)
                {
                    string codeToDelete = txtNationalCode.Text;
                    for (int i = 0; i < Persons.Count; i++)
                    {
                        if (Persons[i].NationalCode == codeToDelete)
                        {
                            Persons[i].FirstName = txtFirsName.Text;
                            Persons[i].LastName = txtLastName.Text;
                            Persons[i].NationalCode = txtNationalCode.Text;
                            Persons[i].Gender = txtGender.Text;
                            FillDvg();
                            return;
                        }
                    }
                    MessageBox.Show("شخصی با این کد ملی پیدا نشد!");
                }
                else
                    txtNationalCode.Text = txtNationalCode.Text.ValidateNationalCode().message;
            }
            else
                MessageBox.Show(newPerson.Validate().message);
        }
    }
}
