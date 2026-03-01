using GolfClubManagement.Data;
using GolfClubManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GolfClubManagement.Pages.Bookings
{
    public class IndexModel : PageModel
    {
        private readonly GolfClubContext _context;

        public IndexModel(GolfClubContext context)
        {
            _context = context;
        }

        public IList<TeeTimeBooking> Bookings { get; set; } = [];
        public SelectList MemberList { get; set; } = default!;

        [BindProperty(SupportsGet = true)]
        public int? MemberFilter { get; set; }

        public async Task OnGetAsync()
        {
            MemberList = new SelectList(
                await _context.Members.OrderBy(m => m.Name).ToListAsync(),
                nameof(Member.Id),
                nameof(Member.Name));

            var query = _context.TeeTimeBookings
                .Include(b => b.Member)
                .AsQueryable();

            if (MemberFilter.HasValue)
            {
                query = query.Where(b => b.MemberId == MemberFilter.Value);
            }

            Bookings = await query
                .OrderBy(b => b.BookingDate)
                .ThenBy(b => b.TeeTime)
                .ToListAsync();
        }
    }
}