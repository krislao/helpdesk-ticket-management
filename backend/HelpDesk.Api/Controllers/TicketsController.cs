using HelpDesk.Application.DTOs;
using HelpDesk.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpGet]
    public ActionResult<IEnumerable<TicketDto>> GetTickets()
    {
        return Ok(_ticketService.GetAllTickets());
    }

    [HttpGet("{id:guid}")]
    public ActionResult<TicketDto> GetTicketById(Guid id)
    {
        var ticket = _ticketService.GetTicketById(id);
        if (ticket is null)
        {
            return NotFound();
        }

        return Ok(ticket);
    }

    [HttpPost]
    public ActionResult<TicketDto> CreateTicket([FromBody] CreateTicketDto request)
    {
        TicketDto ticket = _ticketService.CreateTicket(request);

        return CreatedAtAction(nameof(GetTicketById), new { id = ticket.Id }, ticket);
    }

}
