using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace count_char_and_word
{
    internal interface IDataSourceOperation<T>
    {
        void Insert(T entity);
        void Update(T entity);
        void Delete(int id);
        List<T> Select(string search="");
        OperationResult<T> GetRow(int id);
        OperationResult<bool> IsDuplicate(T entity,int id=0);
    }
}
