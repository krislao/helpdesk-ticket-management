using HelpDesk.Domain.Entities;
using HelpDesk.Infrastructure.Data.Configurations;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Infrastructure.Data;

public class HelpDeskDbContext : DbContext
{
    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<TicketCategory> TicketCategories { get; set; }
    public DbSet<TicketComment> TicketComments { get; set; }

    public HelpDeskDbContext(DbContextOptions<HelpDeskDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new TicketConfiguration());

        modelBuilder.ApplyConfiguration(new TicketCategoryConfiguration());

        modelBuilder.ApplyConfiguration(new TicketCommentConfiguration());
    }
}
