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
        private static List<Student> Students;
        public StudentManager()
        {
            if (Students == null)
                Students = new List<Student>();
        }
        public IReadOnlyList<Student> GetPerson()
        {
            return Students;
        }
        public string RemovePerson(Student p)
        {
            Students.Remove(p);
            return $"{p.FullName} حذف شد.";
        }
        public void AddPerson(Student p)
        {
            Students.Add(p);
        }

        public OperationResult<bool> IsDuplicate(Student p)
        {
            try
            {
                foreach (var Student in Students)
                {
                    if (p.Equals(Student))
                        return OperationResult<bool>.Success(Messages.Duplicate,true);
                }
                return OperationResult<bool>.Success(null,false);
            }
            catch
            {
                return OperationResult<bool>.Failed(Messages.Error);
            }
        }
        

    }
}
