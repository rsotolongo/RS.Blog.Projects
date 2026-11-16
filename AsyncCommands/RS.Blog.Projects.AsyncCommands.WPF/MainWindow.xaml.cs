using System.Windows;

namespace RS.Blog.Projects.AsyncCommands.WPF;

internal sealed partial class MainWindow : Window
{
    internal MainWindow()
    {
        InitializeComponent();
        ViewModel = new MainWindowViewModel();
        DataContext = ViewModel;
    }

    internal MainWindowViewModel ViewModel { get; set; }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.ParameterlessReturnCommand.Execute(parameter: null);
    }
}
