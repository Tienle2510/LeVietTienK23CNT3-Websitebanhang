using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Webbanhang.Models
{
    public partial class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext()
        {
        }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Brand> Brands { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderItem> OrderItems { get; set; }
        public virtual DbSet<Review> Reviews { get; set; }
        public virtual DbSet<RepairRequest> RepairRequests { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseSqlServer("Server=DESKTOP-SO4PPTO\\TIENLE;Database=MobileCityDB;Trusted_Connection=True;TrustServerCertificate=True;");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // giữ nguyên mapping User bạn scaffold trước đó
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Users__3214EC07F1057C4F");

                entity.HasIndex(e => e.Email, "UQ__Users__A9D1053481851BCB").IsUnique();

                entity.Property(e => e.Address).HasMaxLength(255);
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.Email).HasMaxLength(150);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.PasswordHash).HasMaxLength(255);
                entity.Property(e => e.Phone).HasMaxLength(20);
                entity.Property(e => e.Role)
                    .HasMaxLength(50)
                    .HasDefaultValue("Customer");
                entity.Property(e => e.UserName).HasMaxLength(100);
            });

            // Các bảng khác (Brand, Category, Product, ...) bạn có thể để EF tự map bằng convention
        }
    }
}