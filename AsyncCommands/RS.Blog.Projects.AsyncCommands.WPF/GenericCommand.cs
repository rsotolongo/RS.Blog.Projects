using System;
using System.Windows.Input;

namespace RS.Blog.Projects.AsyncCommands.WPF;

internal abstract class GenericCommand<TInput> : IGenericCommand<TInput>
{
    private readonly Func<TInput, bool> _canExecuteMethodParameterized;
    private readonly Func<bool> _canExecuteMethodParameterless;
    private EventHandler _canExecuteChanged;

    protected GenericCommand(Func<TInput, bool> canExecute = null, IErrorHandler errorHandler = null)
    {
        _canExecuteMethodParameterized = canExecute;
        ErrorHandler = errorHandler;
        Variant = 0;
    }

    protected GenericCommand(Func<bool> canExecute = null, IErrorHandler errorHandler = null)
    {
        _canExecuteMethodParameterless = canExecute;
        ErrorHandler = errorHandler;
        Variant = 1;
    }

    event EventHandler ICommand.CanExecuteChanged
    {
        add => _canExecuteChanged += value;
        remove => _canExecuteChanged -= value;
    }

    protected IErrorHandler ErrorHandler { get; }

    protected int Variant { get; }

    protected bool IsExecuting { get; set; }

    bool IGenericCommand<TInput>.CanExecute(TInput parameter)
    {
        return CanExecute(parameter);
    }

    bool ICommand.CanExecute(object parameter)
    {
        return CanExecute(parameter is TInput input ? input : default);
    }

    void IGenericCommand<TInput>.Execute(TInput parameter)
    {
        ExecuteCore(parameter);
    }

    void ICommand.Execute(object parameter)
    {
        ExecuteCore(parameter is TInput input ? input : default);
    }

    void IGenericCommand<TInput>.RaiseCanExecuteChanged()
    {
        RaiseCanExecuteChanged();
    }

    internal bool CanExecute(TInput parameter)
    {
        bool result = false;
        if (!IsExecuting)
        {
            result = Variant is 0
                ? _canExecuteMethodParameterized?.Invoke(parameter) ?? true
                : _canExecuteMethodParameterless?.Invoke() ?? true;
        }

        return result;
    }

    internal void RaiseCanExecuteChanged()
    {
        _canExecuteChanged?.Invoke(this, EventArgs.Empty);
    }

    protected abstract void ExecuteCore(TInput parameter);
}
