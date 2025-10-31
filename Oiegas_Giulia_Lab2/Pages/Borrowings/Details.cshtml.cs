using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Oiegas_Giulia_Lab2.Data;
using Oiegas_Giulia_Lab2.Models;

namespace Oiegas_Giulia_Lab2.Pages.Borrowings
{
    public class DetailsModel : PageModel
    {
        private readonly Oiegas_Giulia_Lab2.Data.Oiegas_Giulia_Lab2Context _context;

        public DetailsModel(Oiegas_Giulia_Lab2.Data.Oiegas_Giulia_Lab2Context context)
        {
            _context = context;
        }

        public Borrowing Borrowing { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Eager-load the navigation properties so Member and Book are available in the view
            var borrowing = await _context.Borrowing
                .Include(b => b.Member)
                .Include(b => b.Book)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (borrowing == null)
            {
                return NotFound();
            }
            else
            {
                Borrowing = borrowing;
            }
            return Page();
        }
    }
}
