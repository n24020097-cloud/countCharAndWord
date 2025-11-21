using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace count_char_and_word
{
    public class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NationalCode { get; set; }
        public string Gender {  get; set; }

        public OperationResult Validate()
        {
            var valid = new OperationResult();
            valid.IsSuccess = true;
            if (string.IsNullOrEmpty(FirstName) || string.IsNullOrEmpty(LastName) || string.IsNullOrEmpty(Gender))
            {
                valid.IsSuccess = false;
                valid.message = "لطفا تمام تکست باکس هارو پر کنید";
            }
            else if (FirstName.Length<3 || LastName.Length<3)
            {
                valid.IsSuccess = false;
                valid.message = "نام و نام خانوادگی باید بیشتر از سه رقم باشد";
            }
            return valid;
        }
    }
}
