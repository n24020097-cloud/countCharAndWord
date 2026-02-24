using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace count_char_and_word
{
    public class Person
    {
        [Required(ErrorMessage = Messages.EnterFirstName)]
        [DgvDisplayName("نام")]
        public string FirstName { get; set; }
        [Required(ErrorMessage =Messages.EnterLastName)]
        [DgvDisplayName("نام خانوادگی")]
        public string LastName { get; set; }
        [NationalCodeValidation]
        [DgvDisplayName("کدملی")]
        public string NationalCode { get; set; }
        public Genders Gender { get; set; }
        public DateTime? CreationTime { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedTime { get; set; }
        [DgvDisplayName("StudentId")]
        public int Id { get; set; }
        [DgvDisplayName("جنسیت")]
        public string GenderText()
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
        public virtual string FullName { get
            {
                return FirstName+" "+LastName;
            }
        }
        public OperationResult Validate()
        {
            List<ValidationResult> validationRresults=new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(this, new ValidationContext(this), validationRresults, true);
            if (!isValid)
            {
                foreach(var validationResult in validationRresults)
                {
                    return OperationResult.Failed(validationResult.ErrorMessage);
                }
            }
            return OperationResult.Success();
        }


    }
}
