using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ime proizvoda je obavezno")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Cena je obavezna")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Broj proizvoda je obavezan")]
        public int? NumberOfPages { get; set; }

    }
}
