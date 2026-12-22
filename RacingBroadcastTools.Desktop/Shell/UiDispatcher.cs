namespace RacingBroadcastTools.Desktop.Shell;

public interface IUiDispatcher
{
    void Post(Action action);
    Task InvokeAsync(Action action);
}

internal sealed class UiDispatcher : IUiDispatcher
{
    private SynchronizationContext? context;

    public void Attach(SynchronizationContext uiContext) => context = uiContext;

    public void Post(Action action) => Context.Post(_ => action(), null);

    public Task InvokeAsync(Action action)
    {
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        Context.Post(_ =>
        {
            try
            {
                action();
                completion.SetResult();
            }
            catch (Exception ex)
            {
                completion.SetException(ex);
            }
        }, null);
        return completion.Task;
    }

    private SynchronizationContext Context =>
        context ?? throw new InvalidOperationException("The UI dispatcher is used before the main window exists.");
}
