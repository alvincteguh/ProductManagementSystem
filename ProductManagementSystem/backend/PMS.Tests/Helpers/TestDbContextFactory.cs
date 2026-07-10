using System;
using Microsoft.EntityFrameworkCore;
using PMS.API.Data;

namespace PMS.Tests.Helpers
{
    /// <summary>
    /// Creates isolated in-memory EF Core contexts so each test runs against
    /// its own clean database instance.
    /// </summary>
    public static class TestDbContextFactory
    {
        public static ApplicationDbContext Create()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }
    }
}
