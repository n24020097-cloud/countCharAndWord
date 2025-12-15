using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace count_char_and_word
{
    public class Student:Person
    {
        public string StudentCode { get; set; }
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

        public OperationResult Validate()
        {
            if (string.IsNullOrEmpty(FirstName) || string.IsNullOrEmpty(LastName)
                || string.IsNullOrEmpty(StudentCode) || string.IsNullOrEmpty(Grade.ToString()))
                return OperationResult.Failed("لطفا تمام تکست باکس هارو پر کنید");
            else if (FirstName.Length < 3 || LastName.Length < 3)
                return OperationResult.Failed("نام و نام خانوادگی باید بیشتر از سه رقم باشد");
            else
                return OperationResult.Success();
        }
    }
}
