using System;
using Microsoft.EntityFrameworkCore;
using Oficina.Api.Models;

namespace Oficina.Api.Data;

public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Vehicle> Vehicle => Set<Vehicle>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Client>().HasQueryFilter(c => !c.isDelete);

        modelBuilder.Entity<Vehicle>().HasQueryFilter(v => !v.IsDeleted);

        modelBuilder.Entity<Vehicle>()
            .HasIndex(v => v.Plate)
            .IsUnique();
    }
}
