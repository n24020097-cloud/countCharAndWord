using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace count_char_and_word
{
    internal class NationalCodeValidationAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            if (value == null)
            {
                ErrorMessage = Messages.EnterNationalCode;
                return false;
            }
            var nationalCode = (string)value;
            var result = nationalCode.ValidateNationalCode();
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Message;
                return false;
            }
            return true;
        }
    }
}
