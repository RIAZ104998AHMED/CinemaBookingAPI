
using System.Collections.Generic;

namespace CinemaApi.Models
{
    public class Section
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int HallId { get; set; }

        public int DisplayOrder { get; set; }

        // the hall that contains this section.
        public Hall Hall { get; set; } = null!;

        // all seats belonging to this section.
        public ICollection<Seat> Seats { get; set; } = new List<Seat>();
    }
}
