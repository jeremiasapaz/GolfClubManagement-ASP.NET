using GolfClubManagement.Data;
using GolfClubManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GolfClubManagement.Pages.Members
{
    public class EditModel : PageModel
    {
        private readonly GolfClubContext _context;

        public EditModel(GolfClubContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Member Member { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var member = await _context.Members.FindAsync(id);
            if (member == null)
                return NotFound();

            Member = member;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            _context.Attach(Member).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Members.AnyAsync(m => m.Id == Member.Id))
                    return NotFound();
                throw;
            }

            TempData["SuccessMessage"] = "Member updated successfully.";
            return RedirectToPage("Index");
        }
    }
}