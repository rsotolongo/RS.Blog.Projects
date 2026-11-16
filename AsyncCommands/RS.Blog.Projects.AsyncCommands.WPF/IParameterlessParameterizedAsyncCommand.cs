using System.Threading.Tasks;

namespace RS.Blog.Projects.AsyncCommands.WPF;

internal interface IParameterlessParameterizedAsyncCommand<TOutput> : IGenericCommand<Void>
{
    Task<TOutput> ExecuteAsync();

    Task<TOutput> ExecuteAsync(Void parameter);
}
