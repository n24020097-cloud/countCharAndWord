using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace count_char_and_word
{
    internal static class ExtwntionMethodNationalCode
    {
        public static OperationResult ValidateNationalCode(this string txt)
        {
            var valid = new OperationResult();
            valid.IsSuccess=true;
            if (string.IsNullOrEmpty(txt))
            {
                valid.IsSuccess = false;
                valid.message = "لطفا کد ملی را وارد کنید";
            }
            else if (txt.Length!=10)
            {
                valid.IsSuccess = false;
                valid.message = "کد ملی نامعتبر است";
            }
                switch (txt)
                {
                    case "1111111111":
                    case "2222222222":
                    case "3333333333":
                    case "5555555555":
                    case "6666666666":
                    case "7777777777":
                    case "8888888888":
                    case "9999999999":
                    case "0000000000":
                        valid.IsSuccess = false;
                        valid.message = "کد ملی نا معتبر است";
                        break;
                }
            return valid;
        }
    }
}
