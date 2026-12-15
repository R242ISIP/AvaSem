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

public class OrderEditViewModel : ReactiveObject
{
    private readonly Order? _editingOrder;

    public string WindowTitle => _editingOrder == null
        ? "ООО «Обувь» — Добавление заказа"
        : $"ООО «Обувь» — Редактирование заказа №{_editingOrder.OrderNum}";

    public List<Article> Articles { get; }
    public List<Pickup> Pickups { get; }
    public List<string> Statuses { get; } = new() { "Новый", "Завершен" };

    private Article? _selectedArticle;
    public Article? SelectedArticle { get => _selectedArticle; set => this.RaiseAndSetIfChanged(ref _selectedArticle, value); }

    private string _amountText = "1";
    public string AmountText { get => _amountText; set => this.RaiseAndSetIfChanged(ref _amountText, value); }

    private string _selectedStatus = "Новый";
    public string SelectedStatus { get => _selectedStatus; set => this.RaiseAndSetIfChanged(ref _selectedStatus, value); }

    private Pickup? _selectedPickup;
    public Pickup? SelectedPickup { get => _selectedPickup; set => this.RaiseAndSetIfChanged(ref _selectedPickup, value); }

    private DateTimeOffset? _orderDate = DateTimeOffset.Now;
    public DateTimeOffset? OrderDate { get => _orderDate; set => this.RaiseAndSetIfChanged(ref _orderDate, value); }

    private DateTimeOffset? _deliveryDate = DateTimeOffset.Now.AddDays(3);
    public DateTimeOffset? DeliveryDate { get => _deliveryDate; set => this.RaiseAndSetIfChanged(ref _deliveryDate, value); }

    public ReactiveCommand<Unit, Unit> SaveCommand { get; }
    public ReactiveCommand<Unit, Unit> CancelCommand { get; }
    public Action? CloseWindow { get; set; }

    public OrderEditViewModel(Order? order)
    {
        _editingOrder = order;

        using var db = new ObuvappContext();
        Articles = db.Articles.ToList();
        Pickups = db.Pickups.ToList();

        if (order != null)
        {
            SelectedStatus = order.OrderStatus ?? "Новый";
            SelectedPickup = Pickups.FirstOrDefault(p => p.PickupId == order.PickupId);
            if (order.OrderDate.HasValue)
                OrderDate = new DateTimeOffset(order.OrderDate.Value.ToDateTime(TimeOnly.MinValue));
            if (order.DeliveryDate.HasValue)
                DeliveryDate = new DateTimeOffset(order.DeliveryDate.Value.ToDateTime(TimeOnly.MinValue));

            var firstItem = db.OrderItems.FirstOrDefault(i => i.OrderNum == order.OrderNum);
            if (firstItem != null)
            {
                SelectedArticle = Articles.FirstOrDefault(a => a.ArticleId == firstItem.ArticleId);
                AmountText = (firstItem.Amount ?? 1).ToString();
            }
        }

        SaveCommand = ReactiveCommand.CreateFromTask(SaveAsync);
        CancelCommand = ReactiveCommand.Create(() => CloseWindow?.Invoke());
    }

    private async Task SaveAsync()
    {
        if (SelectedArticle == null || SelectedPickup == null || OrderDate == null || DeliveryDate == null)
        {
            await MessageBoxManager.GetMessageBoxStandard("Ошибка ввода",
                "Заполните артикул, пункт выдачи, дату заказа и дату доставки.", ButtonEnum.Ok, Icon.Error).ShowAsync();
            return;
        }

        if (!int.TryParse(AmountText, out int amount) || amount <= 0)
        {
            await MessageBoxManager.GetMessageBoxStandard("Ошибка ввода",
                "Количество товара в заказе должно быть больше 0.", ButtonEnum.Ok, Icon.Error).ShowAsync();
            return;
        }

        using var db = new ObuvappContext();
        Order targetOrder;

        if (_editingOrder == null)
        {
            int nextNum = db.Orders.Any() ? db.Orders.Max(o => o.OrderNum) + 1 : 1;
            int nextCode = db.Orders.Any() ? (db.Orders.Max(o => o.CodeToReceive) ?? 900) + 1 : 901;
            targetOrder = new Order { OrderNum = nextNum, CodeToReceive = nextCode };
            db.Orders.Add(targetOrder);
        }
        else
        {
            targetOrder = db.Orders.First(o => o.OrderNum == _editingOrder.OrderNum);
        }

        targetOrder.OrderStatus = SelectedStatus;
        targetOrder.PickupId = SelectedPickup.PickupId;
        targetOrder.OrderDate = DateOnly.FromDateTime(OrderDate.Value.DateTime);
        targetOrder.DeliveryDate = DateOnly.FromDateTime(DeliveryDate.Value.DateTime);

        var item = db.OrderItems.FirstOrDefault(i => i.OrderNum == targetOrder.OrderNum);
        if (item == null)
        {
            int nextItemId = db.OrderItems.Any() ? (db.OrderItems.Max(i => i.OrderId) ?? 0) + 1 : 1;
            item = new OrderItem { OrderId = nextItemId, OrderNum = targetOrder.OrderNum };
            db.OrderItems.Add(item);
        }
        item.ArticleId = SelectedArticle.ArticleId;
        item.Amount = amount;

        db.SaveChanges();
        CloseWindow?.Invoke();
    }
}
