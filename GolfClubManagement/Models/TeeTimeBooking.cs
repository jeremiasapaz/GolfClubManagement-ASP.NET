using System.ComponentModel.DataAnnotations;

namespace GolfClubManagement.Models
{
    public class TeeTimeBooking
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "A member must be selected.")]
        [Display(Name = "Member")]
        public int MemberId { get; set; }

        public Member? Member { get; set; }

        [Required(ErrorMessage = "Booking date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Booking Date")]
        public DateTime BookingDate { get; set; }

        [Required(ErrorMessage = "Tee time is required.")]
        [Display(Name = "Tee Time")]
        public TimeSpan TeeTime { get; set; }

        [Required(ErrorMessage = "Player 1 name is required.")]
        [Display(Name = "Player 1 Name")]
        public string Player1Name { get; set; } = string.Empty;

        [Range(0, 54, ErrorMessage = "Handicap must be between 0 and 54.")]
        [Display(Name = "Player 1 Handicap")]
        public int Player1Handicap { get; set; }

        [Display(Name = "Player 2 Name")]
        public string? Player2Name { get; set; }

        [Range(0, 54, ErrorMessage = "Handicap must be between 0 and 54.")]
        [Display(Name = "Player 2 Handicap")]
        public int? Player2Handicap { get; set; }

        [Display(Name = "Player 3 Name")]
        public string? Player3Name { get; set; }

        [Range(0, 54, ErrorMessage = "Handicap must be between 0 and 54.")]
        [Display(Name = "Player 3 Handicap")]
        public int? Player3Handicap { get; set; }

        [Display(Name = "Player 4 Name")]
        public string? Player4Name { get; set; }

        [Range(0, 54, ErrorMessage = "Handicap must be between 0 and 54.")]
        [Display(Name = "Player 4 Handicap")]
        public int? Player4Handicap { get; set; }
    }
}