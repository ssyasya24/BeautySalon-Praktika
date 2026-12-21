using BeautySalon.Data;
using BeautySalon.Models;

namespace BeautySalon.Services;

public class ProductService
{
    private readonly AppDbContext db;

    public ProductService(AppDbContext db)
    {
        this.db = db;
    }

    public void ShowProducts(IEnumerable<Product> products)
    {
        foreach (var product in products)
        {
            Console.WriteLine(
                $"{product.Id}. {product.Name} — {product.Price} руб.");
        }
    }

    public void ShowAll()
    {
        ShowProducts(db.Products.ToList());
    }

    public void Search()
    {
        Console.Write("Введите название товара: ");
        string name = Console.ReadLine() ?? "";

        var products = db.Products.ToList()
            .Where(p => p.Name.Contains(
                name, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (products.Count == 0)
            Console.WriteLine("Товары не найдены!");
        else
            ShowProducts(products);
    }

    public void Filter()
    {
        Console.Write("Введите максимальную цену: ");

        if (decimal.TryParse(Console.ReadLine(), out decimal price)
            && price >= 0)
        {
            var products = db.Products.ToList()
                .Where(p => p.Price <= price)
                .ToList();

            if (products.Count == 0)
                Console.WriteLine("Товары не найдены!");
            else
                ShowProducts(products);
        }
        else
            Console.WriteLine("Некорректная цена!");
    }

    public void Sort()
    {
        Console.WriteLine("1. По возрастанию цены");
        Console.WriteLine("2. По убыванию цены");

        string choice = Console.ReadLine() ?? "";

        if (choice == "1")
            ShowProducts(db.Products.ToList()
                .OrderBy(p => p.Price));
        else if (choice == "2")
            ShowProducts(db.Products.ToList()
                .OrderByDescending(p => p.Price));
        else
            Console.WriteLine("Неверный выбор!");
    }
    public void Update()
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

    string name;
    decimal price;

    while (true)
    {
        Console.Write("Введите новое название: ");
        name = Console.ReadLine() ?? "";

        Console.Write("Введите новую цену: ");

        if (decimal.TryParse(Console.ReadLine(), out price)
            && price > 0 && !string.IsNullOrWhiteSpace(name))
        {
            break;
        }

        Console.WriteLine("Некорректные данные!");
    }

    product.Name = name;
    product.Price = price;

    db.SaveChanges();

    Console.WriteLine("Товар успешно обновлен!");
}
public void Add()
{
    Console.WriteLine("\n===== НОВЫЙ ТОВАР =====");

    Console.Write("Введите название товара: ");
    string name = Console.ReadLine() ?? "";

    Console.Write("Введите цену: ");
    decimal price = decimal.Parse(Console.ReadLine() ?? "");

    if (string.IsNullOrWhiteSpace(name))
        throw new Exception("Название не может быть пустым!");

    if (price <= 0)
        throw new Exception("Цена должна быть больше нуля!");

    var product = new Product
    {
        Name = name,
        Price = price
    };

    db.Products.Add(product);
    db.SaveChanges();

    Console.WriteLine("Товар успешно добавлен!");
}
}