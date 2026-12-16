using System.ComponentModel.DataAnnotations;

namespace FrituurApp.Accounts.Infrastructure.WebApi.Controllers.Accounts;

public sealed record RegisterBody(
    [Required] string Email,
    [Required] string DisplayName,
    [Required] string Password
);
