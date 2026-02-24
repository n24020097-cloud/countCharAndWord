using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace count_char_and_word
{
    internal static class DataSourceFactory
    {
        public static IDataSourceOperation<T> CreateInstance<T>()
        {
            if (typeof(T) == typeof(Student))
            {
                if (StaticData.SelectedDataSource == DataSources.List)
                    return (IDataSourceOperation<T>)new StudentManagerList();

                return (IDataSourceOperation<T>)new StudentManagerSql();
            }

            if (typeof(T) == typeof(Teacher))
            {
                if (StaticData.SelectedDataSource == DataSources.List)
                    return (IDataSourceOperation<T>)new TeacherManagerList();

                return (IDataSourceOperation<T>)new TeacherManagerSql();
            }

            return null;
        }
    }
}
