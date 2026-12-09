using App.Client.Intents;
using App.Client.Intents.Amounts;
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
    private string _amount = string.Empty;
    private IReadOnlyList<LanguageOption> _languages = [];
    private LanguageOption? _selectedLanguage;
    private string _amountInWords = string.Empty;

    public MainViewModel(IIntentDispatcher intents)
    {
        _intents = intents;
        GreetCommand = new DelegateCommand(async () => await GreetAsync(), () => !IsBusy);
        ConvertCommand = new DelegateCommand(async () => await ConvertAsync(), () => !IsBusy);
    }

    public DelegateCommand GreetCommand { get; }

    public DelegateCommand ConvertCommand { get; }

    public string Amount
    {
        get => _amount;
        set => SetProperty(ref _amount, value);
    }

    public IReadOnlyList<LanguageOption> Languages
    {
        get => _languages;
        private set => SetProperty(ref _languages, value);
    }

    public LanguageOption? SelectedLanguage
    {
        get => _selectedLanguage;
        set
        {
            SetProperty(ref _selectedLanguage, value);
        }
    }

    public string AmountInWords
    {
        get => _amountInWords;
        private set => SetProperty(ref _amountInWords, value);
    }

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
                ConvertCommand.RaiseCanExecuteChanged();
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

    public async Task LoadLanguagesAsync()
    {
        IsBusy = true;
        try
        {
            Languages = await _intents.PerformAsync(new ListLanguagesIntent());
            SelectedLanguage = Languages.FirstOrDefault();
        }
        catch (IntentFailedException exception)
        {
            AmountInWords = $"Error: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task ConvertAsync()
    {
        // The language list may have failed to load at start; retry so the app stays usable.
        if (SelectedLanguage is null)
        {
            await LoadLanguagesAsync();
            if (SelectedLanguage is null)
            {
                return;
            }
        }

        IsBusy = true;
        try
        {
            AmountInWords = await _intents.PerformAsync(new ConvertAmountIntent(Amount, SelectedLanguage.Code));
        }
        catch (IntentFailedException exception)
        {
            AmountInWords = $"Error: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
