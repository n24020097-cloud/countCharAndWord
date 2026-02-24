using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace count_char_and_word
{
    internal class StudentManagerSql : BaseRepo, IDataSourceOperation<Student>
    {
        public void Delete(int id)
        {
            var dbContext = new SchoolDbContext();
            var s=dbContext.Students.Where(st=> st.Id== id).Single();
            if(s!=null)
                s.IsDeleted = true;
            dbContext.SaveChanges();
        }

        public void Insert(Student entity)
        {
            var dbContext = new SchoolDbContext();
            dbContext.Students.Add(entity);
            dbContext.SaveChanges();
        }

        public OperationResult<Student> GetRow(int id)
        {
            var dbContext = new SchoolDbContext();
            var st = dbContext.Students.Where(s => s.Id == id && s.IsDeleted==false).Single();
            if(st!=null) 
                return OperationResult<Student>.Success("",st);
            return OperationResult<Student>.Failed("");
        }

        public List<Student> Select(string search = "")
        {
            var dbContext = new SchoolDbContext();
            var students=dbContext.Students.Where(s=> s.IsDeleted==false)
                .Where(s=> s.FirstName.Contains(search) || 
                        s.LastName.Contains(search)).ToList();
            return students;
        }

        public void Update(Student entity)
        {
            var dbContext = new SchoolDbContext();
            var st = dbContext.Students.Where(s => s.Id == entity.Id).Single();

            st.FirstName = entity.FirstName;
            st.LastName = entity.LastName;
            st.StudentCode = entity.StudentCode;
            st.NationalCode = entity.NationalCode;
            if (entity.GenderText() == "آقا")
                st.Gender= Genders.Male;
            else if (entity.GenderText() == "خانم")
                st.Gender = Genders.Female;
            else
                st.Gender = Genders.Unknown;
            st.Grade = entity.Grade;

            dbContext.SaveChanges();
        }
        public OperationResult<bool> IsDuplicate(Student entity, int id = 0)
        {
            try
            {
                var dbContext = new SchoolDbContext();
                bool exists = dbContext.Students.Any(item =>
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
    }
}
