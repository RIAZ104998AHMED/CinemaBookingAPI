
using System.Collections.Generic;
using static System.Collections.Specialized.BitVector32;

namespace CinemaApi.Models
{
    public class Hall
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        // for multiple seating sections.
        public ICollection<Section> Sections { get; set; } = new List<Section>();

        // for multiple movie sessions.
        public ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}
