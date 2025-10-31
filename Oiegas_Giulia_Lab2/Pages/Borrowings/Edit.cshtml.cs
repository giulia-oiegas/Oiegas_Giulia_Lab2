using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Oiegas_Giulia_Lab2.Data;
using Oiegas_Giulia_Lab2.Models;

namespace Oiegas_Giulia_Lab2.Pages.Borrowings
{
    public class EditModel : PageModel
    {
        private readonly Oiegas_Giulia_Lab2.Data.Oiegas_Giulia_Lab2Context _context;

        public EditModel(Oiegas_Giulia_Lab2.Data.Oiegas_Giulia_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Borrowing Borrowing { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var borrowing =  await _context.Borrowing.FirstOrDefaultAsync(m => m.ID == id);
            if (borrowing == null)
            {
                return NotFound();
            }
            Borrowing = borrowing;

            // Members: show FullName as text
            var members = await _context.Member.ToListAsync();
            ViewData["MemberID"] = new SelectList(members, "ID", "FullName", Borrowing.MemberID);

            // Books: show Title + year as text (safe fields)
            var books = await _context.Book.ToListAsync();
            var bookItems = books.Select(b => new { b.ID, Display = b.Title + " (" + b.PublishingDate.Year + ")" }).ToList();
            ViewData["BookID"] = new SelectList(bookItems, "ID", "Display", Borrowing.BookID);

            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Re-populate select lists when returning page due to validation errors
                var members = await _context.Member.ToListAsync();
                ViewData["MemberID"] = new SelectList(members, "ID", "FullName", Borrowing.MemberID);

                var books = await _context.Book.ToListAsync();
                var bookItems = books.Select(b => new { b.ID, Display = b.Title + " (" + b.PublishingDate.Year + ")" }).ToList();
                ViewData["BookID"] = new SelectList(bookItems, "ID", "Display", Borrowing.BookID);

                return Page();
            }

            _context.Attach(Borrowing).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BorrowingExists(Borrowing.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool BorrowingExists(int id)
        {
            return _context.Borrowing.Any(e => e.ID == id);
        }
    }
}
