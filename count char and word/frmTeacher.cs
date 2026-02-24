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
        int idForEdit;
        Action _action;
        IDataSourceOperation<Teacher> _dataSourceOperation;
        public frmTeacher(Action action , int id)
        {
            InitializeComponent();
            _action =action;
            idForEdit =id;
            StaticData.SelectedEntity = EntityType.Teacher;
            _dataSourceOperation = DataSourceFactory.CreateInstance<Teacher>();
        }
        private bool SaveTeacher()
        {
            if(idForEdit<=0)
                Teacher=new Teacher();

            FillTeacherFromForm();

            if (!ValidateTeacher())
                return false;

            var isDuplicate = _dataSourceOperation.IsDuplicate(Teacher,idForEdit);
            if (isDuplicate.Data)
            {
                MessageBox.Show(isDuplicate.Message);
                return false;
            }
            if (idForEdit > 0)
                _dataSourceOperation.Update(Teacher);
            else
                _dataSourceOperation.Insert(Teacher);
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
            this.Controls.OfType<TextBox>().ToList().ForEach(txt => txt.Text = "");
        }
        private void frmChangeData_Load(object sender, EventArgs e)
        {
            btnSave.Visible = idForEdit>0?false:true;
            btnSaveAndBack.Visible = true;
            if (idForEdit > 0)
            {
                Teacher = _dataSourceOperation.GetRow(idForEdit).Data;
                FillTxt();
            }
        }
        private void FillTeacherFromForm()
        {
            Teacher.FirstName = txtFirsName.Text;
            Teacher.LastName = txtLastName.Text;
            Teacher.Mobile = txtPhoneNumber.Text;
            Teacher.FieldOfStudy = txtFieldOfStudy.Text;
            Teacher.NationalCode = txtNationalCode.Text;
            Teacher.Address = txtAddress.Text;
            Teacher.Id = idForEdit > 0 ? idForEdit : 0;
            Teacher.Gender =
                rbtnMale.Checked ? Genders.Male :
                rbtnFemale.Checked ? Genders.Female :
                Genders.Unknown;
        }
        private void FillTxt()
        {
            txtFirsName.Text =Teacher.FirstName;
            txtLastName.Text = Teacher.LastName;
            txtNationalCode.Text = Teacher.NationalCode;
            txtPhoneNumber.Text = Teacher.Mobile;
            txtFieldOfStudy.Text = Teacher.FieldOfStudy;
            txtAddress.Text = Teacher.Address;
            if (Teacher.GenderText() == "آقا")
                rbtnMale.Checked = true;
            else if (Teacher.GenderText() == "خانم")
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
