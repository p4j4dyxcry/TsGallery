using Avalonia.Threading;
using Everest.Abstraction.Threading;
using DispatcherPriority = Everest.Abstraction.Threading.DispatcherPriority;

namespace Everest.UI.Threading
{
    public class AvaloniaDispatcherService : IDispatcherService
    {
        private readonly Dispatcher _dispatcher;

        public AvaloniaDispatcherService(Dispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        public bool CheckAccess()
        {
            return _dispatcher.CheckAccess();
        }

        public Task InvokeAsync(Func<Task> task, DispatcherPriority priority, CancellationToken cancellationToken)
        {
            return _dispatcher.InvokeAsync(task, priority.ToAvaloniaDispatcherPriority(), cancellationToken)
                .GetTask();
        }

        public Task<TResult> InvokeAsync<TResult>(Func<Task<TResult>> task, DispatcherPriority priority, CancellationToken cancellationToken)
        {
            return _dispatcher.InvokeAsync(async () => await task()
                        .ConfigureAwait(false),
                    priority.ToAvaloniaDispatcherPriority(),
                    cancellationToken)
                .GetTask()
                .Unwrap();
        }
    }

    public class AvaloniaUiDispatcherService : IDispatcherService
    {
        private readonly AvaloniaDispatcherService _uiDispatcherService = new (Dispatcher.UIThread);

        public bool CheckAccess()
        {
            return _uiDispatcherService.CheckAccess();
        }

        public Task InvokeAsync(Func<Task> task, DispatcherPriority priority, CancellationToken cancellationToken)
        {
            return _uiDispatcherService.InvokeAsync(task, priority, cancellationToken);
        }

        public Task<TResult> InvokeAsync<TResult>(Func<Task<TResult>> task, DispatcherPriority priority, CancellationToken cancellationToken)
        {
            return _uiDispatcherService.InvokeAsync(task, priority, cancellationToken);
        }
    }

    internal static class DispatcherPriorityExtensions
    {
        public static Avalonia.Threading.DispatcherPriority ToAvaloniaDispatcherPriority(this DispatcherPriority priority)
        {
            Avalonia.Threading.DispatcherPriority result = Avalonia.Threading.DispatcherPriority.Default;

            if (priority.Value == DispatcherPriority.Send.Value)
            {
                result = Avalonia.Threading.DispatcherPriority.Send;
            }

            return result;
        }
    }
}
