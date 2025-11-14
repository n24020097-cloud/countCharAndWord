using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace count_char_and_word
{
    public partial class frmDataPerson : Form
    {
        public frmDataPerson()
        {
            InitializeComponent();
        }

        private void btnAddAndRemove_Click(object sender, EventArgs e)
        {
            frmChangeData frmChangeData = new frmChangeData();
            frmChangeData.Text = "ثبت و حذف";
            frmChangeData.Show();

        }

    }
}
