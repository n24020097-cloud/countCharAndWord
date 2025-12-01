using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace count_char_and_word
{
    internal static class MessageBoxHelper
    {
        public static DialogResult Question(string message)
        {
            return MessageBox.Show(message,"مطمئنید؟",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
        }
    }
}
