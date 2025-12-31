using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace count_char_and_word
{
    public class Teacher:Person
    {
        [Required(ErrorMessage =Messages.EnterPhoneNumber)]
        [DgvDisplayName("شماره موبایل")]
        public string PhoneNumber { get; set; }
        [DgvDisplayName("آدرس")]
        public string Address { get; set; }
        [DgvDisplayName("رشته")]
        public string FieldOfStudy  { get; set; }

    }
}
