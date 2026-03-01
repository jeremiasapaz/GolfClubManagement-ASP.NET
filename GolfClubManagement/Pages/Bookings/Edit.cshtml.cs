using GolfClubManagement.Data;
using GolfClubManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GolfClubManagement.Pages.Bookings
{
    public class EditModel : PageModel
    {
        private readonly GolfClubContext _context;

        public EditModel(GolfClubContext context)
        {
            _context = context;
        }

        [BindProperty]
        public TeeTimeBooking Booking { get; set; } = new();

        public SelectList MemberList { get; set; } = default!;
        public List<SelectListItem> TeeTimeSlots { get; set; } = [];

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var booking = await _context.TeeTimeBookings.FindAsync(id);
            if (booking == null)
                return NotFound();

            Booking = booking;
            await PopulateDropdowns();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns();
                return Page();
            }

            // Server-side: one booking per day (exclude current booking)
            bool alreadyBooked = await _context.TeeTimeBookings
                .AnyAsync(b => b.MemberId == Booking.MemberId
                            && b.BookingDate.Date == Booking.BookingDate.Date
                            && b.Id != Booking.Id);

            if (alreadyBooked)
            {
                ModelState.AddModelError(string.Empty,
                    "This member already has a booking on the selected date.");
                await PopulateDropdowns();
                return Page();
            }

            _context.Attach(Booking).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.TeeTimeBookings.AnyAsync(b => b.Id == Booking.Id))
                    return NotFound();
                throw;
            }

            TempData["SuccessMessage"] = "Booking updated successfully.";
            return RedirectToPage("Index");
        }

        private async Task PopulateDropdowns()
        {
            MemberList = new SelectList(
                await _context.Members.OrderBy(m => m.Name).ToListAsync(),
                nameof(Member.Id),
                nameof(Member.Name));

            TeeTimeSlots = [];
            for (int hour = 7; hour <= 18; hour++)
            {
                for (int min = 0; min < 60; min += 15)
                {
                    var ts = new TimeSpan(hour, min, 0);
                    TeeTimeSlots.Add(new SelectListItem(
                        ts.ToString(@"hh\:mm"),
                        ts.ToString()));
                }
            }
        }
    }
}