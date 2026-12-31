
using System.Text.Json;
using CinemaApi.DTOs;

namespace CinemaApi.Patterns.TemplateMethod
{
    public class JsonScheduleParser : IScheduleParser
    {
        public List<ScheduleImportRow> Parse(string content)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer
                .Deserialize<List<ScheduleImportRow>>(
                    content, options)
                ?? new List<ScheduleImportRow>();
        }
    }
}
