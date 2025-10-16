using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Oiegas_Giulia_Lab2.Data;
using Oiegas_Giulia_Lab2.Models;

namespace Oiegas_Giulia_Lab2.Pages.Books
{
    public class DetailsModel : PageModel
    {
        private readonly Oiegas_Giulia_Lab2.Data.Oiegas_Giulia_Lab2Context _context;

        public DetailsModel(Oiegas_Giulia_Lab2.Data.Oiegas_Giulia_Lab2Context context)
        {
            _context = context;
        }

        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Book = await _context.Book
                .Include(b => b.Author) // Ensure Author is loaded
                .Include(b => b.BookCategories) // Ensure BookCategories are loaded
                .ThenInclude(bc => bc.Category) // Ensure each Category in BookCategories is loaded
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Book == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}
