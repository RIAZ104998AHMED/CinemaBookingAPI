//Session.cs represents a particular screening of a movie.

using System;
using System.Collections.Generic;

namespace CinemaApi.Models
{
    public class Session
    {
        public int Id { get; set; }

        public int MovieId { get; set; }

        public int HallId { get; set; }

        public DateTime StartTime { get; set; }

        public int BasePrice { get; set; }

        // Navigation properties
        public Movie Movie { get; set; } = null!;

        public Hall Hall { get; set; } = null!;

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}