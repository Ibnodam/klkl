using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DemoPrimer_KL;

public partial class DemkatestklContext : DbContext
{
    public DemkatestklContext()
    {
    }

    public DemkatestklContext(DbContextOptions<DemkatestklContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Login> Logins { get; set; }

    public virtual DbSet<Shoe> Shoes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=localhost\\SQLEXPRESS;Initial Catalog=demkatestkl;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Login>(entity =>
        {
            entity.HasKey(e => e.Login1);

            entity.ToTable("login");

            entity.Property(e => e.Login1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("login");
            entity.Property(e => e.Code).HasColumnName("code");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("password");
        });

        modelBuilder.Entity<Shoe>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("shoes");

            entity.Property(e => e.Shoebrand)
                .HasMaxLength(50)
                .HasColumnName("shoebrand");
            entity.Property(e => e.Shoesize).HasColumnName("shoesize");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
