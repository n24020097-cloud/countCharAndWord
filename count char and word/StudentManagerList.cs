using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace count_char_and_word
{
    public class StudentManagerList:BaseRepo,IDataSourceOperation<Student>
    {
        private static List<Student> Students;
        public StudentManagerList()
        {
            if (Students == null)
                Students = new List<Student>();
        }
        

        public OperationResult<bool> IsDuplicate(Student entity,int id=0)
        {
            try
            {
                bool exists = Students.Any(item =>
                    (id == 0 || item.Id != id) &&
                    (item.NationalCode == entity.NationalCode ||
                     item.StudentCode == entity.StudentCode)
                );
                if (exists)
                    return OperationResult<bool>.Success(Messages.Duplicate, true);

                return OperationResult<bool>.Success(null, false);
            }
            catch
            {
                return OperationResult<bool>.Failed(Messages.Error);
            }
        }

        public void Insert(Student entity)
        {
            entity.Id = ++StaticData.StudentId;
            Students.Add(entity);
        }

        public void Update(Student entity)
        {
            var existing = Students.FirstOrDefault(s => s.Id == entity.Id);
            if (existing != null)
            {
                existing.FirstName = entity.FirstName;
                existing.LastName = entity.LastName;
                existing.StudentCode = entity.StudentCode;
                existing.NationalCode = entity.NationalCode;
                existing.Grade = entity.Grade;
                existing.Id = entity.Id;
                existing.Gender = entity.Gender;
            }
        }

        public void Delete(int id)
        {
            var s = Students.FirstOrDefault(st => st.Id == id);
            if(s != null)
                Students.Remove(s);
        }

        public List<Student> Select(string search = "")
        {
            var students = Students.Where(s=>s.IsDeleted==false)
                .Where(s => s.FirstName.Contains(search) || s.LastName.Contains(search))
                .ToList();
            return students;
        }

        public OperationResult<Student> GetRow(int id)
        {
            var st =Students.Where(s => s.Id == id).Single();
            if (st != null)
                return OperationResult<Student>.Success("", st);
            return OperationResult<Student>.Failed("");
        }
    }
}
