
using CinemaApi.Data;

namespace CinemaApi.Patterns.TemplateMethod
{
    public class CsvScheduleImporter : ScheduleImporterBase
    {
        public CsvScheduleImporter(CinemaDbContext context)
            : base(context)
        {
        }

        // Factory Method implementation for CSV.
        protected override IScheduleParser CreateParser()
        {
            return new CsvScheduleParser();
        }
    }
}
