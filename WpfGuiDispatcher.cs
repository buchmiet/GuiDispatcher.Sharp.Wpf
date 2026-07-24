using System.Windows;
using System.Windows.Threading;
using GuiDispatcher.Sharp.Contracts;

namespace GuiDispatcher.Sharp.Wpf;

/// <summary>
/// <see cref="IGuiDispatcher"/> implementation backed by a WPF dispatcher.
/// </summary>
public class WpfGuiDispatcher : IGuiDispatcher
{
    private readonly Dispatcher _dispatcher;

    /// <summary>
    /// Creates an adapter for the current WPF application's dispatcher, or for
    /// the dispatcher already associated with the current thread.
    /// </summary>
    public WpfGuiDispatcher()
        : this(ResolveCurrentDispatcher())
    {
    }

    /// <summary>Creates an adapter for the specified WPF dispatcher.</summary>
    public WpfGuiDispatcher(Dispatcher dispatcher)
    {
        ArgumentNullException.ThrowIfNull(dispatcher);
        _dispatcher = dispatcher;
    }

    public bool CheckAccess() => _dispatcher.CheckAccess();

    public void Post(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);
        _dispatcher.BeginInvoke(DispatcherPriority.Normal, action);
    }

    public void Invoke(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);

        if (_dispatcher.CheckAccess())
            action();
        else
            _dispatcher.Invoke(action);
    }

    public Task InvokeAsync(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);

        if (_dispatcher.CheckAccess())
        {
            action();
            return Task.CompletedTask;
        }

        return _dispatcher.InvokeAsync(action).Task;
    }

    public Task InvokeAsync(Func<Task> action)
    {
        ArgumentNullException.ThrowIfNull(action);

        if (_dispatcher.CheckAccess())
            return action();

        return _dispatcher.InvokeAsync(action).Task.Unwrap();
    }

    public T Invoke<T>(Func<T> func)
    {
        ArgumentNullException.ThrowIfNull(func);

        return _dispatcher.CheckAccess()
            ? func()
            : _dispatcher.Invoke(func);
    }

    public IGuiTimer CreateTimer(TimeSpan interval) => new WpfGuiTimer(_dispatcher, interval);

    public IDisposable RunOnce(Action action, TimeSpan interval)
    {
        ArgumentNullException.ThrowIfNull(action);

        var timer = new WpfGuiTimer(_dispatcher, interval);
        EventHandler? handler = null;
        handler = (_, _) =>
        {
            timer.Tick -= handler;
            timer.Stop();
            action();
        };

        timer.Tick += handler;
        timer.Start();
        return timer;
    }

    internal static Dispatcher ResolveCurrentDispatcher()
    {
        return Application.Current?.Dispatcher
               ?? Dispatcher.FromThread(Thread.CurrentThread)
               ?? throw new InvalidOperationException(
                   "No WPF dispatcher is associated with the current thread. " +
                   "Construct WpfGuiDispatcher on the UI thread or pass the application dispatcher explicitly.");
    }
}

