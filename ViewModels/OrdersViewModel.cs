using AvaSem.Entities;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;

namespace AvaSem.ViewModels;

public class OrdersViewModel : ReactiveObject
{
    public bool IsAdminVisible { get; }

    private List<Order> _orders = new();
    public List<Order> Orders
    {
        get => _orders;
        set => this.RaiseAndSetIfChanged(ref _orders, value);
    }

    private Order? _selectedOrder;
    public Order? SelectedOrder
    {
        get => _selectedOrder;
        set => this.RaiseAndSetIfChanged(ref _selectedOrder, value);
    }

    public ReactiveCommand<Unit, Unit> BackCommand { get; }
    public ReactiveCommand<Unit, Unit> AddOrderCommand { get; }
    public ReactiveCommand<Unit, Unit> DeleteOrderCommand { get; }

    public Action? CloseWindow { get; set; }
    public Action<Order?>? OpenOrderEditAction { get; set; }

    public OrdersViewModel(User? user)
    {
        IsAdminVisible = user?.RoleId == 1;

        BackCommand = ReactiveCommand.Create(() => CloseWindow?.Invoke());
        AddOrderCommand = ReactiveCommand.Create(() => OpenOrderEditAction?.Invoke(null));
        DeleteOrderCommand = ReactiveCommand.CreateFromTask(DeleteOrderAsync);

        LoadOrders();
    }

    public void LoadOrders()
    {
        using var db = new ObuvappContext();

        var articles = db.Articles.ToDictionary(a => a.ArticleId, a => a.Article1 ?? "");

        var pickups = db.Pickups.ToDictionary(p => p.PickupId ?? 0, p => p.PickupAddress ?? "");

        var items = db.OrderItems.ToList();

        var allOrders = db.Orders.ToList();
        foreach (var order in allOrders)
        {
            order.PickupAddress = pickups.GetValueOrDefault(order.PickupId ?? 0, "Не указан");
            var orderArticles = items
                .Where(i => i.OrderNum == order.OrderNum)
                .Select(i => $"{articles.GetValueOrDefault(i.ArticleId ?? 0, "?")} ({i.Amount ?? 1} шт.)");
            order.ArticlesSummary = string.Join(", ", orderArticles);
        }

        Orders = allOrders;
    }

    private async Task DeleteOrderAsync()
    {
        if (SelectedOrder == null)
        {
            await MessageBoxManager.GetMessageBoxStandard("Предупреждение",
                "Выберите заказ для удаления.", ButtonEnum.Ok, Icon.Warning).ShowAsync();
            return;
        }

        var confirm = await MessageBoxManager.GetMessageBoxStandard("Подтверждение",
            $"Удалить заказ №{SelectedOrder.OrderNum}?", ButtonEnum.YesNo, Icon.Question).ShowAsync();

        if (confirm != ButtonResult.Yes) return;

        using var db = new ObuvappContext();
        var itemsToDelete = db.OrderItems.Where(i => i.OrderNum == SelectedOrder.OrderNum).ToList();
        db.OrderItems.RemoveRange(itemsToDelete);

        var orderEntity = db.Orders.FirstOrDefault(o => o.OrderNum == SelectedOrder.OrderNum);
        if (orderEntity != null) db.Orders.Remove(orderEntity);

        db.SaveChanges();
        LoadOrders();
    }
}
