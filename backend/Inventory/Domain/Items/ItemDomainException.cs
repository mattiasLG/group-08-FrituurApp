using FrituurApp.Shared.Domain;

namespace FrituurApp.Inventory.Domain.Items;

public class ItemDomainException(string message) : DomainException(message)
{
}
