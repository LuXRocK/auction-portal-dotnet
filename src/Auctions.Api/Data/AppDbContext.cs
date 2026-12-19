using Auctions.Api.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Auctions.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Auction> Auctions => Set<Auction>();
    public DbSet<Bid> Bids => Set<Bid>();
    public DbSet<AuctionImage> AuctionImages => Set<AuctionImage>();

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

            auction.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(a => a.SellerId)
                .OnDelete(DeleteBehavior.Restrict);

            auction.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(a => a.WinnerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Bid>(bid =>
        {
            bid.Property(b => b.Amount).HasPrecision(12, 2);

            bid.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(b => b.BidderId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AuctionImage>(auctionImage =>
        {
            auctionImage.Property(i => i.FileName).HasMaxLength(100);
        });
    }
}