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
        public Genders Gender { get; set; }
        public string GenderText
        {
            get
            {
                switch (Gender)
                {
                    case Genders.Male:
                        return "آقا";
                    case Genders.Female:
                        return "خانم";
                    default:
                        return "نامشخص";
                }
            }
        }
        public string FullName { get
            {
                return FirstName+" "+LastName;
            }
        }
        public OperationResult Validate()
        {
            if (string.IsNullOrEmpty(FirstName) || string.IsNullOrEmpty(LastName))
                return OperationResult.Failed("لطفا تمام تکست باکس هارو پر کنید");
            else if (FirstName.Length < 3 || LastName.Length < 3)
                return OperationResult.Failed("نام و نام خانوادگی باید بیشتر از سه رقم باشد");
            else
                return OperationResult.Success();
        }
    }
}
