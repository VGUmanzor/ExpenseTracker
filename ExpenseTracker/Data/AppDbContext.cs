using ExpenseTracker.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;

namespace ExpenseTracker.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Users> Users { get; set; }
        public DbSet<Transactions> Transactions { get; set; }
        public DbSet<Category> Category { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<Users>()
                .HasMany(u => u.Transactions)
                .WithOne(t => t.User)
                .HasForeignKey(t => t.userId);

            modelBuilder.Entity<Transactions>()
                .HasOne(t => t.Categories)
                .WithMany(c => c.Transaction)
                .HasForeignKey(t => t.categoryId);
        }
    }
}