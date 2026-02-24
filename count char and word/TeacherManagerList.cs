using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace count_char_and_word
{
    internal class TeacherManagerList:IDataSourceOperation<Teacher>
    {
        private static List<Teacher> Teachers;
        public TeacherManagerList()
        {
            if (Teachers == null)
                Teachers = new List<Teacher>();

        }

        public OperationResult<bool> IsDuplicate(Teacher entity, int id = 0)
        {
            try
            {
                bool exists = Teachers.Any(item =>
                    (id == 0 || item.Id != id) &&
                    (item.NationalCode == entity.NationalCode ||
                     item.Mobile == entity.Mobile)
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

        public void Insert(Teacher entity)
        {
            entity.Id = ++StaticData.TeacherId;
            Teachers.Add(entity);
        }

        public void Update(Teacher entity)
        {
            var existing = Teachers.FirstOrDefault(s => s.Id == entity.Id);
            if (existing != null)
            {
                existing.FirstName = entity.FirstName;
                existing.LastName = entity.LastName;
                existing.Mobile = entity.Mobile;
                existing.NationalCode = entity.NationalCode;
                existing.Address = entity.Address;
                existing.Id=entity.Id;  
                existing.FieldOfStudy = entity.FieldOfStudy;
                existing.Gender = entity.Gender;
            }
        }

        public void Delete(int id)
        {
            var teacher = Teachers.FirstOrDefault(t => t.Id == id);
            if (teacher != null)
                Teachers.Remove(teacher);
        }


        public List<Teacher> Select(string search = "")
        {
            var teachers = Teachers.Where(t => t.IsDeleted == false)
                .Where(t => t.FirstName.Contains(search) || t.LastName.Contains(search))
                .ToList();
            return teachers;
        }

        public OperationResult<Teacher> GetRow(int id)
        {
            var teacher = Teachers.Where(t => t.Id == id).Single();
            if (teacher != null)
                return OperationResult<Teacher>.Success("", teacher);
            return OperationResult<Teacher>.Failed("");
        }

    }
}
