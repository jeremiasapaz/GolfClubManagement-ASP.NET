using GolfClubManagement.Data;
using GolfClubManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GolfClubManagement.Pages.Bookings
{
    public class CreateModel : PageModel
    {
        private readonly GolfClubContext _context;

        public CreateModel(GolfClubContext context)
        {
            _context = context;
        }

        [BindProperty]
        public TeeTimeBooking Booking { get; set; } = new();

        public SelectList MemberList { get; set; } = default!;
        public List<SelectListItem> TeeTimeSlots { get; set; } = [];

        public async Task<IActionResult> OnGetAsync()
        {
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

            // Server-side: member cannot book more than one game per day
            bool alreadyBooked = await _context.TeeTimeBookings
                .AnyAsync(b => b.MemberId == Booking.MemberId
                            && b.BookingDate.Date == Booking.BookingDate.Date);

            if (alreadyBooked)
            {
                ModelState.AddModelError(string.Empty,
                    "This member already has a booking on the selected date. Only one booking per day is allowed.");
                await PopulateDropdowns();
                return Page();
            }

            _context.TeeTimeBookings.Add(Booking);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Booking created successfully.";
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