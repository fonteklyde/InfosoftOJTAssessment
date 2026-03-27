using InfosoftOJTAssessment.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace InfosoftOJTAssessment
{
    public class AppDbContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Video> Videos { get; set; }
        public DbSet<Rental> Rentals { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=LAPTOP-3TMSBVD8\\SQLEXPRESS;Database=videoStore;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Customers
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(e => e.CustomerID);
                entity.Property(e => e.FullName).HasMaxLength(100);
                entity.Property(e => e.Contact).HasMaxLength(50);
            });

            // Videos
            modelBuilder.Entity<Video>(entity =>
            {
                entity.HasKey(e => e.VideoID);

                entity.Property(e => e.Title).HasMaxLength(100);

                entity.Property(e => e.Category)
                      .HasMaxLength(10);

                entity.Property(e => e.RentalPrice)
                      .HasColumnType("decimal(10,2)");

                entity.Property(e => e.MaxDays)
                      .IsRequired();

                entity.Property(e => e.Quantity)
                      .IsRequired();

                // CHECK constraint (VCD / DVD)
                entity.HasCheckConstraint("CK_Videos_Category", "[Category] IN ('VCD','DVD')");

                // CHECK constraint (MaxDays 1-3)
                entity.HasCheckConstraint("CK_Videos_MaxDays", "[MaxDays] BETWEEN 1 AND 3");
            });

            // Rentals
            modelBuilder.Entity<Rental>(entity =>
            {
                entity.HasKey(e => e.RentalID);

                entity.Property(e => e.Status)
                      .HasMaxLength(20);

                entity.HasOne(e => e.Customer)
                      .WithMany(c => c.Rentals)
                      .HasForeignKey(e => e.CustomerID)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Video)
                      .WithMany(v => v.Rentals)
                      .HasForeignKey(e => e.VideoID)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
