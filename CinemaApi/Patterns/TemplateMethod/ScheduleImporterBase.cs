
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

        // Template Method: defines the import workflow.
        public async Task<int> ImportAsync(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                throw new ArgumentException(
                    "Schedule content cannot be empty.");
            }

            // Step 1: Parse the format-specific content.
            var rows = Parse(content);

            // Step 2: Validate the imported records.
            await ValidateAsync(rows);

            // Step 3: Convert rows into database entities.
            var sessions = rows.Select(row => new Session
            {
                MovieId = row.MovieId,
                HallId = row.HallId,
                StartTime = row.StartTime,
                BasePrice = row.BasePrice
            }).ToList();

            // Step 4: Save the imported sessions.
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            await _context.Sessions.AddRangeAsync(sessions);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return sessions.Count;
        }

        // Each format must implement its own parser.
        protected abstract List<ScheduleImportRow> Parse(
            string content);

        // Shared validation for JSON and CSV imports.
        private async Task ValidateAsync(
            List<ScheduleImportRow> rows)
        {
            if (rows == null || rows.Count == 0)
            {
                throw new ArgumentException(
                    "The schedule contains no records.");
            }

            var movieIds = rows.Select(r => r.MovieId).Distinct();
            var hallIds = rows.Select(r => r.HallId).Distinct();

            var existingMovieIds = await _context.Movies
                .Where(m => movieIds.Contains(m.Id))
                .Select(m => m.Id)
                .ToListAsync();

            var existingHallIds = await _context.Halls
                .Where(h => hallIds.Contains(h.Id))
                .Select(h => h.Id)
                .ToListAsync();

            foreach (var row in rows)
            {
                if (!existingMovieIds.Contains(row.MovieId))
                {
                    throw new ArgumentException(
                        $"Movie {row.MovieId} does not exist.");
                }

                if (!existingHallIds.Contains(row.HallId))
                {
                    throw new ArgumentException(
                        $"Hall {row.HallId} does not exist.");
                }

                if (row.StartTime == default)
                {
                    throw new ArgumentException(
                        "Session start time is required.");
                }

                if (row.BasePrice <= 0)
                {
                    throw new ArgumentException(
                        "Base price must be greater than zero.");
                }
            }
        }
    }
}
