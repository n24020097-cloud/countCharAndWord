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
        frmDataPerson frmDgv;
        public Person Person { get; set; }
        PersonManager PersonsList;
        public frmChangeData(frmDataPerson MainForm)
        {
            InitializeComponent();
            PersonsList = new PersonManager();
            frmDgv = MainForm;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            bool isEdit = false;

            if (Person == null)
                Person = new Person();
            else
                isEdit = true;

            Person.FirstName = txtFirsName.Text;
            Person.LastName = txtLastName.Text;
            Person.NationalCode = txtNationalCode.Text;
            if (rbtnMale.Checked)
                Person.Gender = Genders.Male;
            else if (rbtnFemale.Checked)
                Person.Gender = Genders.Female;
            else
                Person.Gender = Genders.Unknown;

            bool exists = false;
            if (Person.Validate().IsSuccess)
            {
                if (txtNationalCode.Text.ValidateNationalCode().IsSuccess)
                {
                    if (isEdit)
                        this.Close();
                    else
                    {
                        for (int i = 0; i < PersonsList.GetPerson().Count; i++)
                        {
                            if (PersonsList.GetPerson()[i].NationalCode == txtNationalCode.Text)
                            {
                                exists = true;
                                MessageBox.Show("کد ملی تکراری است.");
                                break;
                            }
                        }
                        if (exists == false)
                        {
                            PersonsList.AddPerson(Person);
                            txtFirsName.Clear();
                            txtLastName.Clear();
                            txtNationalCode.Clear();
                        }
                    }
                }
                else
                {
                    MessageBox.Show(txtNationalCode.Text.ValidateNationalCode().message);
                    return;
                }
                frmDgv.FillDgv();
                Person = null;

            }
            else
            {
                MessageBox.Show(Person.Validate().message);
                return;
            }
        }
        private void frmChangeData_Load(object sender, EventArgs e)
        {
            if (Person != null)
            {
                txtFirsName.Text = Person.FirstName;
                txtLastName.Text = Person.LastName;
                txtNationalCode.Text = Person.NationalCode;

                if (Person.Gender == Genders.Male)
                    rbtnMale.Checked = true;
                else if (Person.Gender == Genders.Female)
                    rbtnFemale.Checked = true;
                else
                    rbtnUnknown.Checked = true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
