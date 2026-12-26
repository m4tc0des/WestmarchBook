namespace WestmarchBook.Domain.Services.Concurrency;

public interface IConcurrencyLockService
{
    Task<IAsyncDisposable> AcquireLockAsync(string resourceKey, CancellationToken cancellationToken = default);
}

public sealed class NoOpConcurrencyLockService : IConcurrencyLockService
{
    public static readonly NoOpConcurrencyLockService Instance = new();

    public Task<IAsyncDisposable> AcquireLockAsync(string resourceKey, CancellationToken cancellationToken = default)
        => Task.FromResult<IAsyncDisposable>(NoOpReleaser.Instance);

    private sealed class NoOpReleaser : IAsyncDisposable
    {
        public static readonly NoOpReleaser Instance = new();
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}
