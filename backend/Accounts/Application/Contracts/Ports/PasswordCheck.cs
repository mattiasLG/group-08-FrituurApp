namespace FrituurApp.Accounts.Application.Contracts.Ports;

public enum PasswordCheck
{
    Failed = 0,
    Success = 1,
    SuccessRehashNeeded = 2
}
