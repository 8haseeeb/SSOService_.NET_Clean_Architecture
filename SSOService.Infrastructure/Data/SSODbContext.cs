using Microsoft.EntityFrameworkCore;
using SSOService.Domain.Entities;
using System.Reflection;

namespace SSOService.Infrastructure.Data
{
    public class SSODbContext : DbContext
    {
        public SSODbContext(DbContextOptions<SSODbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Group> Groups => Set<Group>();
        public DbSet<Division> Divisions => Set<Division>();

        public DbSet<UserGroup> UserGroups => Set<UserGroup>();
        public DbSet<UserGroupDivision> UserGroupDivisions => Set<UserGroupDivision>();
        public DbSet<UserDivision> UserDivisions => Set<UserDivision>();

        public DbSet<UserToken> UserTokens => Set<UserToken>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
        }
    }
}
