using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace count_char_and_word
{
    public class Student:Person
    {
        [Required(ErrorMessage =Messages.EnterStudentCode)]
        [DgvDisplayName("کد دانش آموزی")]
        public string StudentCode { get; set; }
        [DgvDisplayName("پایه تحصیلی")]
        public int  Grade { get; set; }

        public override string ToString()
        {
            return
                $"نام: {FirstName}{Environment.NewLine}" +
                $"نام خانوادگی: {LastName}{Environment.NewLine}" +
                $"کد ملی: {NationalCode}{Environment.NewLine}" +
                $"مقطع: {Grade}{Environment.NewLine}" +
                $"کد دانش‌آموزی: {StudentCode}";
        }
        public override string FullName { get
            {
                return FirstName + LastName + "-" + Grade;
            } 
        }
        public override bool Equals(object obj)
        {
            var student = obj as Student;

            if (student == null)
                return false;

            return NationalCode == student.NationalCode || StudentCode== student.StudentCode;
        }
    }
}
