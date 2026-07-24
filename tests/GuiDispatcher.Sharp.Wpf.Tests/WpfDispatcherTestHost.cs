using System.Windows.Threading;

namespace GuiDispatcher.Sharp.Wpf.Tests;

internal static class WpfDispatcherTestHost
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    public static async Task RunAsync(Func<Dispatcher, Task> test)
    {
        ArgumentNullException.ThrowIfNull(test);

        var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        var thread = new Thread(() =>
        {
            Exception? failure = null;

            try
            {
                var dispatcher = Dispatcher.CurrentDispatcher;
                SynchronizationContext.SetSynchronizationContext(
                    new DispatcherSynchronizationContext(dispatcher));

                dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(async () =>
                {
                    try
                    {
                        await test(dispatcher);
                    }
                    catch (Exception exception)
                    {
                        failure = exception;
                    }
                    finally
                    {
                        dispatcher.BeginInvokeShutdown(DispatcherPriority.Send);
                    }
                }));

                Dispatcher.Run();
            }
            catch (Exception exception)
            {
                failure ??= exception;
            }

            if (failure is null)
                completed.TrySetResult();
            else
                completed.TrySetException(failure);
        })
        {
            IsBackground = true,
            Name = "GuiDispatcher.Sharp.Wpf test UI thread"
        };

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();

        await completed.Task.WaitAsync(Timeout);
    }
}

