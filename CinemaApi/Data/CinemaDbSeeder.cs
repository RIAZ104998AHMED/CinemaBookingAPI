
using CinemaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaApi.Data
{
    public static class CinemaDbSeeder
    {
        public static async Task SeedAsync(CinemaDbContext db)
        {
            // Do not insert the initial data a second time.
            if (await db.Movies.AnyAsync())
                return;

            // Keep the seeding operations together.
            await using var transaction =
                await db.Database.BeginTransactionAsync();

            // 1. Create the required movies.
            var movies = new[]
            {
                new Movie { Id = 1, Title = "Space Trip", DurationMinutes = 120 },
                new Movie { Id = 2, Title = "Green Forest", DurationMinutes = 95 },
                new Movie { Id = 3, Title = "Last Train", DurationMinutes = 110 }
            };

            await db.Movies.AddRangeAsync(movies);

            // 2. Create the cinema halls.
            var hall1 = new Hall { Id = 1, Name = "Hall 1" };
            var hall2 = new Hall { Id = 2, Name = "Hall 2" };

            await db.Halls.AddRangeAsync(hall1, hall2);

            // 3. Create seating sections.
            var stalls1 = new Section
            {
                Id = 1,
                Name = "Stalls",
                Hall = hall1,
                DisplayOrder = 1
            };

            var balcony1 = new Section
            {
                Id = 2,
                Name = "Balcony",
                Hall = hall1,
                DisplayOrder = 2
            };

            var stalls2 = new Section
            {
                Id = 3,
                Name = "Stalls",
                Hall = hall2,
                DisplayOrder = 1
            };

            await db.Sections.AddRangeAsync(
                stalls1, balcony1, stalls2);

            // 4. Generate the 98 physical seats.
            var seats = new List<Seat>();
            int seatId = 1;

            void AddSeats(Section section, int rows, int seatsPerRow)
            {
                for (int row = 1; row <= rows; row++)
                {
                    for (int number = 1; number <= seatsPerRow; number++)
                    {
                        seats.Add(new Seat
                        {
                            Id = seatId++,
                            Section = section,
                            RowNumber = row,
                            SeatNumber = number
                        });
                    }
                }
            }

            AddSeats(stalls1, 5, 10);
            AddSeats(balcony1, 2, 8);
            AddSeats(stalls2, 4, 8);

            await db.Seats.AddRangeAsync(seats);

            // 5. Calculate session 4's dynamic start time.
            var dynamicStart = DateTime.Now.AddMinutes(30);

            dynamicStart = new DateTime(
                dynamicStart.Year,
                dynamicStart.Month,
                dynamicStart.Day,
                dynamicStart.Hour,
                dynamicStart.Minute,
                0
            );

            // 6. Create the four required movie sessions.
            var sessions = new[]
            {
                new Session
                {
                    Id = 1,
                    Movie = movies[0],
                    Hall = hall1,
                    StartTime = new DateTime(2027, 3, 1, 14, 0, 0),
                    BasePrice = 400
                },
                new Session
                {
                    Id = 2,
                    Movie = movies[0],
                    Hall = hall1,
                    StartTime = new DateTime(2027, 3, 1, 19, 0, 0),
                    BasePrice = 400
                },
                new Session
                {
                    Id = 3,
                    Movie = movies[1],
                    Hall = hall2,
                    StartTime = new DateTime(2027, 3, 2, 12, 0, 0),
                    BasePrice = 300
                },
                new Session
                {
                    Id = 4,
                    Movie = movies[2],
                    Hall = hall2,
                    StartTime = dynamicStart,
                    BasePrice = 350
                }
            };

            await db.Sessions.AddRangeAsync(sessions);

            // 7. Save everything to PostgreSQL.
            await db.SaveChangesAsync();

            // 8. Advance identity counters after assigning fixed IDs.
            await db.Database.ExecuteSqlRawAsync("""
                ALTER TABLE "Movies" ALTER COLUMN "Id" RESTART WITH 4;
                ALTER TABLE "Halls" ALTER COLUMN "Id" RESTART WITH 3;
                ALTER TABLE "Sections" ALTER COLUMN "Id" RESTART WITH 4;
                ALTER TABLE "Seats" ALTER COLUMN "Id" RESTART WITH 99;
                ALTER TABLE "Sessions" ALTER COLUMN "Id" RESTART WITH 5;
                """);

            await transaction.CommitAsync();
        }
    }
}
