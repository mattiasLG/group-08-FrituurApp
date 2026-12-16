using FrituurApp.Shared.Domain;
using FrituurApp.Shared.Domain.DomainEvents;
using FrituurApp.Shared.Domain.ValueObjects;
using FrituurApp.Shared.Exceptions;

namespace FrituurApp.Shared.Domain.Tests;

public sealed class DomainPrimitiveTests
{
    [Fact]
    public void EntityId_New_GeneratesNonEmptyGuid()
    {
        Assert.NotEqual(Guid.Empty, EntityId.New<TestId>().Value);
    }

    [Fact]
    public void EntityId_New_UsesSuppliedGuid()
    {
        var id = Guid.NewGuid();

        Assert.Equal(id, EntityId.New<TestId>(id).Value);
    }

    [Fact]
    public void EntityId_New_CreatesDifferentIds()
    {
        var first = EntityId.New<TestId>();
        var second = EntityId.New<TestId>();

        Assert.NotEqual(first.Value, second.Value);
    }

    [Fact]
    public void Entity_Equality_UsesIdAndExactRuntimeType()
    {
        var id = Guid.NewGuid();

        Assert.Equal(
            new TestEntity(new TestId(id)),
            new TestEntity(new TestId(id)));

        Assert.False(
            new TestEntity(new TestId(id)).Equals(
            new OtherTestEntity(new TestId(id))));

        Assert.Equal(
            new TestEntity(new TestId(id)).GetHashCode(),
            new TestEntity(new TestId(id)).GetHashCode());
    }

    [Fact]
    public void Entity_Operators_HandleNulls()
    {
        TestEntity? left = null;
        TestEntity? right = null;

        Assert.True(left == right);
        Assert.False(left != right);
        Assert.True(left != new TestEntity(EntityId.New<TestId>()));
    }

