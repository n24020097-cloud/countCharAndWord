using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace count_char_and_word
{
    internal class TeacherManager
    {
        private static List<Teacher> Teacher;
        public TeacherManager()
        {
            if (Teacher == null)
                Teacher = new List<Teacher>();

        }
        public IReadOnlyList<Teacher> GetPerson()
        {
            return Teacher;
        }
        public void RemovePerson(Teacher p)
        {
            Teacher.Remove(p);
            MessageBox.Show($"{p.FullName} حذف شد.");
        }
        public void AddPerson(Teacher p)
        {
            Teacher.Add(p);
        }

        public OperationResult IsRepetitive(Teacher p)
        {
            foreach (Teacher Teacher in Teacher)
            {
                if (p.NationalCode == Teacher.NationalCode)
                    return OperationResult.Success("کد ملی تکراری است");
                else if (p.PhoneNumber == Teacher.PhoneNumber)
                    return OperationResult.Success("تلفن همراه تکراری است");
            }
            return OperationResult.Failed("");
        }

    }
}
