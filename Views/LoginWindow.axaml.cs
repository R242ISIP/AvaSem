using Avalonia.Controls;
using AvaSem.ViewModels;

namespace AvaSem.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        DataContext = new LoginViewModel { CloseWindow = Close };
    }
}
