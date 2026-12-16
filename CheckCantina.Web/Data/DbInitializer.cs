using CheckCantina.Web.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CheckCantina.Web.Data;

/// <summary>
/// Populează baza de date la pornire cu utilizatori UPB, cantine, meniuri, recenzii și cupoane.
/// </summary>
public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);

        var now = DateTime.UtcNow;

        if (!await context.Users.AnyAsync(cancellationToken))
        {
            var hasher = new PasswordHasher<User>();

            var admin = new User
            {
                FullName = "Administrator Cantine UPB",
                Email = "admin@upb.ro",
                Role = UserRole.Admin,
                CreatedAtUtc = now
            };
            admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");

            var student = new User
            {
                FullName = "Andrei Popescu",
                Email = "andrei.popescu@stud.upb.ro",
                Role = UserRole.Student,
                CreatedAtUtc = now
            };
            student.PasswordHash = hasher.HashPassword(student, "Student123!");

            await context.Users.AddRangeAsync(new[] { admin, student }, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
        }

        if (!await context.Cantinas.AnyAsync(cancellationToken))
        {
            var regieR3 = new Cantina
            {
                Name = "Cantina Regie R3",
                Location = "Campus Regie, Splaiul Independenței nr. 290",
                Schedule = "Luni - Vineri: 11:30 - 16:30",
                CreatedAtUtc = now,
                UpdatedAtUtc = now,
                MenuItems = new List<MenuItem>
                {
                    new() { Name = "Ciorbă de văcuță", Category = MenuCategory.SupeCiorbe, Price = 9.50m, AvailablePortions = 42, IsAvailable = true, UpdatedAtUtc = now },
                    new() { Name = "Supă cremă de legume cu crutoane", Category = MenuCategory.SupeCiorbe, Price = 8.00m, AvailablePortions = 18, IsAvailable = true, UpdatedAtUtc = now },
                    new() { Name = "Șnițel de pui crocant", Category = MenuCategory.FelPrincipal, Price = 14.50m, AvailablePortions = 35, IsAvailable = true, UpdatedAtUtc = now },
                    new() { Name = "Ceafă de porc la grătar", Category = MenuCategory.FelPrincipal, Price = 16.00m, AvailablePortions = 20, IsAvailable = true, UpdatedAtUtc = now },
                    new() { Name = "Piure de cartofi cu unt", Category = MenuCategory.Garnituri, Price = 6.50m, AvailablePortions = 50, IsAvailable = true, UpdatedAtUtc = now },
                    new() { Name = "Orez sârbesc cu legume", Category = MenuCategory.Garnituri, Price = 6.00m, AvailablePortions = 0, IsAvailable = false, UpdatedAtUtc = now },
                    new() { Name = "Clătite cu gem de vișine (2 buc.)", Category = MenuCategory.Desert, Price = 7.50m, AvailablePortions = 28, IsAvailable = true, UpdatedAtUtc = now }
                },
                Reviews = new List<Review>
                {
                    new() { AuthorName = "Andrei M. (ACS)", FoodRating = 5, StaffRating = 4, ExperienceRating = 5, HallRating = 4, Comment = "Porții foarte generoase și prețuri excelente pentru studenți.", CreatedAtUtc = now.AddDays(-2) },
                    new() { AuthorName = "Elena P. (ETTI)", FoodRating = 5, StaffRating = 5, ExperienceRating = 4, HallRating = 4, Comment = "Ciorba de văcuță și șnițelul sunt excelente, iar personalul se mișcă repede.", CreatedAtUtc = now.AddDays(-1) }
                }
            };

            var leu = new Cantina
            {
                Name = "Cantina Leu",
                Location = "Complex Leu, Bd. Iuliu Maniu nr. 1-3",
                Schedule = "Luni - Vineri: 11:30 - 15:30",
                CreatedAtUtc = now,
                UpdatedAtUtc = now,
                MenuItems = new List<MenuItem>
                {
                    new() { Name = "Ciorbă de pui à la grec", Category = MenuCategory.SupeCiorbe, Price = 9.00m, AvailablePortions = 25, IsAvailable = true, UpdatedAtUtc = now },
                    new() { Name = "Ciorbă de fasole cu afumătură", Category = MenuCategory.SupeCiorbe, Price = 8.50m, AvailablePortions = 0, IsAvailable = false, UpdatedAtUtc = now },
                    new() { Name = "Pulpe de pui la cuptor", Category = MenuCategory.FelPrincipal, Price = 13.50m, AvailablePortions = 30, IsAvailable = true, UpdatedAtUtc = now },
                    new() { Name = "Chifteluțe marinate cu sos roșu", Category = MenuCategory.FelPrincipal, Price = 14.00m, AvailablePortions = 15, IsAvailable = true, UpdatedAtUtc = now },
                    new() { Name = "Cartofi natur cu pătrunjel", Category = MenuCategory.Garnituri, Price = 6.00m, AvailablePortions = 40, IsAvailable = true, UpdatedAtUtc = now },
                    new() { Name = "Salată de varză albă", Category = MenuCategory.Garnituri, Price = 4.50m, AvailablePortions = 36, IsAvailable = true, UpdatedAtUtc = now },
                    new() { Name = "Papanași cu smântână și dulceață", Category = MenuCategory.Desert, Price = 10.50m, AvailablePortions = 12, IsAvailable = true, UpdatedAtUtc = now }
                },
                Reviews = new List<Review>
                {
                    new() { AuthorName = "Maria T. (ETTI)", FoodRating = 5, StaffRating = 5, ExperienceRating = 5, HallRating = 4, Comment = "Super aproape între laboratoarele de la Leu. Papanașii sunt mereu calzi!", CreatedAtUtc = now.AddDays(-3) },
                    new() { AuthorName = "Radu S. (Electronică)", FoodRating = 4, StaffRating = 5, ExperienceRating = 4, HallRating = 4, Comment = "Personal foarte amabil și salon curat.", CreatedAtUtc = now.AddHours(-14) }
                }
            };

            var rectorat = new Cantina
            {
                Name = "Cantina Rectorat UPB",
                Location = "Campus Local Nou, Splaiul Independenței nr. 313",
                Schedule = "Luni - Vineri: 11:00 - 16:00",
                CreatedAtUtc = now,
                UpdatedAtUtc = now,
                MenuItems = new List<MenuItem>
                {
                    new() { Name = "Supă de pui cu tăiței de casă", Category = MenuCategory.SupeCiorbe, Price = 8.50m, AvailablePortions = 45, IsAvailable = true, UpdatedAtUtc = now },
                    new() { Name = "Ciorbă de legume (de post)", Category = MenuCategory.SupeCiorbe, Price = 7.50m, AvailablePortions = 32, IsAvailable = true, UpdatedAtUtc = now },
                    new() { Name = "Piept de pui la grătar", Category = MenuCategory.FelPrincipal, Price = 14.00m, AvailablePortions = 28, IsAvailable = true, UpdatedAtUtc = now },
                    new() { Name = "File de șalău pane", Category = MenuCategory.FelPrincipal, Price = 16.50m, AvailablePortions = 14, IsAvailable = true, UpdatedAtUtc = now },
                    new() { Name = "Legume mexicane sote", Category = MenuCategory.Garnituri, Price = 7.00m, AvailablePortions = 38, IsAvailable = true, UpdatedAtUtc = now },
                    new() { Name = "Cartofi prăjiți", Category = MenuCategory.Garnituri, Price = 6.50m, AvailablePortions = 55, IsAvailable = true, UpdatedAtUtc = now },
                    new() { Name = "Prăjitură de casă cu mere", Category = MenuCategory.Desert, Price = 7.00m, AvailablePortions = 24, IsAvailable = true, UpdatedAtUtc = now },
                    new() { Name = "Budincă de vanilie", Category = MenuCategory.Desert, Price = 6.50m, AvailablePortions = 0, IsAvailable = false, UpdatedAtUtc = now }
                },
                Reviews = new List<Review>
                {
                    new() { AuthorName = "Ioana D. (FILS)", FoodRating = 5, StaffRating = 4, ExperienceRating = 5, HallRating = 5, Comment = "Sală foarte mare, luminoasă și curată.", CreatedAtUtc = now.AddDays(-4) },
                    new() { AuthorName = "Alexandru G. (Mecanică)", FoodRating = 4, StaffRating = 5, ExperienceRating = 5, HallRating = 5, Comment = "Curățenie exemplară și servire rapidă.", CreatedAtUtc = now.AddHours(-3) }
                }
            };

            await context.Cantinas.AddRangeAsync(new[] { regieR3, leu, rectorat }, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
        }

        if (!await context.Coupons.AnyAsync(cancellationToken))
        {
            var coupons = new List<Coupon>
            {
                new()
                {
                    Title = "Meniu Complet Student (-20%)",
                    Description = "Reducere de 20% la combinarea unei ciorbe cu un fel principal și o garnitură.",
                    DiscountLabel = "-20%",
                    Code = "UPB-2026-4821",
                    CantinaScope = "Toate cantinele UPB",
                    ExpiresAtUtc = now.AddDays(45),
                    IsActive = true
                },
                new()
                {
                    Title = "Desert Gratis la Prânz",
                    Description = "Primești un desert la alegere gratuit la achiziția oricărui fel principal peste 14 RON.",
                    DiscountLabel = "Desert Gratis",
                    Code = "UPB-2026-9154",
                    CantinaScope = "Cantina Regie R3 & Cantina Leu",
                    ExpiresAtUtc = now.AddDays(30),
                    IsActive = true
                },
                new()
                {
                    Title = "Happy Hour 15:00 - 16:00",
                    Description = "Reducere de 25% la toate preparatele rămase în meniu în ultima oră de program.",
                    DiscountLabel = "-25%",
                    Code = "UPB-2026-7730",
                    CantinaScope = "Cantina Rectorat UPB",
                    ExpiresAtUtc = now.AddDays(20),
                    IsActive = true
                }
            };

            await context.Coupons.AddRangeAsync(coupons, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
