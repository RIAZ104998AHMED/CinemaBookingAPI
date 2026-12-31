
namespace CinemaApi.DTOs
{
    public class ScheduleImportRow
    {
        public int MovieId { get; set; }

        public int HallId { get; set; }

        public DateTime StartTime { get; set; }

        public int BasePrice { get; set; }
    }
}
