
using CinemaApi.DTOs;
using System.Globalization;
using System.Text;

namespace CinemaApi.Patterns.TemplateMethod
{
    public class CsvScheduleParser : IScheduleParser
    {
        public List<ScheduleImportRow> Parse(string content)
        {
            var records = new List<ScheduleImportRow>();

            using var reader = new StringReader(content);

            string? line;
            int lineNumber = 0;

            while ((line = reader.ReadLine()) != null)
            {
                lineNumber++;

                if (string.IsNullOrWhiteSpace(line))
                    continue;
 
                line = line.TrimStart('\uFEFF');

                // Skip the expected CSV header.
                if (lineNumber == 1 &&
                    line.StartsWith(
                        "movie;hall;start;price",
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                // Separate the four CSV columns.
                var columns = line.Split(';');

                if (columns.Length != 4)
                {
                    throw new FormatException(
                        $"Line {lineNumber}: Expected 4 columns.");
                }

                var movie = columns[0].Trim();
                var hall = columns[1].Trim();
                var start = columns[2].Trim();
                var priceText = columns[3].Trim();

                // Invalid prices are passed to validation.
                int price = int.TryParse(
                    priceText,
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out int parsedPrice)
                    ? parsedPrice
                    : 0;

                records.Add(new ScheduleImportRow
                {
                    Movie = movie,
                    Hall = hall,
                    Start = start,
                    Price = price
                });
            }

            return records;
        }
    }
}
