namespace HelpDesk.Domain.Entities;

public class TicketCategory
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }

    //Navigation property
    public ICollection<Ticket>? Tickets { get; set; }
}
