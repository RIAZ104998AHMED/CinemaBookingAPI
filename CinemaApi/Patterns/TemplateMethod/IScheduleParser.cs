
using CinemaApi.DTOs;

namespace CinemaApi.Patterns.TemplateMethod
{
    public interface IScheduleParser
    {
        List<ScheduleImportRow> Parse(string content);
    }
}
