using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
namespace GameDiaryWebApi.Models
{
    public partial class Authuser : DbContext
    {
        public Authuser()
        {
        }
    
        public Authuser(DbContextOptions<Authuser> options)
            : base(options)
        {
        }
        //-------------------------------------------------------------
        // így kéne kinéznie de természetesen szar
        //-------------------------------------------------------------

       // public virtual DbSet<Role> Roles { get; set; }
        //public virtual DbSet<User> UserName { get; set; }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //   ==> optionsBuilder.UseMySQL;
         //   ("server=localhost;database=gamediary;user=root;password=");
        //}

    }
}