using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace count_char_and_word
{
    internal class CustomTextBox:TextBox
    {
        private Color _DefaultBackColor;
        public Control NextTextBox { get; set; }
        protected override void OnEnter(EventArgs e)
        {
            _DefaultBackColor = BackColor;
            BackColor = Color.LightYellow;
            base.OnEnter(e);
        }

        protected override void OnLeave(EventArgs e)
        {
            BackColor= _DefaultBackColor;
            base.OnLeave(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && NextTextBox != null)
            {
                e.SuppressKeyPress = true;
                NextTextBox.Focus();
            }

            base.OnKeyDown(e);
        }
    }
}
