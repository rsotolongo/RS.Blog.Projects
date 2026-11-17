using System.Windows.Input;

namespace RS.Blog.Projects.AsyncCommands.WPF;

internal interface IGenericCommand<in TInput> : ICommand
{
    bool CanExecute(TInput parameter);

    void Execute(TInput parameter);

    void RaiseCanExecuteChanged();
}
