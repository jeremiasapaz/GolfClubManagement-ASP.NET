using System.ComponentModel.DataAnnotations;

namespace GolfClubManagement.Models
{
    public class Member
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Membership number is required.")]
        [RegularExpression(@"^\d{8}$", ErrorMessage = "Must be exactly 8 digits.")]
        [Display(Name = "Membership Number")]
        public string MembershipNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Gender is required.")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "Handicap is required.")]
        [Range(0, 54, ErrorMessage = "Handicap must be between 0 and 54.")]
        public int Handicap { get; set; }

        public ICollection<TeeTimeBooking>? Bookings { get; set; }
    }
}