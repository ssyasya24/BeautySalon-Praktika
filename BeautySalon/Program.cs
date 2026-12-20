using BeautySalon.Data;
using BeautySalon.Services;

using var db = new AppDbContext();

if (!db.Database.CanConnect())
{
    Console.WriteLine("Ошибка подключения к базе данных!");
    return;
}

Console.WriteLine("Подключение к базе данных успешно!");

var hasher = new PasswordHasher();

foreach (var user in db.Users.ToList())
{
    if (!user.Password.Contains(':'))
        user.Password = hasher.Hash(user.Password);
}

db.SaveChanges();

var auth = new AuthService(db);
int userId = 0;

Console.WriteLine("===== BEAUTY SALON =====");

// Авторизация
while (true)
{
    Console.Write("Логин: ");
    string login = Console.ReadLine() ?? "";

    Console.Write("Пароль: ");
    string password = Console.ReadLine() ?? "";

    var user = auth.Login(login, password);

    if (user != null)
    {
        Console.WriteLine("Авторизация успешна!");
        Console.WriteLine($"Добро пожаловать, {user.Login}!");
        userId = user.Id;
        break;
    }

    Console.WriteLine("Неверный логин или пароль!");
}

// Главное меню
var products = new ProductService(db);
var cart = new CartService(db);

while (true)
{
    Console.WriteLine("\n===== ГЛАВНОЕ МЕНЮ =====");
    Console.WriteLine("1. Все товары");
    Console.WriteLine("2. Поиск товара");
    Console.WriteLine("3. Фильтрация товаров");
    Console.WriteLine("4. Сортировка товаров");
    Console.WriteLine("5. Обновление товара");
    Console.WriteLine("6. Добавление товара в корзину");
    Console.WriteLine("7. Просмотр корзины");
    Console.WriteLine("8. Оформление заказа");
    Console.WriteLine("0. Выход");

    Console.Write("Выберите действие: ");

    switch (Console.ReadLine())
    {
        case "1":
            products.ShowAll();
            break;

        case "2":
            products.Search();
            break;

        case "3":
            products.Filter();
            break;

        case "4":
            products.Sort();
            break;

        case "5":
            products.Update();
            break;

        case "6":
            cart.Add();
            break;

        case "7":
            cart.Show();
            break;

        case "8":
            cart.Checkout(userId);
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Неверный выбор!");
            break;
    }
}