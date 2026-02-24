using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace count_char_and_word
{
    internal class StudentLessons
    {
        public int id { get; set; }
        public int StudentId { get; set; }
        public int TeacherId { get; set; }
        public float Score { get; set; }
        public DateTime CreationTime { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedTime { get; set; }
    }
}
