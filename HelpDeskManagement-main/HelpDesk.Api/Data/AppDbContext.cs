using HelpDesk.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ticket>().HasData(
            new Ticket
            {
                Id = 1,
                Title = "Printer not working",
                Description = "The office printer keeps jamming on the first page.",
                Status = "Open",
                Priority = "High",
                RaisedBy = "Alice",
                CreatedDate = new DateTime(2026, 08, 01, 9, 0, 0, DateTimeKind.Utc)
            },
            new Ticket
            {
                Id = 2,
                Title = "VPN access request",
                Description = "Need remote access for a new contractor.",
                Status = "In Progress",
                Priority = "Medium",
                RaisedBy = "Bob",
                CreatedDate = new DateTime(2026, 08, 02, 12, 30, 0, DateTimeKind.Utc)
            },
            new Ticket
            {
                Id = 3,
                Title = "Laptop upgrade",
                Description = "Request for a new development laptop.",
                Status = "Closed",
                Priority = "Low",
                RaisedBy = "Charlie",
                CreatedDate = new DateTime(2026, 08, 03, 15, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
