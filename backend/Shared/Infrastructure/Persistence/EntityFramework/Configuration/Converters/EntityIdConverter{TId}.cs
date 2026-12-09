using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration.Converters;

public class EntityIdConverter<TId> : ValueConverter<TId, Guid>
    where TId : struct, IEntityId
{
    public EntityIdConverter() 
        : base(
            id => id.Value,                    
            value => EntityId.New<TId>(value)    
        )
    {
    }
}
