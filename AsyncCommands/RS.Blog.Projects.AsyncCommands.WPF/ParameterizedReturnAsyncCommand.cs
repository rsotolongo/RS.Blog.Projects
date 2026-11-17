using System;
using System.Threading.Tasks;

namespace RS.Blog.Projects.AsyncCommands.WPF;

internal class ParameterizedReturnAsyncCommand<TInput, TOutput> : AsyncCommand<TInput>, IParameterizedReturnAsyncCommand<TInput, TOutput>
{
    private readonly Func<TInput, Task<TOutput>> _executeMethodParameterized;
    private readonly Func<Task<TOutput>> _executeMethodParameterless;

    internal ParameterizedReturnAsyncCommand(Func<TInput, Task<TOutput>> execute, Func<TInput, bool> canExecute = null, IErrorHandler errorHandler = null)
        : base(canExecute, errorHandler)
    {
        _executeMethodParameterized = execute;
    }

    internal ParameterizedReturnAsyncCommand(Func<Task<TOutput>> execute, Func<TInput, bool> canExecute = null, IErrorHandler errorHandler = null)
        : base(canExecute, errorHandler)
    {
        _executeMethodParameterless = execute;
    }

    internal ParameterizedReturnAsyncCommand(Func<Task<TOutput>> execute, Func<bool> canExecute = null, IErrorHandler errorHandler = null)
        : base(canExecute, errorHandler)
    {
        _executeMethodParameterless = execute;
    }

    public async Task<TOutput> ExecuteAsync()
    {
        TOutput result = await ExecuteAsync(default).ConfigureAwait(true);
        RaiseCanExecuteChanged();
        return result;
    }

    public async Task<TOutput> ExecuteAsync(TInput parameter)
    {
        TOutput result = default;
        if (CanExecute(parameter))
        {
            try
            {
                IsExecuting = true;
                result = Variant is 0
                    ? await _executeMethodParameterized(parameter).ConfigureAwait(true)
                    : await _executeMethodParameterless().ConfigureAwait(true);
            }
            finally
            {
                IsExecuting = false;
            }
        }

        RaiseCanExecuteChanged();
        return result;
    }

    protected override async Task RunAsync(TInput parameter)
    {
        _ = await ExecuteAsync(parameter).ConfigureAwait(true);
    }
}
