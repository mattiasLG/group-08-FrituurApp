using System.ComponentModel.DataAnnotations;

namespace FrituurApp.Accounts.Infrastructure.WebApi.Controllers.Accounts;

public sealed record LoginBody(
    [Required] string Email,
    [Required] string Password
);
