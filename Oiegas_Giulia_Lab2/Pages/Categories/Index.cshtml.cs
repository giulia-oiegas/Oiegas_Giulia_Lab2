using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Oiegas_Giulia_Lab2.Data;
using Oiegas_Giulia_Lab2.Models;

namespace Oiegas_Giulia_Lab2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Oiegas_Giulia_Lab2.Data.Oiegas_Giulia_Lab2Context _context;

        public IndexModel(Oiegas_Giulia_Lab2.Data.Oiegas_Giulia_Lab2Context context)
        {
            _context = context;
        }

        public IList<Category> Category { get; set; } = default!;

        public CategoryIndexData CategoryData { get; set; }
        public int CategoryID { get; set; }
        public int BookID { get; set; }

        public async Task OnGetAsync(int? id, int? bookID)
        {
            // load categories with their BookCategories -> Book
            var categories = await _context.Category
                .Include(c => c.BookCategories!)
                    .ThenInclude(bc => bc.Book)
                .AsNoTracking()
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            // populate both the simple Category list (used by the top table)
            // and the CategoryData viewmodel (used for the Select / Books display)
            Category = categories;
            CategoryData = new CategoryIndexData
            {
                Categories = categories
            };

            // if a category was selected, set CategoryData.Books to the books in that category
            if (id != null)
            {
                CategoryID = id.Value;
                var selected = categories.FirstOrDefault(c => c.ID == CategoryID);
                if (selected?.BookCategories != null)
                {
                    CategoryData.Books = selected.BookCategories
                        .Where(bc => bc.Book != null)
                        .Select(bc => bc.Book!)
                        .ToList();
                }
            }

            // optionally handle bookID if needed
            if (bookID != null)
            {
                BookID = bookID.Value;
            }
        }

    }
}
