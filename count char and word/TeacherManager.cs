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
        private static List<Teacher> Teachers;
        public TeacherManager()
        {
            if (Teachers == null)
                Teachers = new List<Teacher>();

        }
        public IReadOnlyList<Teacher> GetPerson()
        {
            return Teachers;
        }
        public string RemovePerson(Teacher p)
        {
            Teachers.Remove(p);
            return $"{p.FullName} حذف شد.";
        }
        public void AddPerson(Teacher p)
        {
            Teachers.Add(p);
        }

        public OperationResult<bool> IsDuplicate(Teacher p)
        {
            try
            {
                foreach (var Teacher in Teachers)
                {
                    if (p.NationalCode == Teacher.NationalCode)
                        return OperationResult<bool>.Success(Messages.DuplicateNationalCode,true);
                    else if (p.PhoneNumber == Teacher.PhoneNumber)
                        return OperationResult<bool>.Success(Messages.DuplicatePhoneNumber,true);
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
