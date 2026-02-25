using Core;
using DAL;
using Entities;

namespace BusinessLayer
{
    public class BookBusiness : IBookBusiness
    {
        private readonly IBookRepository BookRepository;
        public BookBusiness(IBookRepository BookRepository)
        {
            this.BookRepository = BookRepository;
        }

        public ResaultWrapper Add(Book book)
        {
            if (BookRepository.Add(book) == true)
                return new ResaultWrapper
                {
                    Message = "Proizvod je uspesno doddat",
                    Status = true
                };
            return new ResaultWrapper
            {
                Message = "Greska",
                Status = false
            };
        }

        public List<Book> GetAll()
        {
            if (BookRepository.GetAll().Count == 0)
            {
                return new();
            }
            else
            {
                List<Book> NovaLista = new List<Book>();

                foreach (var book in BookRepository.GetAll())
                {
                    if (book.NumberOfPages > 50) { 
                        NovaLista.Add(book);
                    }
                }
                return NovaLista;
            }
        }
    }
}
