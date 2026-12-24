using System.Windows.Input;

namespace SystemOneProductivityTracker.Wpf.Core;

public sealed class AsyncRelayCommand : ICommand
{
    private readonly Func<object?, CancellationToken, Task> _execute;
    private readonly Predicate<object?>? _canExecute;
    private bool _isExecuting;
    private CancellationTokenSource? _executionCancellation;

    public AsyncRelayCommand(Func<object?, CancellationToken, Task> execute, Predicate<object?>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public AsyncRelayCommand(Func<object?, Task> execute, Predicate<object?>? canExecute = null)
        : this((parameter, _) => execute(parameter), canExecute)
    {
    }

    public bool CanExecute(object? parameter) => !_isExecuting && (_canExecute?.Invoke(parameter) ?? true);

    public async void Execute(object? parameter)
    {
        if (!CanExecute(parameter)) return;

        _isExecuting = true;
        _executionCancellation = new CancellationTokenSource();
        RaiseCanExecuteChanged();

        try
        {
            await _execute(parameter, _executionCancellation.Token);
        }
        catch (OperationCanceledException) when (_executionCancellation.IsCancellationRequested)
        {
        }
        finally
        {
            _executionCancellation.Dispose();
            _executionCancellation = null;
            _isExecuting = false;
            RaiseCanExecuteChanged();
        }
    }

    public void Cancel() => _executionCancellation?.Cancel();

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public void RaiseCanExecuteChanged() => CommandManager.InvalidateRequerySuggested();
}