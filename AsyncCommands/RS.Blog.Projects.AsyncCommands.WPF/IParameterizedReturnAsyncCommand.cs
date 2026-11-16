using System.Threading.Tasks;

namespace RS.Blog.Projects.AsyncCommands.WPF;

internal interface IParameterizedReturnAsyncCommand<in TInput, TOutput> : IGenericCommand<TInput>
{
    Task<TOutput> ExecuteAsync();

    Task<TOutput> ExecuteAsync(TInput parameter);
}
