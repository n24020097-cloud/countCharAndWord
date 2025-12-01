using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace count_char_and_word
{
    internal class PersonManager
    {
        private static List<Person> Persons;
        public PersonManager()
        {
            if (Persons == null)
                Persons = new List<Person>();

        }
        internal IReadOnlyList<Person> GetPerson()
        {
            return Persons;
        }
        public void RemovePerson(Person p)
        {
            MessageBox.Show($"{p.FullName} حذف شد.");
            Persons.Remove(p);
        }
        internal void AddPerson(Person p)
        {
            Persons.Add(p);
        }

    }
}
