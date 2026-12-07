using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ClientDeck.Core;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();

    public DbSet<ClientDocument> ClientDocuments => Set<ClientDocument>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ClientDocument>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(document => document.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ServiceRequest>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(request => request.ClientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
