using System;
using System.Threading.Tasks;

namespace RS.Blog.Projects.AsyncCommands.WPF;

internal sealed class ParameterlessParameterizedAsyncCommand<TOutput>(
    Func<Task<TOutput>> execute,
    Func<bool> canExecute = null,
    IErrorHandler errorHandler = null)
    : ParameterizedReturnAsyncCommand<Void, TOutput>(execute, canExecute, errorHandler), IParameterlessParameterizedAsyncCommand<TOutput>;
