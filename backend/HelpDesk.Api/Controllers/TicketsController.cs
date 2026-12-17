using HelpDesk.Application.DTOs.Tickets;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TicketsController : ControllerBase
{
    private static readonly List<TicketResponse> Tickets = [];

    [HttpGet]
    public ActionResult<IEnumerable<TicketResponse>> GetAll()
    {
        return Ok(Tickets);
    }

    [HttpGet("{id:guid}")]
    public ActionResult<TicketResponse> GetById(Guid id)
    {
        var ticket = Tickets.FirstOrDefault(ticket => ticket.Id == id);
        if (ticket is null)
        {
            return NotFound();
        }

        return Ok(ticket);
    }

    [HttpPost]
    public ActionResult<TicketResponse> Create([FromBody] CreateTicketRequest request)
    {
        TicketResponse ticket = new()
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            Status = "Open",
            CreatedAt = DateTime.UtcNow
        };

        Tickets.Add(ticket);

        return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket);
    }

}
