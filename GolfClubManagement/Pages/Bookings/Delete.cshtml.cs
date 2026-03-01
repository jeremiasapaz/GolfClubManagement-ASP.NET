using GolfClubManagement.Data;
using GolfClubManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GolfClubManagement.Pages.Bookings
{
    public class DeleteModel : PageModel
    {
        private readonly GolfClubContext _context;

        public DeleteModel(GolfClubContext context)
        {
            _context = context;
        }

        [BindProperty]
        public TeeTimeBooking Booking { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var booking = await _context.TeeTimeBookings
                .Include(b => b.Member)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
                return NotFound();

            Booking = booking;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var booking = await _context.TeeTimeBookings.FindAsync(id);
            if (booking != null)
            {
                _context.TeeTimeBookings.Remove(booking);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Booking deleted successfully.";
            }

            return RedirectToPage("Index");
        }
    }
}