using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Oiegas_Giulia_Lab2.Models
{
    public class Book
    {
        public int ID { get; set; }

        [Display(Name = "Book Title")]
        public string Title { get; set; } = string.Empty;

        [Column(TypeName = "decimal(6, 2)")]
        public decimal Price { get; set; }

        [DataType(DataType.Date)]
        public DateTime PublishingDate { get; set; }

        public int? PublisherID { get; set; }
        public Publisher? Publisher { get; set; } //navigation property

        public int? AuthorID { get; set; } // Foreign key (nullable if author is optional)
        public Author? Author { get; set; } // Navigation property
   
        public ICollection<Borrowing>? Borrowings { get; set; } // Navigation property for one-to-many relationship
        public ICollection<BookCategory>? BookCategories { get; set; } // Navigation property for many-to-many relationship
    }
}
