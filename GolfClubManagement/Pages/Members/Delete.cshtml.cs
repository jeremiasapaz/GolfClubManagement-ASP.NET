using GolfClubManagement.Data;
using GolfClubManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GolfClubManagement.Pages.Members
{
    public class DeleteModel : PageModel
    {
        private readonly GolfClubContext _context;

        public DeleteModel(GolfClubContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Member Member { get; set; } = default!;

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

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var member = await _context.Members.FindAsync(id);
            if (member != null)
            {
                _context.Members.Remove(member);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Member deleted successfully.";
            }

            return RedirectToPage("Index");
        }
    }
}