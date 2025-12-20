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
    public partial class frmTeacher : Form
    {
        public Teacher Teacher { get; set; }
        TeacherManager TeacherManager;
        private FormMode _mode;
        Action _action;
        public frmTeacher(FormMode frmMode, Action action)
        {
            InitializeComponent();
            TeacherManager = new TeacherManager();
            _action = action;
            _mode = frmMode;
        }
        private bool SaveTeacher()
        {
            bool isEdit = _mode == FormMode.Edit;

            if (!isEdit && Teacher == null)
                Teacher = new Teacher();

            FillStudentFromForm();

            if (!ValidateTeacher())
                return false;

            if (isEdit)
                TeacherManager.RemovePerson(Teacher);

            var isDuplicate = TeacherManager.IsDuplicate(Teacher);
            if (isDuplicate.Data)
            {
                MessageBox.Show(isDuplicate.Message);

                if (isEdit)
                    TeacherManager.AddPerson(Teacher);

                return false;
            }

            TeacherManager.AddPerson(Teacher);
            Teacher = null;
            return true;
        }

        private bool ValidateTeacher()
        {
            var validInput = Teacher.Validate();
            if (!validInput.IsSuccess)
            {
                MessageBox.Show(validInput.Message);
                return false;
            }

            var validNationalCode = txtNationalCode.Text.ValidateNationalCode();
            if (!validNationalCode.IsSuccess)
            {
                MessageBox.Show(validNationalCode.Message);
                return false;
            }

            return true;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!SaveTeacher())
                return;

            ClearTextBoxes(this);
            _action?.Invoke();
        }

        private void ClearTextBoxes(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox txt)
                    txt.Clear();
                else
                    ClearTextBoxes(c);
            }
        }
        private void frmChangeData_Load(object sender, EventArgs e)
        {
            btnSave.Visible = _mode == FormMode.Add;
            btnSaveAndBack.Visible = true;
            FillTxt();
        }
        private void FillStudentFromForm()
        {
            Teacher.FirstName = txtFirsName.Text;
            Teacher.LastName = txtLastName.Text;
            Teacher.PhoneNumber = txtPhoneNumber.Text;
            Teacher.FieldOfStudy = txtFieldOfStudy.Text;
            Teacher.NationalCode = txtNationalCode.Text;
            Teacher.Address = txtAddress.Text;
            Teacher.Gender =
                rbtnMale.Checked ? Genders.Male :
                rbtnFemale.Checked ? Genders.Female :
                Genders.Unknown;
        }
        private void FillTxt()
        {
            if (Teacher == null)
                return;
            txtFirsName.Text = Teacher.FirstName;
            txtLastName.Text = Teacher.LastName;
            txtNationalCode.Text = Teacher.NationalCode;
            txtPhoneNumber.Text = Teacher.PhoneNumber;
            txtFieldOfStudy.Text = Teacher.FieldOfStudy;
            txtAddress.Text = Teacher.Address;

            if (Teacher.Gender == Genders.Male)
                rbtnMale.Checked = true;
            else if (Teacher.Gender == Genders.Female)
                rbtnFemale.Checked = true;
            else
                rbtnUnknown.Checked = true;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSaveAndBack_Click(object sender, EventArgs e)
        {
            if (!SaveTeacher())
                return;

            _action?.Invoke();
            this.Close();
        }

    }
}
