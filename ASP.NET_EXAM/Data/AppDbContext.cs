using Microsoft.EntityFrameworkCore;
using ASP.NET_EXAM.Models;

namespace ASP.NET_EXAM.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customers> Customers { get; set; }
    public DbSet<ComicBooks> ComicBooks { get; set; }
    public DbSet<Rentals> Retails { get; set; }
    public DbSet<ASP.NET_EXAM.Models.RentalDetails> RentalDetails { get; set; } = default!;
    
}