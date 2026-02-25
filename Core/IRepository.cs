using System;
using System.Collections.Generic;
using System.Text;

namespace Core
{
    public interface IRepository<T>
    {
        List<T> GetAll();

        bool Add(T item);
    }
}
