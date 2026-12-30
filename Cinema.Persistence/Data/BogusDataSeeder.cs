using Bogus;
using Cinema.Shared.Enums;
using Microsoft.AspNetCore.Identity;

namespace Cinema.Persistence.Data
{
    public sealed class BogusDataSeeder(
        ApplicationDbContext _dbContext,
        UserManager<User> _userManager,
        RoleManager<IdentityRole<Guid>> _roleManager)
    {
        private static readonly Genre[] SingleGenres = Enum.GetValues<Genre>()
            .Where(g => g != Genre.None)
            .ToArray();

        private static readonly HallType[] HallTypes = Enum.GetValues<HallType>();
        private static readonly SeatType[] SeatTypes = Enum.GetValues<SeatType>();
        private static readonly PaymentMethod[] OnlineMethods = [PaymentMethod.Card, PaymentMethod.Wallet, PaymentMethod.FawryPay];

        public async Task SeedAsync(
            int usersCount = 6500,
            int moviesCount = 120,
            int hallsCount = 6,
            int showtimesPerHall = 50,
            int bookingsCount = 150,
            int reviewsCount = 1200,
            CancellationToken cancellationToken = default)
        {
            Randomizer.Seed = new Random(42);

            var users = await SeedUsersAsync(usersCount, cancellationToken);
            var movies = await SeedMoviesAsync(moviesCount, cancellationToken);
            var (halls, seats) = await SeedHallsAndSeatsAsync(hallsCount, cancellationToken: cancellationToken);
            var showtimes = await SeedShowtimesAsync(movies, halls, showtimesPerHall, cancellationToken);
            await SeedBookingsTicketsAndPaymentsAsync(users, showtimes, seats, bookingsCount, cancellationToken);
            await SeedReviewsAsync(users, movies, reviewsCount, cancellationToken);
        }

        public async Task<List<User>> SeedUsersAsync(int count, CancellationToken cancellationToken = default)
        {
            if (!await _roleManager.RoleExistsAsync("User"))
                await _roleManager.CreateAsync(new IdentityRole<Guid>("User"));

            var existingEmails = (await _dbContext.Users
                .AsNoTracking()
                .Where(u => u.Email != null)
                .Select(u => u.Email!)
                .ToListAsync(cancellationToken))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var faker = new Faker<User>()
                .RuleFor(u => u.Id, _ => Guid.CreateVersion7())
                .RuleFor(u => u.FirstName, f => Truncate(f.Name.FirstName(), 50))
                .RuleFor(u => u.LastName, f => Truncate(f.Name.LastName(), 50))
                .RuleFor(u => u.Email, (f, u) => Truncate(f.Internet.Email(u.FirstName, u.LastName), 256))
                .RuleFor(u => u.UserName, (_, u) => u.Email)
                .RuleFor(u => u.EmailConfirmed, _ => true)
                .RuleFor(u => u.PhoneNumber, f => Truncate(f.Phone.PhoneNumber("01#########"), 15))
                .RuleFor(u => u.BirthDate, f => DateOnly.FromDateTime(f.Date.Past(40, DateTime.UtcNow.AddYears(-16))))
                .RuleFor(u => u.CreatedAt, f => f.Date.Past(1, DateTime.UtcNow));

            var created = new List<User>(count);
            var attempts = 0;

            while (created.Count < count && attempts < count * 3)
            {
                attempts++;
                var user = faker.Generate();
                if (user.Email is null || !existingEmails.Add(user.Email))
                    continue;

                var result = await _userManager.CreateAsync(user, "Test@12345");
                if (!result.Succeeded)
                    continue;

                await _userManager.AddToRoleAsync(user, "User");
                created.Add(user);
            }

            return created;
        }

        public async Task<List<Movie>> SeedMoviesAsync(int count, CancellationToken cancellationToken = default)
        {
            var existingTitles = (await _dbContext.Movies
                .AsNoTracking()
                .Select(m => m.Title)
                .ToListAsync(cancellationToken))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var faker = new Faker<Movie>()
                .RuleFor(m => m.Id, _ => Guid.CreateVersion7())
                .RuleFor(m => m.Title, f => Truncate($"{f.Hacker.Adjective()} {f.Lorem.Word()} {f.Random.Int(1, 9999)}", 100))
                .RuleFor(m => m.DurationMinutes, f => f.Random.Int(80, 185))
                .RuleFor(m => m.Genres, f =>
                {
                    var picked = f.PickRandom(SingleGenres, f.Random.Int(1, 3));
                    return picked.Aggregate(Genre.None, (acc, g) => acc | g);
                })
                .RuleFor(m => m.AvgRating, _ => 0)
                .RuleFor(m => m.RatingsCount, _ => 0)
                .RuleFor(m => m.PosterUrl, f => Truncate(f.Image.PicsumUrl(400, 600), 300))
                .RuleFor(m => m.PromoUrl, f => $"https://www.youtube.com/watch?v={f.Random.AlphaNumeric(11)}")
                .RuleFor(m => m.IsActive, f => f.Random.Bool(0.9f));

            var movies = new List<Movie>(count);
            while (movies.Count < count)
            {
                var movie = faker.Generate();
                if (!existingTitles.Add(movie.Title))
                    continue;

                movies.Add(movie);
            }

            await _dbContext.Movies.AddRangeAsync(movies, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return movies;
        }

        public async Task<(List<Hall> Halls, List<Seat> Seats)> SeedHallsAndSeatsAsync(
            int hallsCount,
            int rowsPerHall = 6,
            int seatsPerRow = 10,
            CancellationToken cancellationToken = default)
        {
            var hallFaker = new Faker<Hall>()
                .RuleFor(h => h.Id, _ => Guid.CreateVersion7())
                .RuleFor(h => h.Name, f => Truncate($"Hall {f.Random.AlphaNumeric(4).ToUpperInvariant()}", 50))
                .RuleFor(h => h.Capacity, _ => rowsPerHall * seatsPerRow)
                .RuleFor(h => h.Type, f => f.PickRandom(HallTypes))
                .RuleFor(h => h.IsActive, _ => true);

            var halls = hallFaker.Generate(hallsCount);
            var seats = new List<Seat>(hallsCount * rowsPerHall * seatsPerRow);
            var faker = new Faker();

            foreach (var hall in halls)
            {
                for (var r = 0; r < rowsPerHall; r++)
                {
                    var rowLabel = ((char)('A' + r)).ToString();
                    for (var s = 1; s <= seatsPerRow; s++)
                    {
                        seats.Add(new Seat
                        {
                            Id = Guid.CreateVersion7(),
                            HallId = hall.Id,
                            RowLabel = rowLabel,
                            SeatNumber = s,
                            Type = r == rowsPerHall - 1 ? SeatType.VIP : faker.PickRandom(SeatTypes)
                        });
                    }
                }
            }

            await _dbContext.Halls.AddRangeAsync(halls, cancellationToken);
            await _dbContext.Seats.AddRangeAsync(seats, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return (halls, seats);
        }

        public async Task<List<Showtime>> SeedShowtimesAsync(
            IReadOnlyList<Movie> movies,
            IReadOnlyList<Hall> halls,
            int showtimesPerHall,
            CancellationToken cancellationToken = default)
        {
            var activeMovies = movies.Where(m => m.IsActive).ToList();
            if (activeMovies.Count == 0 || halls.Count == 0)
                return [];

            var faker = new Faker();
            var showtimes = new List<Showtime>(halls.Count * showtimesPerHall);
            var baseDate = DateTime.UtcNow.Date.AddDays(-15);

            foreach (var hall in halls)
            {
                var usedSlots = new HashSet<DateTime>();
                var slotIndex = 0;

                while (usedSlots.Count < showtimesPerHall)
                {
                    var dayOffset = slotIndex / 3;
                    var hour = (slotIndex % 3) switch
                    {
                        0 => 13,
                        1 => 17,
                        _ => 21
                    };
                    slotIndex++;

                    var startTime = baseDate.AddDays(dayOffset).AddHours(hour);
                    if (!usedSlots.Add(startTime))
                        continue;

                    var movie = faker.PickRandom(activeMovies);
                    showtimes.Add(new Showtime
                    {
                        Id = Guid.CreateVersion7(),
                        HallId = hall.Id,
                        MovieId = movie.Id,
                        StartTime = startTime,
                        Price = Math.Round(faker.Random.Decimal(80m, 250m), 2)
                    });
                }
            }

            await _dbContext.Showtimes.AddRangeAsync(showtimes, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return showtimes;
        }

        public async Task SeedBookingsTicketsAndPaymentsAsync(
            IReadOnlyList<User> users,
            IReadOnlyList<Showtime> showtimes,
            IReadOnlyList<Seat> seats,
            int bookingsCount,
            CancellationToken cancellationToken = default)
        {
            if (users.Count == 0 || showtimes.Count == 0 || seats.Count == 0)
                return;

            var seatsByHall = seats
                .GroupBy(s => s.HallId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var takenSeatsByShowtime = new Dictionary<Guid, HashSet<Guid>>();
            var faker = new Faker();

            var bookings = new List<Booking>(bookingsCount);
            var tickets = new List<Ticket>(bookingsCount * 2);
            var payments = new List<Payment>(bookingsCount);

            for (var i = 0; i < bookingsCount; i++)
            {
                var showtime = faker.PickRandom<Showtime>(showtimes);
                if (!seatsByHall.TryGetValue(showtime.HallId, out var hallSeats) || hallSeats.Count == 0)
                    continue;

                if (!takenSeatsByShowtime.TryGetValue(showtime.Id, out var taken))
                {
                    taken = [];
                    takenSeatsByShowtime[showtime.Id] = taken;
                }

                var availableSeats = hallSeats.Where(s => !taken.Contains(s.Id)).ToList();
                if (availableSeats.Count == 0)
                    continue;

                var seatCount = Math.Min(faker.Random.Int(1, 4), availableSeats.Count);
                var selectedSeats = faker.PickRandom(availableSeats, seatCount).ToList();
                foreach (var seat in selectedSeats)
                    taken.Add(seat.Id);

                var createdAt = faker.Date.Between(
                    DateTime.UtcNow.AddDays(-20),
                    DateTime.UtcNow.AddMinutes(-5));

                var status = faker.Random.WeightedRandom(
                    [BookingStatus.Completed, BookingStatus.Pending, BookingStatus.Cancelled, BookingStatus.Expired, BookingStatus.Refunded],
                    [0.65f, 0.08f, 0.10f, 0.07f, 0.10f]);

                var bookingId = Guid.CreateVersion7();
                var booking = new Booking
                {
                    Id = bookingId,
                    UserId = faker.PickRandom<User>(users).Id,
                    CreatedAt = createdAt,
                    ExpiresAt = createdAt.AddMinutes(15),
                    Status = status
                };
                bookings.Add(booking);

                var bookingTickets = selectedSeats.Select(seat => new Ticket
                {
                    Id = Guid.CreateVersion7(),
                    BookingId = bookingId,
                    SeatId = seat.Id,
                    ShowtimeId = showtime.Id,
                    Price = showtime.Price,
                    UsedAt = status == BookingStatus.Completed && showtime.StartTime < DateTime.UtcNow && faker.Random.Bool(0.8f)
                        ? showtime.StartTime.AddMinutes(-faker.Random.Int(5, 25))
                        : null
                }).ToList();

                if (status is not (BookingStatus.Cancelled or BookingStatus.Refunded))
                    tickets.AddRange(bookingTickets);

                if (status is BookingStatus.Completed or BookingStatus.Cancelled or BookingStatus.Refunded)
                {
                    var isWalkIn = faker.Random.Bool(0.25f);
                    var method = isWalkIn ? PaymentMethod.Cash : faker.PickRandom(OnlineMethods);
                    var provider = isWalkIn ? PaymentProvider.None : method == PaymentMethod.FawryPay ? PaymentProvider.Fawry : PaymentProvider.Paymob;

                    payments.Add(new Payment
                    {
                        Id = Guid.CreateVersion7(),
                        BookingId = bookingId,
                        Amount = bookingTickets.Sum(t => t.Price),
                        Method = method,
                        Provider = provider,
                        Status = PaymentStatus.Success,
                        TransactionRef = provider == PaymentProvider.None ? null : $"TXN-{Guid.CreateVersion7():N}",
                        CreatedAt = createdAt,
                        PaidAt = createdAt.AddMinutes(faker.Random.Int(1, 10))
                    });
                }
                else if (status == BookingStatus.Pending && faker.Random.Bool(0.4f))
                {
                    payments.Add(new Payment
                    {
                        Id = Guid.CreateVersion7(),
                        BookingId = bookingId,
                        Amount = bookingTickets.Sum(t => t.Price),
                        Method = PaymentMethod.Card,
                        Provider = PaymentProvider.Paymob,
                        Status = PaymentStatus.Pending,
                        TransactionRef = $"TXN-{Guid.CreateVersion7():N}",
                        CreatedAt = createdAt
                    });
                }
            }

            await _dbContext.Bookings.AddRangeAsync(bookings, cancellationToken);
            await _dbContext.Tickets.AddRangeAsync(tickets, cancellationToken);
            await _dbContext.Payments.AddRangeAsync(payments, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task SeedReviewsAsync(
            IReadOnlyList<User> users,
            IReadOnlyList<Movie> movies,
            int count,
            CancellationToken cancellationToken = default)
        {
            if (users.Count == 0 || movies.Count == 0)
                return;

            var existingPairs = (await _dbContext.Reviews
                .AsNoTracking()
                .Select(r => new { r.UserId, r.MovieId })
                .ToListAsync(cancellationToken))
                .Select(x => (x.UserId, x.MovieId))
                .ToHashSet();

            var faker = new Faker();
            var reviews = new List<Review>(count);
            var attempts = 0;

            while (reviews.Count < count && attempts < count * 5)
            {
                attempts++;
                var userId = faker.PickRandom<User>(users).Id;
                var movieId = faker.PickRandom<Movie>(movies).Id;
                if (!existingPairs.Add((userId, movieId)))
                    continue;

                reviews.Add(new Review
                {
                    Id = Guid.CreateVersion7(),
                    UserId = userId,
                    MovieId = movieId,
                    Rating = faker.Random.Int(1, 5),
                    Comment = faker.Random.Bool(0.8f) ? Truncate(faker.Lorem.Sentence(10), 500) : null,
                    CreatedAt = faker.Date.Past(1, DateTime.UtcNow)
                });
            }

            if (reviews.Count == 0)
                return;

            await _dbContext.Reviews.AddRangeAsync(reviews, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var movieIds = reviews.Select(r => r.MovieId).Distinct().ToList();
            var movieStats = await _dbContext.Reviews
                .AsNoTracking()
                .Where(r => movieIds.Contains(r.MovieId))
                .GroupBy(r => r.MovieId)
                .Select(g => new { MovieId = g.Key, Avg = g.Average(r => r.Rating), Count = g.Count() })
                .ToListAsync(cancellationToken);

            var trackedMovies = await _dbContext.Movies
                .Where(m => movieIds.Contains(m.Id))
                .ToListAsync(cancellationToken);

            foreach (var movie in trackedMovies)
            {
                var stat = movieStats.FirstOrDefault(s => s.MovieId == movie.Id);
                if (stat is null) continue;
                movie.AvgRating = Math.Round(stat.Avg, 2);
                movie.RatingsCount = stat.Count;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        private static string Truncate(string value, int maxLength)
            => value.Length <= maxLength ? value : value[..maxLength];
    }
}