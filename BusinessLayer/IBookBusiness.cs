using Core;
using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLayer
{
    public interface IBookBusiness
    {
        ResaultWrapper Add(Book book);
        List<Book> GetAll();
    }
}
