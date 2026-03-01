using GolfClubManagement.Data;
using GolfClubManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GolfClubManagement.Pages.Members
{
    public class CreateModel : PageModel
    {
        private readonly GolfClubContext _context;

        public CreateModel(GolfClubContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Member Member { get; set; } = new();

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Members.Add(Member);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Member created successfully.";
            return RedirectToPage("Index");
        }
    }
}