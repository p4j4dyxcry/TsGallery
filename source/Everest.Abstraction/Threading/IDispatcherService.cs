namespace Everest.Abstraction.Threading
{
    public readonly struct DispatcherPriority
    {
        public int Value { get; }

        public static readonly DispatcherPriority Default = new(0);
        public static readonly DispatcherPriority Send = new(255);

        public DispatcherPriority(int value)
        {
            Value = value;
        }
    }

    public interface IDispatcherService
    {
        public bool CheckAccess();
        public Task InvokeAsync(Func<Task> task, DispatcherPriority priority, CancellationToken cancellationToken);

        public Task<TResult> InvokeAsync<TResult>(Func<Task<TResult>> task, DispatcherPriority priority, CancellationToken cancellationToken);
    }
}
