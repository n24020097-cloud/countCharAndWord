using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace count_char_and_word
{
    public class StudentManager
    {
        private static List<Student> Student;
        public StudentManager()
        {
            if (Student == null)
                Student = new List<Student>();

        }
        public IReadOnlyList<Student> GetPerson()
        {
            return Student;
        }
        public void RemovePerson(Student p)
        {
            Student.Remove(p);
            MessageBox.Show($"{p.FullName} حذف شد.");
        }
        public void AddPerson(Student p)
        {
            Student.Add(p);
        }

        public OperationResult IsRepetitive(Student p)
        {
            foreach (Student Student in Student)
            {
                if (p.Equals(Student))
                    return OperationResult.Success("کد ملی یا کد دانش آموزی تکراری است");
            }
            return OperationResult.Failed("");
        }
        

    }
}
