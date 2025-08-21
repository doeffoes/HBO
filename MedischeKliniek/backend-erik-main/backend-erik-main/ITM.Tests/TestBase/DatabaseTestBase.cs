using System;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using ITM.Tests.Helpers;
using Lionsgate_setup.src.model.Passwords;
using Lionsgate_setup.src.model.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace ITM.Tests.TestBase
{
    public abstract class DatabaseTestBase : IDisposable
    {
        protected readonly ApplicationDBContext Context;
        protected readonly IServiceScope Scope;
        private static readonly object _lock = new object();

        protected DatabaseTestBase()
        {
            var services = new ServiceCollection();
            services.AddDbContext<ApplicationDBContext>(options =>
                options.UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}")
                       .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning)));

            var serviceProvider = services.BuildServiceProvider();
            Scope = serviceProvider.CreateScope();
            Context = Scope.ServiceProvider.GetRequiredService<ApplicationDBContext>();
        }

        protected async Task<AppUser> SeedTestUser(
            int bsn = 123456789,
            string username = "testuser",
            UserType userType = UserType.Patient)
        {
            lock (_lock)
            {
                Context.Database.EnsureDeleted();
                Context.Database.EnsureCreated();
            }

            var user = TestDataHelper.CreateTestUser(bsn, username, userType);
            await Context.Users.AddAsync(user);
            await Context.SaveChangesAsync();
            return user;
        }

        protected async Task<(AppUser user, Passwords password)> SeedTestUserWithPassword(
            string hashedPassword = "hashedPassword")
        {
            var user = await SeedTestUser();
            var password = new Passwords
            {
                BSN = user.BSN,
                PasswordHash = hashedPassword,
                User = user,
                Current = 1
            };
            await Context.Passwords.AddAsync(password);
            await Context.SaveChangesAsync();
            return (user, password);
        }

        public void Dispose()
        {
            Context.Database.EnsureDeleted();
            Context.Dispose();
            Scope.Dispose();
        }
    }
}