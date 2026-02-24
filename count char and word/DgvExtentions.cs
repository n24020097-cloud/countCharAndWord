using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace count_char_and_word
{
    internal static class DgvExtentions
    {
        public static void BuildColumns<T>(this DataGridView dgv)
        {
            var properties=typeof(T).GetProperties();
            dgv.Columns.Clear();
            dgv.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "delete",
                HeaderText = "حذف"
            });
            dgv.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "edit",
                HeaderText = "ویرایش"
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "row",
                HeaderText = "ردیف"
            });
            foreach (var property in properties)
            {
                var attr=property.GetCustomAttribute<DgvDisplayNameAttribute>(true);
                dgv.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = property.Name,
                    HeaderText = attr == null ? property.Name : attr.DisplayName,
                    Name = property.Name
                });
                dgv.Columns[property.Name].Visible= attr != null;
            }
        }
    }
}
