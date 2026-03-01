using GolfClubManagement.Data;
using GolfClubManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GolfClubManagement.Pages.Members
{
    public class IndexModel : PageModel
    {
        private readonly GolfClubContext _context;

        public IndexModel(GolfClubContext context)
        {
            _context = context;
        }

        public IList<Member> Members { get; set; } = [];

        [BindProperty(SupportsGet = true)]
        public string? GenderFilter { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? HandicapRange { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SortOrder { get; set; }

        public async Task OnGetAsync()
        {
            var query = _context.Members.AsQueryable();

            // Filter by gender
            if (!string.IsNullOrEmpty(GenderFilter))
            {
                query = query.Where(m => m.Gender == GenderFilter);
            }

            // Filter by handicap range
            query = HandicapRange switch
            {
                "below10" => query.Where(m => m.Handicap < 10),
                "11to20" => query.Where(m => m.Handicap >= 11 && m.Handicap <= 20),
                "above20" => query.Where(m => m.Handicap > 20),
                _ => query
            };

            // Sort
            query = SortOrder switch
            {
                "name_asc" => query.OrderBy(m => m.Name),
                "name_desc" => query.OrderByDescending(m => m.Name),
                "handicap_asc" => query.OrderBy(m => m.Handicap),
                "handicap_desc" => query.OrderByDescending(m => m.Handicap),
                _ => query.OrderBy(m => m.Name)
            };

            Members = await query.ToListAsync();
        }
    }
}