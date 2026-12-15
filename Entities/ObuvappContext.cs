using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace AvaSem.Entities;

public partial class ObuvappContext : DbContext
{
    public ObuvappContext()
    {
    }

    public ObuvappContext(DbContextOptions<ObuvappContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Article> Articles { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Manufacturer> Manufacturers { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderItem> OrderItems { get; set; }

    public virtual DbSet<Pickup> Pickups { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Subcategory> Subcategories { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("datasource=localhost;port=3307;database=obuvapp;uid=root;pwd=kit2025", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.46-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Article>(entity =>
        {
            entity.HasKey(e => e.ArticleId).HasName("PRIMARY");

            entity.ToTable("article");

            entity.Property(e => e.ArticleId)
                .ValueGeneratedNever()
                .HasColumnName("article_id");
            entity.Property(e => e.Article1)
                .HasColumnType("text")
                .HasColumnName("article");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PRIMARY");

            entity.ToTable("category");

            entity.Property(e => e.CategoryId)
                .ValueGeneratedNever()
                .HasColumnName("category_id");
            entity.Property(e => e.CategoryName)
                .HasColumnType("text")
                .HasColumnName("category_name");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PRIMARY");

            entity.ToTable("client");

            entity.Property(e => e.UserId)
                .ValueGeneratedNever()
                .HasColumnName("user_id");
            entity.Property(e => e.FName)
                .HasColumnType("text")
                .HasColumnName("f_name");
            entity.Property(e => e.LName)
                .HasColumnType("text")
                .HasColumnName("l_name");
            entity.Property(e => e.MName)
                .HasColumnType("text")
                .HasColumnName("m_name");
        });

        modelBuilder.Entity<Manufacturer>(entity =>
        {
            entity.HasKey(e => e.ManufacturerId).HasName("PRIMARY");

            entity.ToTable("manufacturer");

            entity.Property(e => e.ManufacturerId)
                .ValueGeneratedNever()
                .HasColumnName("manufacturer_id");
            entity.Property(e => e.ManufacturerName)
                .HasColumnType("text")
                .HasColumnName("manufacturer_name");
        });

         modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderNum);
            entity.ToTable("order");

            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.CodeToReceive).HasColumnName("code_to_receive");
            entity.Property(e => e.DeliveryDate).HasColumnName("delivery_date");
            entity.Property(e => e.OrderDate).HasColumnName("order_date");
            entity.Property(e => e.OrderNum).HasColumnName("order_num");
            entity.Property(e => e.OrderStatus)
                .HasColumnType("text")
                .HasColumnName("order_status");
            entity.Property(e => e.PickupId).HasColumnName("pickup_id");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => new { e.OrderNum, e.ArticleId });
            entity.ToTable("order_items");

            entity.Property(e => e.Amount).HasColumnName("amount");
            entity.Property(e => e.ArticleId).HasColumnName("article_id");
            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.OrderNum).HasColumnName("order_num");
        });

        modelBuilder.Entity<Pickup>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("pickup");

            entity.Property(e => e.PickupAddress)
                .HasColumnType("text")
                .HasColumnName("pickup_address");
            entity.Property(e => e.PickupId).HasColumnName("pickup_id");
        });

        modelBuilder.Entity<Product>(entity =>
{
            entity.HasKey(e => e.ProductId);
            entity.ToTable("product");

            entity.Property(e => e.AmountInWarehouse).HasColumnName("amount_in_warehouse");
            entity.Property(e => e.ArticleId).HasColumnName("article_id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CountSystem)
                .HasColumnType("text")
                .HasColumnName("count_system");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.Discount).HasColumnName("discount");
            entity.Property(e => e.ManufacturerId).HasColumnName("manufacturer_id");
            entity.Property(e => e.Photo)
                .HasColumnType("text")
                .HasColumnName("photo");
            entity.Property(e => e.Price).HasColumnName("price");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.SubcategoryId).HasColumnName("subcategory_id");
            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("role");

            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.RoleName)
                .HasColumnType("text")
                .HasColumnName("role_name");
        });

        modelBuilder.Entity<Subcategory>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("subcategory");

            entity.Property(e => e.SubcategoryId).HasColumnName("subcategory_id");
            entity.Property(e => e.SubcategoryName)
                .HasColumnType("text")
                .HasColumnName("subcategory_name");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("supplier");

            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
            entity.Property(e => e.SupplierName)
                .HasColumnType("text")
                .HasColumnName("supplier_name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("user");

            entity.Property(e => e.Login)
                .HasColumnType("text")
                .HasColumnName("login");
            entity.Property(e => e.Password)
                .HasColumnType("text")
                .HasColumnName("password");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
