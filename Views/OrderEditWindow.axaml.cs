using Avalonia.Controls;
using AvaSem.Entities;
using AvaSem.ViewModels;

namespace AvaSem.Views;

public partial class OrderEditWindow : Window
{
    public OrderEditWindow(Order? order)
    {
        InitializeComponent();
        DataContext = new OrderEditViewModel(order) { CloseWindow = Close };
    }
}
