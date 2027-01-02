using BigBooks.API.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BigBooks.IntegrationTest.Common
{
    public class BigBookWebAppFactory : WebApplicationFactory<Program>
    {
        // in-memory SQLite database exists only while this connection is open
        // each factory has its own connection, thus each test has its own database
        private readonly SqliteConnection _connection = new("DataSource=:memory:");

        /// <summary>
        /// Caller methods are responsible for disposing the returned DbContext
        /// </summary>
        /// <returns></returns>
        public BigBookDbContext CreateTestDbContext()
        {
            var scope = base.Services.CreateScope();
            var dbFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<BigBookDbContext>>();
            return dbFactory.CreateDbContext();
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((context, config) =>
            {
                // Remove existing configuration
                config.Sources.Clear();

                // Add in-memory configuration
                var inMemoryConfig = new Dictionary<string, string>
                    {
                        {"Authentication:SecretForKey", "hWrtw4e5yIlh3zvUpHzh/GdOJptjin4dIBiUfmV0ZEU="},
                        {"Authentication:Issuer", "IntegrationTest"},
                        {"Authentication:Audience", "BigBooksApiTest"}
                    };
                config.AddInMemoryCollection(inMemoryConfig);
            });

            builder.ConfigureServices(services =>
            {
                // remove standard db context
                var applicationDbContext = services
                    .SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<BigBookDbContext>));
                services.Remove(applicationDbContext);
                services.RemoveAll<IDbContextOptionsConfiguration<BigBookDbContext>>();

                // build SQLite in-memory db context
                _connection.Open();
                services.AddDbContextFactory<BigBookDbContext>(options =>
                {
                    options.UseSqlite(_connection);
                });

                var sp = services.BuildServiceProvider();
                using (var scope = sp.CreateScope())
                {
                    var scopedServices = scope.ServiceProvider;
                    var dbContext = scopedServices.GetRequiredService<BigBookDbContext>();

                    // create tables and load seed data
                    dbContext.Database.EnsureCreated();
                }
            });
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (disposing)
            {
                _connection.Dispose();
            }
        }
    }
}
