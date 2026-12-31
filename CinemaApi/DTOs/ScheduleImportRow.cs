
namespace CinemaApi.DTOs
{
    public class ScheduleImportRow
    {
        public string Movie { get; set; } = string.Empty;

        public string Hall { get; set; } = string.Empty;

        public string Start { get; set; } = string.Empty;

        public int Price { get; set; }
    }
}
