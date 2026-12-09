using App.Client.Intents;
using App.Client.Intents.Greeting;
using Prism.Commands;
using Prism.Mvvm;

namespace App.Client.Core;

public sealed class MainViewModel : BindableBase
{
    private readonly IIntentDispatcher _intents;
    private string _name = string.Empty;
    private string _result = string.Empty;
    private bool _isBusy;

    public MainViewModel(IIntentDispatcher intents)
    {
        _intents = intents;
        GreetCommand = new DelegateCommand(async () => await GreetAsync(), () => !IsBusy);
    }

    public DelegateCommand GreetCommand { get; }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string Result
    {
        get => _result;
        private set => SetProperty(ref _result, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
            {
                GreetCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public async Task GreetAsync()
    {
        IsBusy = true;
        try
        {
            Result = await _intents.PerformAsync(new GreetIntent(Name));
        }
        catch (IntentFailedException exception)
        {
            Result = $"Error: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
