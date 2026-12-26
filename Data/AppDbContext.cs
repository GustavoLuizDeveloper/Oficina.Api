using System;
using Microsoft.EntityFrameworkCore;
using Oficina.Api.Models;

namespace Oficina.Api.Data;

public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Client> Clients => Set<Client>();
}
