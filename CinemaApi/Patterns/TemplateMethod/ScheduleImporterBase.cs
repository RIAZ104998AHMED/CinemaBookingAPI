
using System.Globalization;
using CinemaApi.Data;
using CinemaApi.DTOs;
using CinemaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaApi.Patterns.TemplateMethod
{
    public abstract class ScheduleImporterBase
    {
        private readonly CinemaDbContext _context;

        protected ScheduleImporterBase(CinemaDbContext context)
        {
            _context = context;
        }

        // Factory Metho
        protected abstract IScheduleParser CreateParser();

        //  shared import workflow.
        public async Task<ScheduleImportResult> ImportAsync(
            string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                throw new ArgumentException(
                    "Schedule content cannot be empty.");
            }

            var parser = CreateParser();
            var rows = parser.Parse(content);

            var result = new ScheduleImportResult();
            var validSessions = new List<Session>();

            var movies = await _context.Movies
                .AsNoTracking()
                .ToListAsync();

            var halls = await _context.Halls
                .AsNoTracking()
                .ToListAsync();

            var rowNumber = 0;

            foreach (var row in rows)
            {
                rowNumber++;

                if (row == null)
                {
                    result.Skipped++;
                    result.Errors.Add(
                        $"Row {rowNumber}: Empty record.");
                    continue;
                }

                var movie = movies.FirstOrDefault(m =>
                    string.Equals(
                        m.Title,
                        row.Movie?.Trim(),
                        StringComparison.OrdinalIgnoreCase));

                if (movie == null)
                {
                    result.Skipped++;
                    result.Errors.Add(
                        $"Row {rowNumber}: Movie '{row.Movie}' not found.");
                    continue;
                }

                var hall = halls.FirstOrDefault(h =>
                    string.Equals(
                        h.Name,
                        row.Hall?.Trim(),
                        StringComparison.OrdinalIgnoreCase));

                if (hall == null)
                {
                    result.Skipped++;
                    result.Errors.Add(
                        $"Row {rowNumber}: Hall '{row.Hall}' not found.");
                    continue;
                }

                if (!DateTime.TryParseExact(
                    row.Start,
                    new[]
                    {
                        "yyyy-MM-ddTHH:mm",
                        "yyyy-MM-ddTHH:mm:ss"
                    },
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var startTime))
                {
                    result.Skipped++;
                    result.Errors.Add(
                        $"Row {rowNumber}: Invalid start date.");
                    continue;
                }

                if (row.Price <= 0)
                {
                    result.Skipped++;
                    result.Errors.Add(
                        $"Row {rowNumber}: Price must be positive.");
                    continue;
                }

                validSessions.Add(new Session
                {
                    MovieId = movie.Id,
                    HallId = hall.Id,
                    StartTime = startTime,
                    BasePrice = row.Price
                });
            }

            if (validSessions.Count > 0)
            {
                await using var transaction =
                    await _context.Database
                        .BeginTransactionAsync();

                await _context.Sessions
                    .AddRangeAsync(validSessions);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }

            result.Imported = validSessions.Count;

            return result;
        }
    }
}
