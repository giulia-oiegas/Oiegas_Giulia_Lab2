using System.Collections.Generic;
using Oiegas_Giulia_Lab2.Models;

public class CategoryIndexData
{
    public IList<Category> Categories { get; set; } = new List<Category>();
    public IList<Book> Books { get; set; } = new List<Book>();
}
