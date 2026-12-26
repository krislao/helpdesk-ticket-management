using HelpDesk.Application.DTOs;

namespace HelpDesk.Application.Interfaces;

public interface ITicketService
{
    IEnumerable<TicketDto> GetAllTickets();
    TicketDto? GetTicketById(Guid ticketId);
    TicketDto CreateTicket(CreateTicketDto request);
}
