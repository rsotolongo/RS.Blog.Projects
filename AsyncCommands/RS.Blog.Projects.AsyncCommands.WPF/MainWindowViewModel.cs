using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace RS.Blog.Projects.AsyncCommands.WPF;

internal sealed class MainWindowViewModel : INotifyPropertyChanged
{
    internal MainWindowViewModel()
    {
        ParameterizedReturnCommand = new ParameterizedReturnAsyncCommand<string, string>(ParameterizedReturnMethodAsync, OddLength);
        ParameterizedVoidCommand = new ParameterizedVoidAsyncCommand<string>(ParameterizedVoidMethodAsync, OddLength);
        ParameterlessReturnCommand = new ParameterlessParameterizedAsyncCommand<string>(ParameterlessReturnMethodAsync, static () => OddLength("OddString"));
        ParameterlessVoidCommand = new ParameterlessVoidAsyncCommand(ParameterlessVoidMethodAsync, static () => OddLength("OddString"));
        Text = nameof(Text);
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public string Text
    {
        get;
        set
        {
            field = value;
            OnPropertyChanged();
        }
    }

    public IParameterizedReturnAsyncCommand<string, string> ParameterizedReturnCommand { get; set; }

    public IParameterizedVoidAsyncCommand<string> ParameterizedVoidCommand { get; set; }

    public IParameterlessParameterizedAsyncCommand<string> ParameterlessReturnCommand { get; set; }

    public IParameterlessVoidAsyncCommand ParameterlessVoidCommand { get; set; }

    private static bool OddLength(string value)
    {
        return !string.IsNullOrWhiteSpace(value) && value.Length % 2 is not 0;
    }

    private async Task<string> ChangeTextAsync(string memberName)
    {
        await Task.Run(() => Text = memberName, CancellationToken.None).ConfigureAwait(true);
        return memberName;
    }

    private async Task<string> ParameterizedReturnMethodAsync(string text)
    {
        await ChangeTextAsync(nameof(ParameterizedReturnMethodAsync)).ConfigureAwait(true);
        return nameof(ParameterizedReturnMethodAsync);
    }

    private async Task ParameterizedVoidMethodAsync(string text)
    {
        _ = await ChangeTextAsync(nameof(ParameterizedVoidMethodAsync)).ConfigureAwait(true);
    }

    private async Task<string> ParameterlessReturnMethodAsync()
    {
        await ChangeTextAsync(nameof(ParameterlessReturnMethodAsync)).ConfigureAwait(true);
        return nameof(ParameterlessReturnMethodAsync);
    }

    private async Task ParameterlessVoidMethodAsync()
    {
        _ = await ChangeTextAsync(nameof(ParameterlessVoidMethodAsync)).ConfigureAwait(true);
    }

    private void OnPropertyChanged([CallerMemberName] string name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
