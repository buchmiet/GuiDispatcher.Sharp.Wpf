using System.Windows.Threading;

namespace GuiDispatcher.Sharp.Wpf.Tests;

public class WpfGuiDispatcherTests
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    [Fact]
    public void Constructor_NullDispatcher_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new WpfGuiDispatcher(null!));
    }

    [Fact]
    public Task CheckAccess_OnWpfUiThread_ReturnsTrue()
    {
        return WpfDispatcherTestHost.RunAsync(_ =>
        {
            var dispatcher = new WpfGuiDispatcher();
            Assert.True(dispatcher.CheckAccess());
            return Task.CompletedTask;
        });
    }

    [Fact]
    public Task Post_FromBackgroundThread_RunsOnWpfUiThread()
    {
        return WpfDispatcherTestHost.RunAsync(async wpfDispatcher =>
        {
            var dispatcher = new WpfGuiDispatcher(wpfDispatcher);
            var posted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            await Task.Run(() =>
            {
                dispatcher.Post(() =>
                {
                    Assert.True(wpfDispatcher.CheckAccess());
                    posted.SetResult();
                });
            });

            await posted.Task.WaitAsync(Timeout);
        });
    }

    [Fact]
    public Task Invoke_FromBackgroundThread_RunsOnWpfUiThread_AndReturnsValue()
    {
        return WpfDispatcherTestHost.RunAsync(async wpfDispatcher =>
        {
            var dispatcher = new WpfGuiDispatcher(wpfDispatcher);

            var result = await Task.Run(() => dispatcher.Invoke(
                () => (wpfDispatcher.CheckAccess(), Value: 42)));

            Assert.True(result.Item1);
            Assert.Equal(42, result.Value);
        });
    }

    [Fact]
    public Task InvokeAsync_FuncTask_DoesNotBlockUiThread_AndAwaitsInnerTask()
    {
        return WpfDispatcherTestHost.RunAsync(async wpfDispatcher =>
        {
            var dispatcher = new WpfGuiDispatcher(wpfDispatcher);
            var callbackStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var callbackGate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var postExecuted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            var invokeTask = Task.Run(async () =>
            {
                await dispatcher.InvokeAsync(async () =>
                {
                    Assert.True(wpfDispatcher.CheckAccess());
                    callbackStarted.SetResult();

                    await callbackGate.Task.ConfigureAwait(true);

                    Assert.True(wpfDispatcher.CheckAccess());
                });
            });

            await callbackStarted.Task.WaitAsync(Timeout);

            dispatcher.Post(() => postExecuted.SetResult());
            await postExecuted.Task.WaitAsync(Timeout);

            Assert.False(invokeTask.IsCompleted);

            callbackGate.SetResult();
            await invokeTask.WaitAsync(Timeout);
        });
    }

    [Fact]
    public Task RunOnce_ExecutesOnceOnWpfUiThread()
    {
        return WpfDispatcherTestHost.RunAsync(async wpfDispatcher =>
        {
            var dispatcher = new WpfGuiDispatcher(wpfDispatcher);
            var executed = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var executeCount = 0;

            using var registration = dispatcher.RunOnce(() =>
            {
                Interlocked.Increment(ref executeCount);
                executed.TrySetResult(wpfDispatcher.CheckAccess());
            }, TimeSpan.FromMilliseconds(50));

            Assert.True(await executed.Task.WaitAsync(Timeout));
            await Task.Delay(100);
            Assert.Equal(1, executeCount);
        });
    }

    [Fact]
    public Task CreateTimer_FiresOnWpfUiThread()
    {
        return WpfDispatcherTestHost.RunAsync(async wpfDispatcher =>
        {
            var dispatcher = new WpfGuiDispatcher(wpfDispatcher);
            var ticked = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

            using var timer = dispatcher.CreateTimer(TimeSpan.FromMilliseconds(50));
            timer.Tick += (_, _) => ticked.TrySetResult(wpfDispatcher.CheckAccess());
            timer.Start();

            Assert.True(await ticked.Task.WaitAsync(Timeout));
        });
    }

    [Fact]
    public Task NegativeIntervals_AreRejected()
    {
        return WpfDispatcherTestHost.RunAsync(wpfDispatcher =>
        {
            var dispatcher = new WpfGuiDispatcher(wpfDispatcher);
            var interval = TimeSpan.FromMilliseconds(-1);

            Assert.Throws<ArgumentOutOfRangeException>(() => dispatcher.CreateTimer(interval));
            Assert.Throws<ArgumentOutOfRangeException>(() => dispatcher.RunOnce(() => { }, interval));
            return Task.CompletedTask;
        });
    }
}

