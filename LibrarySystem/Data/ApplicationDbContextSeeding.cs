using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using LibrarySystem.Entities;

namespace LibrarySystem.Data
{
    public static class ApplicationDbContextSeeding
    {
        private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public static async Task SeedAsync(ApplicationDbContext dbContext, string contentRootPath)
        {
            var seedingPath = Path.Combine(contentRootPath, "Data", "Seeding");

            // Order matters because of the foreign keys: Authors => Books, Borrowers => Loans
            if (!await dbContext.Authors.IgnoreQueryFilters().AnyAsync())
            {
                await SeedFromJsonAsync<Author>(dbContext, seedingPath, "Authors.json");
                await SeedFromJsonAsync<Book>(dbContext, seedingPath, "Books.json");
                await SeedFromJsonAsync<Borrower>(dbContext, seedingPath, "Borrowers.json");
                await SeedFromJsonAsync<Loan>(dbContext, seedingPath, "Loans.json");
            }
        }

        private static async Task SeedFromJsonAsync<T>(ApplicationDbContext dbContext, string seedingPath, string fileName) where T : class
        {
            var filePath = Path.Combine(seedingPath, fileName);

            if (!File.Exists(filePath))
                return;

            var jsonData = await File.ReadAllTextAsync(filePath);
            var entities = JsonSerializer.Deserialize<List<T>>(jsonData, _jsonOptions);

            if (entities is null || entities.Count == 0)
                return;

            await dbContext.Set<T>().AddRangeAsync(entities);
            await dbContext.SaveChangesAsync();
        }
    }
}
