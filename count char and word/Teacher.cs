using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace count_char_and_word
{
    public class Teacher:Person
    {
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string FieldOfStudy  { get; set; }

        public OperationResult Validate()
        {
            if (string.IsNullOrEmpty(FirstName) || string.IsNullOrEmpty(LastName)
                || string.IsNullOrEmpty(PhoneNumber) || string.IsNullOrEmpty(Address)
                ||string.IsNullOrEmpty(FieldOfStudy))
                return OperationResult.Failed("لطفا تمام تکست باکس هارو پر کنید");
            else if (FirstName.Length < 3 || LastName.Length < 3)
                return OperationResult.Failed("نام و نام خانوادگی باید بیشتر از سه رقم باشد");
            else
                return OperationResult.Success();
        }
    }
}
