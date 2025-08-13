using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace emedicine.Models;

public partial class EmedicineContext : DbContext
{
    public EmedicineContext()
    {
    }

    public EmedicineContext(DbContextOptions<EmedicineContext> options)
        : base(options)
    {
    }


    public  DbSet<users> Users { get; set; }
    
   
    public DbSet<Medicine> Medicines { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Category> Categories { get; set; }
    


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Category - Medicine
        

        // User - Cart
        modelBuilder.Entity<Cart>()
            .HasOne(c => c.User)
            .WithMany(u => u.Carts)
            .HasForeignKey(c => c.UserId);

        // Medicine - Cart
        modelBuilder.Entity<Cart>()
            .HasOne(c => c.Medicine)
            .WithMany()
            .HasForeignKey(c => c.MedicineId);

        // User - Order
        modelBuilder.Entity<Order>()
            .HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId);

        // Order - OrderItem
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId);

        // Medicine - OrderItem
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Medicine)
            .WithMany()
            .HasForeignKey(oi => oi.MedicineId);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
