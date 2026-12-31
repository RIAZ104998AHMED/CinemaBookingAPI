
using CinemaApi.Data;

namespace CinemaApi.Patterns.TemplateMethod
{
    public class JsonScheduleImporter : ScheduleImporterBase
    {
        public JsonScheduleImporter(CinemaDbContext context)
            : base(context)
        {
        }

        protected override IScheduleParser CreateParser()
        {
            return new JsonScheduleParser();
        }
    }
}