    [Fact]
    public void AggregateRoot_RaisesAndClearsEvents()
    {
        var aggregate = new TestAggregate();

        aggregate.Raise();

        Assert.Single(aggregate.DomainEvents);

        aggregate.ClearDomainEvents();

        Assert.Empty(aggregate.DomainEvents);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    public void Asserts_EnsureNotEmpty_RejectsBlankString(string value)
    {
        Assert.Throws<ArgumentException>(
            () => Asserts.EnsureNotEmpty(value));
    }

    [Fact]
    public void Asserts_EnsureNotEmpty_RejectsNullObject()
    {
        object? value = null;

        Assert.Throws<ArgumentException>(
            () => Asserts.EnsureNotEmpty(value!));
    }

    [Fact]
    public void Asserts_EnsureGreaterThan_RejectsThresholdAndBelow()
    {
        Assert.Throws<ArgumentException>(
            () => Asserts.EnsureGreaterThan(3, 3));

        Assert.Throws<ArgumentException>(
            () => Asserts.EnsureGreaterThan(2, 3));
    }

    [Fact]
    public void Asserts_EnsureGreaterThan_AllowsAboveThreshold()
    {
        Asserts.EnsureGreaterThan(4, 3);
    }

    [Fact]
    public void Asserts_EnsureNotNegative_RejectsNegative()
    {
        Assert.Throws<ArgumentException>(
            () => Asserts.EnsureNotNegative(-1));
    }

    [Fact]
    public void Asserts_EnsureNotNegative_AllowsZero()
    {
        Asserts.EnsureNotNegative(0);
    }

    [Fact]
    public void Price_Create_RoundsAwayFromZero()
    {
        Assert.Equal(1.24m, Price.Create(1.235m).Amount);
        Assert.Equal(1.23m, Price.Create(1.234m).Amount);
        Assert.Equal(1.23m, Price.Create(1.225m).Amount);
    }

    [Fact]
    public void Price_Create_RejectsNegative()
    {
        Assert.Throws<InvalidPriceException>(
            () => Price.Create(-0.01m));
    }

    [Fact]
    public void Price_Create_AllowsZero()
    {
        Assert.Equal(0m, Price.Create(0m).Amount);
    }

    [Fact]
    public void Price_Zero_IsZero()
    {
        Assert.Equal(0m, Price.Zero.Amount);
    }

    [Fact]
    public void LocalizedText_Create_WithEnumKeys_StoresBothLanguages()
    {
        var text = LocalizedText.Create(
            new Dictionary<Language, string>
            {
                [Language.Nl] = "Frieten",
                [Language.En] = "Fries"
            });

        Assert.Equal("Frieten", text.Get());
        Assert.Equal("Fries", text.Get(Language.En));
    }

    [Fact]
    public void LocalizedText_Create_WithStringKeys_IsCaseInsensitive()
    {
        var text = LocalizedText.Create(
            new Dictionary<string, string>
            {
                ["nl"] = "Frieten",
                ["EN"] = "Fries"
            });

        Assert.Equal("Fries", text.Get(Language.En));
    }

    [Fact]
    public void LocalizedText_Create_RejectsMissingLanguage()
    {
        Assert.Throws<InvalidLocalizedTextException>(
            () => LocalizedText.Create(
                new Dictionary<Language, string>
                {
                    [Language.Nl] = "Frieten"
                }));
    }

    [Fact]
    public void LocalizedText_Create_RejectsNullDictionary()
    {
        Assert.Throws<ArgumentNullException>(
            () => LocalizedText.Create(
                (IReadOnlyDictionary<Language, string>)null!));
    }

    [Theory]
    [InlineData("fr")]
    [InlineData("Dutch")]
    public void LocalizedText_Create_RejectsUnsupportedLanguage(string language)
    {
        Assert.Throws<InvalidLanguageException>(
            () => LocalizedText.Create(
                new Dictionary<string, string>
                {
                    [language] = "x"
                }));
    }

    [Fact]
    public void DomainEvent_HasExpectedFqdnAndUtcTimestamp()
    {
        var before = DateTime.UtcNow;

        var domainEvent = new BaseDomainEvent(
            "Created",
            "Order",
            "Ordering",
            "FrituurApp");

        var after = DateTime.UtcNow;

        Assert.Equal(
            "FrituurApp.Ordering.Order.Created",
            domainEvent.FQDN);

        Assert.InRange(domainEvent.OccurredOn, before, after);

        Assert.Equal(
            DateTimeKind.Utc,
            domainEvent.OccurredOn.Kind);
    }

    [Fact]
    public void DomainException_PreservesMessageAndInnerException()
    {
        var inner = new InvalidOperationException("inner");

        var exception = new DomainException("outer", inner);

        Assert.Equal("outer", exception.Message);
        Assert.Same(inner, exception.InnerException);
    }

    [Fact]
    public void NotFoundException_PreservesMessage()
    {
        Assert.Equal(
            "missing",
            new NotFoundException("missing").Message);
    }

    [Fact]
    public void BaseDomainAsserts_ValidatesEmail()
    {
        BaseDomainAsserts.EnsureEmailIsValid("user@example.com");

        Assert.Throws<InvalidEmailException>(
            () => BaseDomainAsserts.EnsureEmailIsValid("not-an-email"));

        Assert.Throws<InvalidEmailException>(
            () => BaseDomainAsserts.EnsureEmailIsValid(""));
    }

    [Fact]
    public void BaseDomainAsserts_ValidatesNonNegativeValues()
    {
        BaseDomainAsserts.EnsureNotNegative<InvalidPriceException>(0m);

        Assert.Throws<InvalidPriceException>(
            () => BaseDomainAsserts.EnsureNotNegative<InvalidPriceException>(-1m));

        Assert.Throws<InvalidPriceException>(
            () => BaseDomainAsserts.EnsureNotNegative<InvalidPriceException>(-1));
    }

    [Fact]
    public void BaseDomainAsserts_ValidatesNonEmptyList()
    {
        Assert.Throws<InvalidPriceException>(
            () => BaseDomainAsserts.EnsureListNotEmpty<InvalidPriceException, string>([]));
    }

    public readonly record struct TestId(Guid Value) : IEntityId;

    public class TestEntity(TestId id) : Entity<TestId>(id)
    {
        public override void ValidateState() { }
    }

    private sealed class OtherTestEntity(TestId id) : Entity<TestId>(id)
    {
        public override void ValidateState() { }
    }

    private sealed class TestAggregate : AggregateRoot<TestId>
    {
        public TestAggregate() : base(EntityId.New<TestId>()) { }

        public void Raise() =>
            RaiseDomainEvent(new BaseDomainEvent("Raised", "Test", "Shared"));

        public override void ValidateState() { }
    }
}