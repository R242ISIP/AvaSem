using AvaSem.Entities;
using ReactiveUI;
using System;
using System.Linq;
using System.Reactive;

namespace AvaSem.ViewModels;

public class LoginViewModel : ReactiveObject
{
    private string _login = string.Empty;
    public string Login
    {
        get => _login;
        set => this.RaiseAndSetIfChanged(ref _login, value);
    }

    private string _password = string.Empty;
    public string Password
    {
        get => _password;
        set => this.RaiseAndSetIfChanged(ref _password, value);
    }

    private string _errorMessage = string.Empty;
    public string ErrorMessage
    {
        get => _errorMessage;
        set => this.RaiseAndSetIfChanged(ref _errorMessage, value);
    }

    public ReactiveCommand<Unit, Unit> SignInCommand { get; }
    public ReactiveCommand<Unit, Unit> SignInAsGuestCommand { get; }
    public Action? CloseWindow { get; set; }

    public LoginViewModel()
    {
        SignInCommand = ReactiveCommand.Create(SignIn);
        SignInAsGuestCommand = ReactiveCommand.Create(SignInAsGuest);
    }

    private void SignIn()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Заполните поля «Логин» и «Пароль».";
            return;
        }

        try
        {
            using var db = new ObuvappContext();

            var auth = db.Users
                .FirstOrDefault(a => a.Login == Login.Trim() && a.Password == Password.Trim());

            if (auth == null)
            {
                ErrorMessage = "Неверный логин или пароль.";
                return;
            }

            var client = db.Clients.FirstOrDefault(c => c.UserId == auth.UserId);
            string fullName = client != null
                ? $"{client.LName} {client.FName} {client.MName}".Trim()
                : auth.Login ?? "";

            var mainWin = new Views.MainWindow(auth, fullName);
            mainWin.Show();
            CloseWindow?.Invoke();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка: {ex.InnerException?.Message ?? ex.Message}";
        }
    }

    private void SignInAsGuest()
    {
        ErrorMessage = string.Empty;
        try
        {
            var mainWin = new Views.MainWindow(null, "Гость");
            mainWin.Show();
            CloseWindow?.Invoke();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка: {ex.InnerException?.Message ?? ex.Message}";
        }
    }
}
