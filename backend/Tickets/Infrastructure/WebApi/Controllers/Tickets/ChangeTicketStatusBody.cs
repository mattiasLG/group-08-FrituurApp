using System.ComponentModel.DataAnnotations;

namespace FrituurApp.Tickets.Infrastructure.WebApi.Controllers.Tickets;

public sealed record ChangeTicketStatusBody(
    [Required] int ExpectedVersion
);
