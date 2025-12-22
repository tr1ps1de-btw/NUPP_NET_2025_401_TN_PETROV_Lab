using Microsoft.EntityFrameworkCore;
using OnlineStore.Infrastructure.Models;

namespace OnlineStore.Infrastructure
{
    public class OnlineStoreContext : DbContext
    {
        public DbSet<UserModel> Users { get; set; }
        public DbSet<CustomerModel> Customers { get; set; }
        public DbSet<AdminModel> Admins { get; set; }
        public DbSet<OrderModel> Orders { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Ми вказуємо шлях до папки OnlineStore, щоб файл був на видному місці
            optionsBuilder.UseSqlite(@"Data Source=E:\tNET2\NUPP_NET_2025_401_TN_PETROV_Lab-main\NUPP_NET_2025_401_TN_PETROV_Lab-main\OnlineStore\OnlineStore.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Налаштування TPT: кожна сутність у свою таблицю
            modelBuilder.Entity<UserModel>().ToTable("Users");
            modelBuilder.Entity<CustomerModel>().ToTable("Customers");
            modelBuilder.Entity<AdminModel>().ToTable("Admins");

            // Налаштування зв'язку 1:M (Customer -> Orders)
            modelBuilder.Entity<OrderModel>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId);
        }
    }
}