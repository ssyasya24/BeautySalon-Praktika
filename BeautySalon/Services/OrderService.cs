
using BeautySalon.Data;

namespace BeautySalon.Services;

public class OrderService
{
    private readonly AppDbContext db;

    public OrderService(AppDbContext db)
    {
        this.db = db;
    }

    public void ShowOrders()
    {
        Console.WriteLine("\n===== ВСЕ ЗАКАЗЫ =====");

        foreach (var order in db.Orders.ToList())
        {
            var client = db.Clients.Find(order.ClientId);

            Console.WriteLine($"\nЗаказ №{order.Id}");
            Console.WriteLine($"Клиент: {client?.FullName}");
            Console.WriteLine($"Статус: {order.Status}");

            decimal total = 0;

            var items = db.OrderItems
                .Where(i => i.OrderId == order.Id)
                .ToList();

            foreach (var item in items)
            {
                var product = db.Products.Find(item.ProductId);

                if (product == null)
                    continue;

                decimal sum = product.Price * item.Quantity;
                total += sum;

                Console.WriteLine(
                    $"ID позиции: {item.Id} | " +
                    $"{product.Name} x {item.Quantity} — {sum} руб.");
            }

            Console.WriteLine($"Итого: {total} руб.");
            Console.WriteLine("----------------------");
        }
    }

    public void UpdateOrder()
    {
        ShowOrders();

        Console.Write("Введите номер заказа: ");
        int orderId = int.Parse(Console.ReadLine() ?? "");

        var order = db.Orders.Find(orderId);

        if (order == null)
            throw new Exception("Заказ не найден!");

        if (order.Status == "Выполнен" ||
            order.Status == "Отменён")
            throw new Exception("Заказ уже закрыт!");

        Console.Write("Введите ID позиции: ");
        int id = int.Parse(Console.ReadLine() ?? "");

        var item = db.OrderItems.Find(id);

        if (item == null || item.OrderId != orderId)
            throw new Exception("Позиция не найдена!");

        Console.Write("Введите новое количество: ");
        int quantity = int.Parse(Console.ReadLine() ?? "");

        if (quantity <= 0)
            throw new Exception("Количество должно быть больше нуля!");

        item.Quantity = quantity;
        db.SaveChanges();

        Console.WriteLine("Заказ успешно изменён!");
    }

    public void ProcessOrder()
    {
        ShowOrders();

        Console.Write("Введите номер заказа: ");
        int id = int.Parse(Console.ReadLine() ?? "");

        var order = db.Orders.Find(id);

        if (order == null)
            throw new Exception("Заказ не найден!");

        Console.WriteLine("1. В обработке");
        Console.WriteLine("2. Выполнен");
        Console.WriteLine("3. Отменён");

        Console.Write("Выберите новый статус: ");

        string status = Console.ReadLine() switch
        {
            "1" => "В обработке",
            "2" => "Выполнен",
            "3" => "Отменён",
            _ => throw new Exception("Неверный статус!")
        };

        Console.Write("Подтвердить изменение? (да/нет): ");

        if (Console.ReadLine()?.Trim().ToLower() != "да")
        {
            Console.WriteLine("Операция отменена.");
            return;
        }

        order.Status = status;
        db.SaveChanges();

        Console.WriteLine("Статус заказа успешно изменён!");
    }
}
