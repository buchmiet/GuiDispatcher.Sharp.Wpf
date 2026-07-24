using System.Windows.Threading;
using GuiDispatcher.Sharp.Contracts;

namespace GuiDispatcher.Sharp.Wpf;

/// <summary>GUI timer backed by WPF's <see cref="DispatcherTimer"/>.</summary>
public class WpfGuiTimer : IGuiTimer
{
    private readonly DispatcherTimer _timer;

    /// <summary>Creates a timer on the current WPF dispatcher.</summary>
    public WpfGuiTimer(TimeSpan interval)
        : this(WpfGuiDispatcher.ResolveCurrentDispatcher(), interval)
    {
    }

    /// <summary>Creates a timer on the specified WPF dispatcher.</summary>
    public WpfGuiTimer(Dispatcher dispatcher, TimeSpan interval)
    {
        ArgumentNullException.ThrowIfNull(dispatcher);

        if (interval < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(interval), "Interval must be greater than or equal to zero.");

        _timer = new DispatcherTimer(DispatcherPriority.Background, dispatcher)
        {
            Interval = interval
        };
        _timer.Tick += OnTick;
    }

    public event EventHandler? Tick;

    public TimeSpan Interval
    {
        get => _timer.Interval;
        set
        {
            if (value < TimeSpan.Zero)
                throw new ArgumentOutOfRangeException(nameof(value), "Interval must be greater than or equal to zero.");

            _timer.Interval = value;
        }
    }

    public bool IsEnabled
    {
        get => _timer.IsEnabled;
        set => _timer.IsEnabled = value;
    }

    public void Start() => _timer.Start();

    public void Stop() => _timer.Stop();

    public void Dispose()
    {
        _timer.Stop();
        _timer.Tick -= OnTick;
    }

    private void OnTick(object? sender, EventArgs e) => Tick?.Invoke(this, e);
}

