using System.Threading.Tasks;

namespace RS.Blog.Projects.AsyncCommands.WPF;

internal interface IParameterizedVoidAsyncCommand<in TInput> : IGenericCommand<TInput>
{
    Task ExecuteAsync();

    Task ExecuteAsync(TInput parameter);
}
