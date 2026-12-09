using FrituurApp.Shared.Domain;

namespace FrituurApp.Backend.Tests.TestDoubles;

internal readonly record struct TestId(Guid Value) : IEntityId;
