using Microsoft.EntityFrameworkCore.Diagnostics;

namespace FrituurApp.Backend.Tests.TestDoubles;

/// <summary>Pretends to commit (no database needed) and records the order of steps.</summary>
internal sealed class StepRecordingCommitSpy(List<string> steps, bool fail = false) : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (fail)
            throw new InvalidOperationException("Database failure.");

        steps.Add("commit");
        return ValueTask.FromResult(InterceptionResult<int>.SuppressWithResult(1));
    }
}
