namespace Oiegas_Giulia_Lab2.Models
{
    public class Category
    {
        public int ID { get; set; }
        public String CategoryName { get; set; } = string.Empty;
        public ICollection<BookCategory>? BookCategories { get; set; }
    }
}
