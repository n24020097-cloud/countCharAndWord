using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace count_char_and_word
{
    internal class TeacherManagerSql : BaseRepo, IDataSourceOperation<Teacher>
    {
        public void Delete(int id)
        {
            var dbContext = new SchoolDbContext();
            var teacher = dbContext.Teachers.Where(t => t.Id == id).Single();
            if (teacher != null)
                teacher.IsDeleted = true;
            dbContext.SaveChanges();
        }

        public OperationResult<Teacher> GetRow(int id)
        {
            var dbContext = new SchoolDbContext();
            var teacher = dbContext.Teachers.Where(t => t.Id == id && t.IsDeleted == false).Single();
            if (teacher != null)
                return OperationResult<Teacher>.Success("", teacher);
            return OperationResult<Teacher>.Failed("");
        }

        public void Insert(Teacher entity)
        {
            var dbContext = new SchoolDbContext();
            dbContext.Teachers.Add(entity);
            dbContext.SaveChanges();
        }
        public OperationResult<bool> IsDuplicate(Teacher entity, int id = 0)
        {
            try
            {
                var dbContext = new SchoolDbContext();
                bool exists = dbContext.Teachers.Any(item =>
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
        public List<Teacher> Select(string search = "")
        {
            var dbContext = new SchoolDbContext();
            var teachers = dbContext.Teachers.Where(t => t.IsDeleted == false)
                .Where(t => t.FirstName.Contains(search) ||
                        t.LastName.Contains(search)).ToList();
            return teachers;
        }

        public void Update(Teacher entity)
        {
            var dbContext = new SchoolDbContext();
            var teacher = dbContext.Teachers.Where(t => t.Id == entity.Id).Single();

            teacher.FirstName = entity.FirstName;
            teacher.LastName = entity.LastName;
            teacher.Mobile = entity.Mobile;
            teacher.Address= entity.Address;
            teacher.NationalCode = entity.NationalCode;
            if (entity.GenderText() == "آقا")
                teacher.Gender = Genders.Male;
            else if (entity.GenderText() == "خانم")
                teacher.Gender = Genders.Female;
            else
                teacher.Gender = Genders.Unknown;
            teacher.FieldOfStudy = entity.FieldOfStudy;

            dbContext.SaveChanges();
        }
    }
}
