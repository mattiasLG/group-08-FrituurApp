using FrituurApp.Shared.Domain;

namespace FrituurApp.Backend.Tests.TestDoubles;

internal sealed class TypedAggregate(TestId id) : AggregateRoot<TestId>(id)
{
    public void Change() => RaiseDomainEvent(new TestEvent());

    public override void ValidateState()
    {
    }
}
