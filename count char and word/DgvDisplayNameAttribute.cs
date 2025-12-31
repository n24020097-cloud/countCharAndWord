using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace count_char_and_word
{
    internal class DgvDisplayNameAttribute:Attribute
    {
        public string DisplayName { get;}
        public DgvDisplayNameAttribute(string displayName)
        {
            DisplayName = displayName;
        }
    }
}
