using System.Collections.Generic;
using static System.Collections.Specialized.BitVector32;

namespace CinemaApi.Models
{
    public class Movie
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public int DurationMinutes { get; set; }

        //This represents the relationship between a movie and its screenings.
        //because, One movie can be shown several times during a day.
        public ICollection<Session> Sessions { get; set; }
            = new List<Session>();
    }
}