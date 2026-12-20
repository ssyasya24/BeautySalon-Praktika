using BeautySalon.Data;
using BeautySalon.Models;

namespace BeautySalon.Services;

public class CartService
{
    private readonly AppDbContext db;

    private Dictionary<int, int> cart = new();

    public CartService(AppDbContext db)
    {
        this.db = db;
    }

    public void Add()
    {
        Console.Write("Введите ID товара: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Некорректный ID!");
            return;
        }

        var product = db.Products.Find(id);

        if (product == null)
        {
            Console.WriteLine("Товар не найден!");
            return;
        }

        int quantity;

        while (true)
        {
            Console.Write("Введите количество: ");

            if (int.TryParse(Console.ReadLine(), out quantity)
                && quantity > 0)
                break;

            Console.WriteLine("Некорректное количество!");
        }

        if (cart.ContainsKey(id))
            cart[id] += quantity;
        else
            cart[id] = quantity;

        Console.WriteLine("Товар добавлен в корзину!");
        Show();
    }

    public void Show()
    {
        if (cart.Count == 0)
        {
            Console.WriteLine("Корзина пуста!");
            return;
        }

        decimal total = 0;

        Console.WriteLine("===== КОРЗИНА =====");

        foreach (var item in cart)
        {
            var product = db.Products.Find(item.Key);

            if (product == null)
                continue;

            decimal sum = product.Price * item.Value;
            total += sum;

            Console.WriteLine(
                $"{product.Name} x {item.Value} = {sum} руб.");
        }

        Console.WriteLine($"Итого: {total} руб.");
    }
    public void Checkout(int userId)
{
    if (cart.Count == 0)
    {
        Console.WriteLine("Корзина пуста!");
        return;
    }

    Console.WriteLine("===== СПИСОК КЛИЕНТОВ =====");

    foreach (var client in db.Clients.ToList())
    {
        Console.WriteLine($"{client.Id}. {client.FullName}");
    }

    Console.Write("Введите ID клиента: ");

    if (!int.TryParse(Console.ReadLine(), out int clientId)
        || db.Clients.Find(clientId) == null)
    {
        Console.WriteLine("Клиент не найден!");
        return;
    }

    using var transaction = db.Database.BeginTransaction();

    var order = new Order
    {
        ClientId = clientId,
        UserId = userId
    };

    db.Orders.Add(order);
    db.SaveChanges();

    foreach (var item in cart)
    {
        db.OrderItems.Add(new OrderItem
        {
            OrderId = order.Id,
            ProductId = item.Key,
            Quantity = item.Value
        });
    }

    db.SaveChanges();
    transaction.Commit();

    cart.Clear();

    Console.WriteLine($"Заказ №{order.Id} успешно оформлен!");
}
}