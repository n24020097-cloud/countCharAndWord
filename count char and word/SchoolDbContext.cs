using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace count_char_and_word
{
    internal class SchoolDbContext:DbContext
    {
        public SchoolDbContext():base("Data Source=.;Initial Catalog=schoolDb;Integrated Security=True")
        {
            
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<StudentLessons> StudentLessons { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>()
                .Property(s => s.FirstName)
                .HasMaxLength(50)
                .IsRequired();

            modelBuilder.Entity<Student>()
                .Property(s => s.LastName)
                .HasMaxLength(50)
                .IsRequired();

            modelBuilder.Entity<Student>()
                .Property(s => s.NationalCode)
                .HasMaxLength(10)
                .IsRequired();

            modelBuilder.Entity<Student>()
                .Property(s => s.StudentCode)
                .HasMaxLength(5)
                .IsRequired();

            modelBuilder.Entity<Student>()
                .HasIndex(s => s.StudentCode)
                .IsUnique();

            modelBuilder.Entity<Student>()
                .HasIndex(s => s.NationalCode)
                .IsUnique();



            modelBuilder.Entity<Teacher>()
                .Property(t => t.FirstName)
                .HasMaxLength(50)
                .IsRequired();

            modelBuilder.Entity<Teacher>()
                .Property(t => t.LastName)
                .HasMaxLength(50)
                .IsRequired();

            modelBuilder.Entity<Teacher>()
                .Property(t => t.NationalCode)
                .HasMaxLength(10)
                .IsRequired();

            modelBuilder.Entity<Teacher>()
                .Property(t => t.Mobile)
                .HasMaxLength(11)
                .IsRequired();

            modelBuilder.Entity<Teacher>()
                .HasIndex(t => t.Mobile)
                .IsUnique();

            modelBuilder.Entity<Teacher>()
                .HasIndex(t => t.NationalCode)
                .IsUnique();
        }
    }
}
