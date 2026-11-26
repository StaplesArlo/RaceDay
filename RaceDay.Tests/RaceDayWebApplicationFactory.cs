using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using RaceDay.API.Data;

namespace RaceDay.Tests
{
    public class RaceDayWebApplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Use a unique in-memory database name per test host to ensure isolation when tests run in parallel
                var databaseName = $"RaceDayTestDb_{Guid.NewGuid()}";

                // Remove ALL EF Core related services registered by the SQL Server provider
                services.RemoveAll<DbContextOptions<DBContext>>();
                services.RemoveAll<DbContextOptions>();
                services.RemoveAll<DBContext>();

                // Remove any IDbContextOptionsConfiguration registrations
                var descriptors = services
                    .Where(d => d.ServiceType.IsGenericType &&
                                d.ServiceType.GetGenericTypeDefinition().Name.Contains("IDbContextOptionsConfiguration"))
                    .ToList();
                foreach (var d in descriptors)
                    services.Remove(d);

                // Add the in-memory provider fresh
                services.AddDbContext<DBContext>(options =>
                {
                    options.UseInMemoryDatabase(databaseName);
                });
            });
        }

        protected override void ConfigureClient(HttpClient client)
        {
            base.ConfigureClient(client);

            // Ensure the in-memory database is created
            using var scope = Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DBContext>();
            db.Database.EnsureCreated();
        }
    }
}