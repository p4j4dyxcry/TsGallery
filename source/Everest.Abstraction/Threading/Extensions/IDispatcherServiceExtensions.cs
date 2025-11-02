namespace Everest.Abstraction.Threading.Extensions
{
    public static class IDispatcherServiceExtensions
    {
        public static Task InvokeAsync(this IDispatcherService dispatcherService, Func<Task> action)
            => InvokeAsync(dispatcherService, action, DispatcherPriority.Default);
        public static Task InvokeAsync(this IDispatcherService dispatcherService, Func<Task> action, DispatcherPriority priority)
            => dispatcherService.InvokeAsync(action, priority, CancellationToken.None);

        public static Task InvokeAsync(this IDispatcherService dispatcherService, Func<Task> action, CancellationToken cancellationToken)
            => dispatcherService.InvokeAsync(action, DispatcherPriority.Default, cancellationToken);

        public static Task InvokeAsync(this IDispatcherService dispatcherService, Action action)
            => InvokeAsync(dispatcherService, action, DispatcherPriority.Default, CancellationToken.None);

        public static Task InvokeAsync(this IDispatcherService dispatcherService, Action action, DispatcherPriority priority)
            => InvokeAsync(dispatcherService, action, priority, CancellationToken.None);

        public static Task InvokeAsync(this IDispatcherService dispatcherService, Action action, CancellationToken cancellationToken)
            => InvokeAsync(dispatcherService, action, DispatcherPriority.Default, cancellationToken);

        public static Task<TResult> InvokeAsync<TResult>(this IDispatcherService dispatcherService, Func<Task<TResult>> action)
            => InvokeAsync(dispatcherService, action, DispatcherPriority.Default);
        public static Task<TResult> InvokeAsync<TResult>(this IDispatcherService dispatcherService, Func<Task<TResult>> action, DispatcherPriority priority)
            => dispatcherService.InvokeAsync(action, priority, CancellationToken.None);

        public static Task<TResult> InvokeAsync<TResult>(this IDispatcherService dispatcherService, Func<Task<TResult>> action, CancellationToken cancellationToken)
            => dispatcherService.InvokeAsync(action, DispatcherPriority.Default, cancellationToken);

        public static Task<TResult> InvokeAsync<TResult>(this IDispatcherService dispatcherService, Func<TResult> func, DispatcherPriority priority)
            => InvokeAsync(dispatcherService, func, priority, CancellationToken.None);

        public static Task<TResult> InvokeAsync<TResult>(this IDispatcherService dispatcherService, Func<TResult> func, CancellationToken cancellationToken)
            => InvokeAsync(dispatcherService, func, DispatcherPriority.Default, cancellationToken);

        public static Task InvokeAsync(this IDispatcherService dispatcherService, Action action, DispatcherPriority priority, CancellationToken cancellationToken)
            => dispatcherService.InvokeAsync(
                () =>
                {
                    action();
                    return Task.CompletedTask;
                },
                priority,
                cancellationToken);

        public static Task<TResult> InvokeAsync<TResult>(this IDispatcherService dispatcherService, Func<TResult> func, DispatcherPriority priority, CancellationToken cancellationToken)
        {
            if (dispatcherService.CheckAccess())
            {
                return Task.FromResult(func());
            }

            return dispatcherService.InvokeAsync(() =>
                {
                    var result = func();
                    return Task.FromResult(result);
                },
                priority,
                cancellationToken);
        }
    }
}
