using AddressBookApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace AddressBookApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options ) : base(options)
        {
        }

        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Role>().HasData(
                new Role { id = 1, RoleName = "Admin" },
                new Role { id=2,RoleName="User"}
                );
        }
    }
}
    