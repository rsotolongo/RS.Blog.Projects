using System.Threading.Tasks;

namespace RS.Blog.Projects.AsyncCommands.WPF;

internal interface IParameterlessVoidAsyncCommand : IGenericCommand<Void>
{
    Task ExecuteAsync();

    Task ExecuteAsync(Void parameter);
}
