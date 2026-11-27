using Microsoft.EntityFrameworkCore;
using LibrarySystem.Data;
using LibrarySystem.Extensions;
using LibrarySystem.Middlewares;

namespace LibrarySystem
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container (IoC Container => Dependency Injection)
            builder.Services.AddControllers();
            builder.Services.AddServices(builder.Configuration);

            var app = builder.Build();

            #region Automatic Migration & Seeding
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger<Program>();

                try
                {
                    // Creates the databases + tables (if not exist) and inserts the sample data
                    var dbContext = services.GetRequiredService<ApplicationDbContext>();
                    await dbContext.Database.MigrateAsync();
                    await ApplicationDbContextSeeding.SeedAsync(dbContext, app.Environment.ContentRootPath);

                    var authDbContext = services.GetRequiredService<AuthenticationDbContext>();
                    await authDbContext.Database.MigrateAsync();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "An error occurred while migrating / seeding the database: {Message}", ex.Message);
                }
            }
            #endregion

            #region Middlewares (HTTP request pipeline)
            app.UseMiddleware<ExceptionHandlingMiddleware>();
            app.UseMiddleware<RequestIdHeaderMiddleware>();
            app.UseMiddleware<RequestTimingMiddleware>();
            //app.UseMiddleware<RateLimitingMiddleware>();

            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.DocumentTitle = "Library System API";
                // Allows pasting the token with or without the "Bearer " prefix
                options.UseRequestInterceptor("""
                    function (request) {
                        const authorization = request.headers.Authorization || request.headers.authorization;

                        if (authorization && !/^Bearer\s/i.test(authorization)) {
                            request.headers.Authorization = `Bearer ${authorization}`;
                            delete request.headers.authorization;
                        }

                        return request;
                    }
                    """);
            });

            app.UseHttpsRedirection();

            app.UseCors("ConfigurationOrigins");

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            #endregion

            await app.RunAsync();
        }
    }
}
