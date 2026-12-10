using Auctions.Api.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Auctions.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Auction> Auctions => Set<Auction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Auction>(auction =>
        {
            auction.Property(a => a.Title).HasMaxLength(200);
            auction.Property(a => a.Description).HasMaxLength(4000);
            auction.Property(a => a.StartingPrice).HasPrecision(12, 2);
            auction.Property(a => a.CurrentPrice).HasPrecision(12, 2);
            auction.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);
        });
    }
}