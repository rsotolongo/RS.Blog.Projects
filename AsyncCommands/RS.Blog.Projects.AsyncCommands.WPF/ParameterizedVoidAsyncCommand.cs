using System;
using System.Threading.Tasks;

namespace RS.Blog.Projects.AsyncCommands.WPF;

internal class ParameterizedVoidAsyncCommand<TInput> : AsyncCommand<TInput>, IParameterizedVoidAsyncCommand<TInput>
{
    private readonly Func<TInput, Task> _executeMethodParameterized;
    private readonly Func<Task> _executeMethodParameterless;

    internal ParameterizedVoidAsyncCommand(Func<TInput, Task> execute, Func<TInput, bool> canExecute = null, IErrorHandler errorHandler = null)
        : base(canExecute, errorHandler)
    {
        _executeMethodParameterized = execute;
    }

    internal ParameterizedVoidAsyncCommand(Func<Task> execute, Func<TInput, bool> canExecute = null, IErrorHandler errorHandler = null)
        : base(canExecute, errorHandler)
    {
        _executeMethodParameterless = execute;
    }

    internal ParameterizedVoidAsyncCommand(Func<Task> execute, Func<bool> canExecute = null, IErrorHandler errorHandler = null)
        : base(canExecute, errorHandler)
    {
        _executeMethodParameterless = execute;
    }

    public async Task ExecuteAsync()
    {
        await ExecuteAsync(default);
        RaiseCanExecuteChanged();
    }

    public async Task ExecuteAsync(TInput parameter)
    {
        if (CanExecute(parameter))
        {
            try
            {
                IsExecuting = true;
                if (Variant is 0)
                {
                    await _executeMethodParameterized(parameter);
                }
                else
                {
                    await _executeMethodParameterless();
                }
            }
            finally
            {
                IsExecuting = false;
            }
        }

        RaiseCanExecuteChanged();
    }

    protected override async Task RunAsync(TInput parameter)
    {
        await ExecuteAsync(parameter);
        RaiseCanExecuteChanged();
    }
}
