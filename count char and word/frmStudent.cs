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

    public partial class frmStudent : Form
    {
        public Student Student { get; set; }
        StudentManager StudentManager;
        private FormMode _mode;
        Action _action;
        public frmStudent(FormMode frmMode,Action action)
        {
            InitializeComponent();
            StudentManager = new StudentManager();
            _action = action;
            _mode = frmMode;
        }
        private bool SaveStudent()
        {
            bool isEdit = _mode == FormMode.Edit;

            if (!isEdit && Student == null)
                Student = new Student();

            FillStudentFromForm();

            if (!ValidateStudent())
                return false;

            if (isEdit)
                StudentManager.RemovePerson(Student);

            var isDuplicate = StudentManager.IsDuplicate(Student);
            if (isDuplicate.Data)
            {
                MessageBox.Show(isDuplicate.Message);

                if (isEdit)
                    StudentManager.AddPerson(Student);

                return false;
            }

            StudentManager.AddPerson(Student);
            Student = null;
            return true;
        }

        private bool ValidateStudent()
        {
            var validInput = Student.Validate();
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
            if (!SaveStudent())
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
            Student.FirstName = txtFirsName.Text;
            Student.LastName = txtLastName.Text;
            Student.StudentCode = txtStudentCode.Text;
            if (!int.TryParse(txtGrade.Text, out int grade))
                return;
            Student.Grade = grade;
            Student.NationalCode = txtNationalCode.Text;
            Student.Gender =
                rbtnMale.Checked ? Genders.Male :
                rbtnFemale.Checked ? Genders.Female :
                Genders.Unknown;
        }
        private void FillTxt()
        {
            if (Student == null)
                return;
            txtFirsName.Text = Student.FirstName;
            txtLastName.Text = Student.LastName;
            txtNationalCode.Text = Student.NationalCode;
            txtStudentCode.Text = Student.StudentCode;
            txtGrade.Text = Student.Grade.ToString();

            if (Student.Gender == Genders.Male)
                rbtnMale.Checked = true;
            else if (Student.Gender == Genders.Female)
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
            if (!SaveStudent())
                return;

            _action?.Invoke();
            this.Close();
        }
    }
}
