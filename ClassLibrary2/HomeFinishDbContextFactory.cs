using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace HomeFinish.DataAccess
{
    public class HomeFinishDbContextFactory
        : IDesignTimeDbContextFactory<HomeFinishDbContext>
    {
        public HomeFinishDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<HomeFinishDbContext>();
            optionsBuilder.UseSqlServer(
                configuration.GetConnectionString("HomeFinishConnection"));

            return new HomeFinishDbContext(optionsBuilder.Options);
        }
    }
}
