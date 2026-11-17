using System;
using System.Threading.Tasks;

namespace RS.Blog.Projects.AsyncCommands.WPF;

internal sealed class ParameterlessVoidAsyncCommand(
    Func<Task> execute,
    Func<bool> canExecute = null,
    IErrorHandler errorHandler = null)
    : ParameterizedVoidAsyncCommand<Void>(execute, canExecute, errorHandler), IParameterlessVoidAsyncCommand;
