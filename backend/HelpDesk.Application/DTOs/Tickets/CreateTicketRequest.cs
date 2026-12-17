using System.ComponentModel.DataAnnotations;

namespace HelpDesk.Application.DTOs.Tickets;

public class CreateTicketRequest
{
    [Required]
    [StringLength(150, MinimumLength = 5)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string Priority { get; set; } = string.Empty;
}
