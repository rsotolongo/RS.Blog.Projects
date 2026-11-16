using System;

namespace RS.Blog.Projects.AsyncCommands.WPF;

internal interface IErrorHandler
{
    void HandleError(Exception exception);
}
