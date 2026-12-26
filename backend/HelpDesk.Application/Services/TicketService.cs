using HelpDesk.Application.DTOs;
using HelpDesk.Application.Interfaces;

namespace HelpDesk.Application.Services;

public class TicketService : ITicketService
{
    private static readonly List<TicketDto> Tickets = [];

    public TicketDto CreateTicket(CreateTicketDto request)
    {
        TicketDto ticket = new()
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            Status = "Open",
            CreatedAt = DateTime.UtcNow
        };

        Tickets.Add(ticket);

        return ticket;
    }

    public IEnumerable<TicketDto> GetAllTickets()
    {
        return Tickets;
    }

    public TicketDto? GetTicketById(Guid ticketId)
    {
        return Tickets.FirstOrDefault(ticket => ticket.Id == ticketId);
    }
}
