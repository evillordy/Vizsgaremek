using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GameDiaryWebApi.Models;

public partial class GamediaryContext : DbContext
{
    public GamediaryContext()
    {
    }

    public GamediaryContext(DbContextOptions<GamediaryContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Game> Games { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Userrole> Userroles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySQL("server=localhost;database=gamediary;user=root;password=");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Game>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("games");

            entity.Property(e => e.Developer).HasMaxLength(50);
            entity.Property(e => e.Genre).HasMaxLength(50);
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ReleaseDate).HasColumnType("date");
            entity.Property(e => e.Title).HasMaxLength(100);
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("reviews");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.GameId)
                .HasMaxLength(100)
                .HasColumnName("GameID");
            entity.Property(e => e.PostTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Rating).HasColumnType("bit(10)");
            entity.Property(e => e.Review1)
                .HasColumnType("text")
                .HasColumnName("Review");
            entity.Property(e => e.UserId)
                .HasMaxLength(50)
                .HasColumnName("UserID");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("roles");

            entity.HasIndex(e => e.UserName, "UserName").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(30)
                .IsFixedLength();
            entity.Property(e => e.UserName)
                .HasMaxLength(40)
                .IsFixedLength();
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("users");

            entity.HasIndex(e => e.UserName, "UserName_2").IsUnique();

            entity.HasIndex(e => new { e.UserName, e.Email }, "Username").IsUnique();

            entity.Property(e => e.Id)
                .HasMaxLength(30)
                .IsFixedLength();
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Password).HasColumnType("text");
            entity.Property(e => e.UserName).HasMaxLength(50);
        });

        modelBuilder.Entity<Userrole>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.Roled }).HasName("PRIMARY");

            entity.ToTable("userroles");

            entity.HasIndex(e => e.Roled, "Roled");

            entity.HasIndex(e => new { e.UserId, e.Roled }, "UserId");

            entity.Property(e => e.UserId)
                .HasMaxLength(30)
                .IsFixedLength();
            entity.Property(e => e.Roled)
                .HasMaxLength(30)
                .IsFixedLength();

            entity.HasOne(d => d.RoledNavigation).WithMany(p => p.Userroles)
                .HasForeignKey(d => d.Roled)
                .HasConstraintName("userroles_ibfk_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
