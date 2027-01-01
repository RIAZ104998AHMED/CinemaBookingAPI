
namespace CinemaApi.DTOs
{
    public class ScheduleImportResult
    {
        public int Imported { get; set; }

        public int Skipped { get; set; }

        public List<string> Errors { get; set; } = new();
    }
}
