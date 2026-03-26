using System.Reflection;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TradingChart.Application.DTOs.Auth;
using TradingChart.Application.Interfaces.Auth;
using TradingChart.Domain.Enums;

namespace TradingChart.UI.ViewModels;

/// <summary>ViewModel for the login window.</summary>
public sealed partial class LoginViewModel : ObservableObject
{
    private readonly ILoginService _loginService;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(CanLogin))]
    private string _username = string.Empty;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(CanLogin))]
    private string _password = string.Empty;

    [ObservableProperty] private bool   _rememberMe;
    [ObservableProperty] private bool   _isAuthenticating;
    [ObservableProperty] private string _errorMessage = string.Empty;

    /// <summary>True when the form is valid and not currently authenticating.</summary>
    public bool CanLogin =>
        !IsAuthenticating
        && !string.IsNullOrWhiteSpace(Username)
        && !string.IsNullOrWhiteSpace(Password);

    /// <summary>Application version string.</summary>
    public string AppVersion =>
        Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "1.0.0";

    /// <summary>Raised when login succeeds.</summary>
    public event EventHandler<LoginResultDto>? LoginSucceeded;

    /// <summary>Raised when the user cancels or closes the window.</summary>
    public event EventHandler? LoginCancelled;

    /// <summary>Initialises a new <see cref="LoginViewModel"/>.</summary>
    public LoginViewModel(ILoginService loginService)
    {
        ArgumentNullException.ThrowIfNull(loginService);
        _loginService = loginService;
    }

    /// <summary>Attempts to authenticate with the current credentials.</summary>
    [RelayCommand(CanExecute = nameof(CanLogin))]
    private async Task LoginAsync(CancellationToken ct)
    {
        IsAuthenticating = true;
        ErrorMessage     = string.Empty;
        try
        {
            var result = await _loginService.AuthenticateAsync(Username, Password, RememberMe, ct)
                .ConfigureAwait(false);

            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                IsAuthenticating = false;
                switch (result.Result)
                {
                    case AuthResult.Success:
                        LoginSucceeded?.Invoke(this, result);
                        break;
                    case AuthResult.InvalidCredentials:
                    case AuthResult.UserNotFound:
                        ErrorMessage = "Invalid username or password.";
                        break;
                    case AuthResult.AccountLocked:
                        ErrorMessage = "Account is locked.";
                        break;
                    default:
                        ErrorMessage = "Authentication failed.";
                        break;
                }
            });
        }
        catch (OperationCanceledException)
        {
            Avalonia.Threading.Dispatcher.UIThread.Post(() => IsAuthenticating = false);
        }
        catch (Exception)
        {
            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                IsAuthenticating = false;
                ErrorMessage     = "Unexpected error. Please try again.";
            });
        }
    }

    /// <summary>Fires the LoginCancelled event.</summary>
    [RelayCommand]
    private void Close() => LoginCancelled?.Invoke(this, EventArgs.Empty);
}
