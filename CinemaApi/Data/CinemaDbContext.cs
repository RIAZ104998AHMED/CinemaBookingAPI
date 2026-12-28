using CinemaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaApi.Data
{
    public class CinemaDbContext : DbContext
    {
        public CinemaDbContext(DbContextOptions<CinemaDbContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<Hall> Halls { get; set; }
        public DbSet<Section> Sections { get; set; }
        public DbSet<Seat> Seats { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<BookingSeat> BookingSeats { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Store cinema session times without a time zone.
            modelBuilder.Entity<Session>()
                .Property(s => s.StartTime)
                .HasColumnType("timestamp without time zone");

            // Prevent duplicate seat positions within a section.
            modelBuilder.Entity<Seat>()
                .HasIndex(s => new
                {
                    s.SectionId,
                    s.RowNumber,
                    s.SeatNumber
                })
                .IsUnique();
        }
    }
}