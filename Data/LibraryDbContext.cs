using Microsoft.EntityFrameworkCore;
using Library.Models;
namespace Library.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ItemClient>().HasKey(ic => new
            {
                ic.ItemId,
                ic.ClientID 
            });

            modelBuilder.Entity<ItemClient>().HasOne(i => i.item).WithMany(ic => ic.ItemClients).HasForeignKey(i=> i.ItemId);
            modelBuilder.Entity<ItemClient>().HasOne(c => c.client).WithMany(ic => ic.ItemClients).HasForeignKey(c=> c.ClientID);

            modelBuilder.Entity<Item>().HasData(
                new Item { Id = 4, Name = "SoloLevelling", Price = 500, serialNumberId = 10 }
                );

            modelBuilder.Entity<SerialNumber>().HasData(
                new SerialNumber { Id = 10, Name = "SOL04", ItemId = 4 }
                );

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Electronics" },
                new Category { Id = 2, Name = "Books" }
                );

            base.OnModelCreating(modelBuilder);
        }
        public DbSet<Item> items { get; set; }
        public DbSet<SerialNumber> serialNumbers { get; set; }

        public DbSet<Category> categories { get; set; }
        public DbSet<Client> clients { get; set; }
        public DbSet<ItemClient> itemClients { get; set; }


    }
}
