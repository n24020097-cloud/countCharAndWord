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
        IDataSourceOperation<Student> _dataSourceOperation;
        int idForEdit;
        Action _action;
        
        public frmStudent(Action action ,int id)
        {
            InitializeComponent();
            StaticData.SelectedEntity = EntityType.Student;
            _dataSourceOperation =DataSourceFactory.CreateInstance<Student>();
            _action = action;
            idForEdit = id;
        }
        private void frmChangeData_Load(object sender, EventArgs e)
        {
            btnSave.Visible = idForEdit>0?false:true;
            btnSaveAndBack.Visible = true;

            if (idForEdit > 0)
            {
                Student = _dataSourceOperation.GetRow(idForEdit).Data;
                FillTxt();
            }
        }
        private bool SaveStudent()
        {
            if(idForEdit<=0)
                Student=new Student();
            FillStudentFromForm();

            if (!ValidateStudent())
                return false;

            var isDuplicate = _dataSourceOperation.IsDuplicate(Student,idForEdit);
            if (isDuplicate.Data)
            {
                MessageBox.Show(isDuplicate.Message);
                return false;
            }

            if (idForEdit > 0)
                _dataSourceOperation.Update(Student);
            else
                _dataSourceOperation.Insert(Student);

            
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
            this.Controls.OfType<TextBox>().ToList().ForEach(txt => txt.Text = "");
        }
        private void FillStudentFromForm()
        {
            Student.FirstName = txtFirsName.Text;
            Student.LastName = txtLastName.Text;
            Student.StudentCode = txtStudentCode.Text;
            Student.NationalCode = txtNationalCode.Text;
            Student.Id = idForEdit > 0 ? idForEdit : 0;
            Student.Gender =
                rbtnMale.Checked ? Genders.Male :
                rbtnFemale.Checked ? Genders.Female :
                Genders.Unknown;
            if (!int.TryParse(txtGrade.Text, out int grade))
                return;
            Student.Grade = grade;
            
        }
        private void FillTxt()
        {
            txtFirsName.Text = Student.FirstName;
            txtLastName.Text = Student.LastName;
            txtNationalCode.Text = Student.NationalCode;
            txtStudentCode.Text = Student.StudentCode;
            txtGrade.Text = Student.Grade.ToString();

            if (Student.GenderText() == "آقا")
                rbtnMale.Checked = true;
            else if (Student.GenderText() == "خانم")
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
