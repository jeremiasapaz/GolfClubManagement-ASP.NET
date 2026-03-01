using GolfClubManagement.Data;
using GolfClubManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GolfClubManagement.Pages.Members
{
    public class DetailsModel : PageModel
    {
        private readonly GolfClubContext _context;

        public DetailsModel(GolfClubContext context)
        {
            _context = context;
        }

        public Member Member { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var member = await _context.Members
                .Include(m => m.Bookings)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (member == null)
                return NotFound();

            Member = member;
            return Page();
        }
    }
}