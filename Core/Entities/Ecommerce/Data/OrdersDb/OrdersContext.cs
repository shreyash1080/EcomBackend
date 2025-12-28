using System;
using System.Collections.Generic;
using Core.Entities.Ecommerce.Data.OrdersDb;
using Microsoft.EntityFrameworkCore;

namespace Core.Entities.Ecommerce.Data.OrdersDb;

public partial class OrdersContext : DbContext
{
    public OrdersContext(DbContextOptions<OrdersContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AddressType> AddressTypes { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderAddress> OrderAddresses { get; set; }

    public virtual DbSet<OrderItem> OrderItems { get; set; }

    public virtual DbSet<OrderPayment> OrderPayments { get; set; }

    public virtual DbSet<OrderStatusHistory> OrderStatusHistories { get; set; }

    public virtual DbSet<OrderStatusType> OrderStatusTypes { get; set; }

    public virtual DbSet<OutboxEvent> OutboxEvents { get; set; }

    public virtual DbSet<PaymentMethodType> PaymentMethodTypes { get; set; }

    public virtual DbSet<PaymentStatusType> PaymentStatusTypes { get; set; }

    public virtual DbSet<ProductReview> ProductReviews { get; set; }

    public virtual DbSet<ReviewImage> ReviewImages { get; set; }

    public virtual DbSet<VwOrderSummary> VwOrderSummaries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AddressType>(entity =>
        {
            entity.HasKey(e => e.AddressTypeId).HasName("PK__AddressT__8BF56C21DAA06AB9");
        });
        modelBuilder.Entity<EcomProductEntity>(entity =>
        {
            // Tell EF Core to ignore the OUTPUT clause because of the trigger
            entity.ToTable(tb => tb.HasTrigger("trg_UpdateProductRating"));
        });
    
    modelBuilder.Entity<Order>(entity =>
        {
            entity.Property(e => e.OrderDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.OrderStatus).WithMany(p => p.Orders)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_OrderStatusTypes");

            entity.HasOne(d => d.PaymentMethod).WithMany(p => p.Orders)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_PaymentMethodTypes");

            entity.HasOne(d => d.PaymentStatus).WithMany(p => p.Orders)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_PaymentStatusTypes");
        });

        modelBuilder.Entity<OrderAddress>(entity =>
        {
            entity.HasOne(d => d.AddressType).WithMany(p => p.OrderAddresses)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderAddress_AddressTypes");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderAddresses).HasConstraintName("FK_OrderAddress_Orders");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasIndex(e => e.VariantId, "IX_OrderItems_VariantId").HasFilter("([VariantId] IS NOT NULL)");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderItems).HasConstraintName("FK_OrderItems_Orders");
        });

        modelBuilder.Entity<OrderPayment>(entity =>
        {
            entity.HasIndex(e => e.TransactionId, "UQ_OrderPayments_TransactionId")
                .IsUnique()
                .HasFilter("([TransactionId] IS NOT NULL)");

            entity.Property(e => e.PaymentDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderPayments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderPayments_Orders");

            entity.HasOne(d => d.PaymentStatus).WithMany(p => p.OrderPayments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderPayments_PaymentStatusTypes");
        });

        modelBuilder.Entity<OrderStatusHistory>(entity =>
        {
            entity.Property(e => e.StatusDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderStatusHistories).HasConstraintName("FK_OrderStatusHistory_Orders");

            entity.HasOne(d => d.OrderStatus).WithMany(p => p.OrderStatusHistories)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderStatusHistory_OrderStatusTypes");
        });

        modelBuilder.Entity<OrderStatusType>(entity =>
        {
            entity.HasKey(e => e.OrderStatusId).HasName("PK__OrderSta__BC674CA16E4C41D3");
        });

        modelBuilder.Entity<OutboxEvent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__OutboxEv__3214EC07F220754C");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
        });

        modelBuilder.Entity<PaymentMethodType>(entity =>
        {
            entity.HasKey(e => e.PaymentMethodId).HasName("PK__PaymentM__DC31C1D315AC83D5");
        });

        modelBuilder.Entity<PaymentStatusType>(entity =>
        {
            entity.HasKey(e => e.PaymentStatusId).HasName("PK__PaymentS__34F8AC3F0E5708FA");
        });

        modelBuilder.Entity<ProductReview>(entity =>
        {
            entity.HasKey(e => e.ReviewId).HasName("PK__ProductR__74BC79CEF45D0A17");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsApproved).HasDefaultValue(true);

            entity.HasOne(d => d.OrderItem).WithMany(p => p.ProductReviews).HasConstraintName("FK_Reviews_OrderItems");
        });

        modelBuilder.Entity<ReviewImage>(entity =>
        {
            entity.HasKey(e => e.ImageId).HasName("PK__ReviewIm__7516F70C6418619B");

            entity.HasOne(d => d.Review).WithMany(p => p.ReviewImages).HasConstraintName("FK_ReviewImages_ProductReviews");
        });

        modelBuilder.Entity<VwOrderSummary>(entity =>
        {
            entity.ToView("vwOrderSummary");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
