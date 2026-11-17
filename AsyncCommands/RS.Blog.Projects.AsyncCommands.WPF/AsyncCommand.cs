using System;
using System.Threading.Tasks;

namespace RS.Blog.Projects.AsyncCommands.WPF;

internal abstract class AsyncCommand<TInput> : GenericCommand<TInput>
{
    protected AsyncCommand(Func<TInput, bool> canExecute = null, IErrorHandler errorHandler = null)
        : base(canExecute, errorHandler)
    {
    }

    protected AsyncCommand(Func<bool> canExecute = null, IErrorHandler errorHandler = null)
        : base(canExecute, errorHandler)
    {
    }

    protected sealed override void ExecuteCore(TInput parameter)
    {
        _ = ExecuteWithErrorHandlingAsync(parameter);
    }

    protected abstract Task RunAsync(TInput parameter);

    private async Task ExecuteWithErrorHandlingAsync(TInput parameter)
    {
        try
        {
            await RunAsync(parameter).ConfigureAwait(true);
        }
        catch (Exception exception)
        {
            ErrorHandler?.HandleError(exception);
            throw;
        }
    }
}
