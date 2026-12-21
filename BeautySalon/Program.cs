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
var salon = new SalonService(db);
var orders = new OrderService(db);

var currentUser = db.Users.Find(userId);
bool isAdmin = currentUser?.Login == "admin";

while (true)
{
    Console.WriteLine("\n===== BEAUTY SALON =====");

    Console.WriteLine(isAdmin
        ? "Роль: Администратор"
        : "Роль: Менеджер");

    Console.WriteLine("\n--- ТОВАРЫ ---");
    Console.WriteLine("1. Все товары");
    Console.WriteLine("2. Поиск товара");
    Console.WriteLine("3. Фильтрация товаров");
    Console.WriteLine("4. Сортировка товаров");

    if (isAdmin)
    {
        Console.WriteLine("5. Изменение товара");
        Console.WriteLine("17. Добавление товара");
        Console.WriteLine("18. Просмотр заказов");
        Console.WriteLine("19. Изменение заказа");
        Console.WriteLine("20. Обработка заказа");
    }

    Console.WriteLine("\n--- КОРЗИНА ---");
    Console.WriteLine("6. Добавить в корзину");
    Console.WriteLine("7. Просмотр корзины");
    Console.WriteLine("8. Оформить заказ");

    Console.WriteLine("\n--- САЛОН КРАСОТЫ ---");
    Console.WriteLine("9. Услуги салона");
    Console.WriteLine("10. Мастера салона");
    Console.WriteLine("11. Клиенты салона");
    Console.WriteLine("12. Добавить клиента");
    Console.WriteLine("13. Записать клиента");
    Console.WriteLine("14. Просмотр записей");
    Console.WriteLine("15. Перенос записи");
    Console.WriteLine("16. Отмена записи");

    Console.WriteLine("\n0. Выход");
    Console.Write("Выберите действие: ");

    try
    {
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
                if (!isAdmin)
                    throw new Exception("Доступ запрещён!");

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

            case "9":
                salon.ShowServices();
                break;

            case "10":
                salon.ShowEmployees();
                break;

            case "11":
                salon.ShowClients();
                break;

            case "12":
                salon.AddClient();
                break;

            case "13":
                salon.AddAppointment();
                break;

            case "14":
                salon.ShowAppointments();
                break;

            case "15":
                salon.UpdateAppointment();
                break;

            case "16":
                salon.DeleteAppointment();
                break;
            case "17":
                if (!isAdmin)
                throw new Exception("Доступ запрещён!");

                products.Add();
                break;

            case "18":
                if (!isAdmin)
                    throw new Exception("Доступ запрещён!");

                orders.ShowOrders();
                break;

            case "19":
                if (!isAdmin)
                    throw new Exception("Доступ запрещён!");

                orders.UpdateOrder();
                break;

            case "20":
                if (!isAdmin)
                    throw new Exception("Доступ запрещён!");

                orders.ProcessOrder();
                break;
                
            case "0":
                return;

            default:
                throw new Exception("Такого пункта меню нет!");
        }
    }
    catch (Exception ex)
    {
        db.ChangeTracker.Clear();

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Ошибка: " + ex.Message);
        Console.ResetColor();

        Console.WriteLine("Попробуйте ещё раз.");
    }
}