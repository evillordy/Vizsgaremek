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


   

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
