using GolfClubManagement.Models;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GolfClubManagement.Data
{
    public class GolfClubContext : DbContext
    {
        public GolfClubContext(DbContextOptions<GolfClubContext> options)
            : base(options)
        {
        }

        public DbSet<Member> Members { get; set; }
        public DbSet<TeeTimeBooking> TeeTimeBookings { get; set; }
    }
}
