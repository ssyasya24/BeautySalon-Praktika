using BeautySalon.Data;
using BeautySalon.Models;

namespace BeautySalon.Services;

public class SalonService
{
    private readonly AppDbContext db;

    public SalonService(AppDbContext db)
    {
        this.db = db;
    }

    public void ShowServices()
    {
        Console.WriteLine("\n===== УСЛУГИ САЛОНА =====");

        foreach (var service in db.Services.ToList())
        {
            Console.WriteLine(
                $"{service.Id}. {service.Name} — {service.Price} руб.");
        }
    }

    public void ShowEmployees()
    {
        Console.WriteLine("\n===== МАСТЕРА САЛОНА =====");

        foreach (var employee in db.Employees.ToList())
        {
            Console.WriteLine($"{employee.Id}. {employee.Name}");
        }
    }

    public void ShowClients()
    {
        Console.WriteLine("\n===== КЛИЕНТЫ САЛОНА =====");

        foreach (var client in db.Clients.ToList())
        {
            Console.WriteLine(
                $"{client.Id}. {client.FullName} — {client.Phone}");
        }
    }
    public void AddClient()
{
    Console.WriteLine("\n===== НОВЫЙ КЛИЕНТ =====");

    Console.Write("Введите ФИО: ");
    string name = Console.ReadLine() ?? "";

    Console.Write("Введите номер телефона: ");
    string phone = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(name) ||
        string.IsNullOrWhiteSpace(phone))
    {
        throw new Exception("Заполните все поля!");
    }

    if (db.Clients.Any(c => c.Phone == phone))
    {
        throw new Exception("Клиент с таким номером уже существует!");
    }

    var client = new Client
    {
        FullName = name,
        Phone = phone
    };

    db.Clients.Add(client);
    db.SaveChanges();

    Console.WriteLine("Клиент успешно добавлен!");
}
public void AddAppointment()
{
    Console.WriteLine("\n===== НОВАЯ ЗАПИСЬ =====");

    ShowClients();
    Console.Write("Введите ID клиента: ");
    int clientId = int.Parse(Console.ReadLine() ?? "");

    ShowServices();
    Console.Write("Введите ID услуги: ");
    int serviceId = int.Parse(Console.ReadLine() ?? "");

    ShowEmployees();
    Console.Write("Введите ID мастера: ");
    int employeeId = int.Parse(Console.ReadLine() ?? "");

    Console.Write("Введите дату и время (25.12.2026 15:00): ");
    DateTime date = DateTime.Parse(Console.ReadLine() ?? "");

    if (db.Clients.Find(clientId) == null)
        throw new Exception("Клиент не найден!");

    if (db.Services.Find(serviceId) == null)
        throw new Exception("Услуга не найдена!");

    if (db.Employees.Find(employeeId) == null)
        throw new Exception("Мастер не найден!");

    if (date <= DateTime.Now)
        throw new Exception("Нельзя записаться на прошедшую дату!");

    if (db.Appointments.Any(a =>
        a.EmployeeId == employeeId && a.Date == date))
    {
        throw new Exception("Мастер уже занят на это время!");
    }

    var appointment = new Appointment
    {
        ClientId = clientId,
        ServiceId = serviceId,
        EmployeeId = employeeId,
        Date = date
    };

    db.Appointments.Add(appointment);
    db.SaveChanges();

    Console.WriteLine("Запись успешно создана!");
}
public void ShowAppointments()
{
    Console.WriteLine("\n===== ВСЕ ЗАПИСИ =====");

    foreach (var a in db.Appointments.ToList().OrderBy(a => a.Date))
    {
        var client = db.Clients.Find(a.ClientId);
        var employee = db.Employees.Find(a.EmployeeId);
        var service = db.Services.Find(a.ServiceId);

        Console.WriteLine(
            $"ID: {a.Id} | {client?.FullName} | " +
            $"{service?.Name} | Мастер: {employee?.Name} | " +
            $"{a.Date:dd.MM.yyyy HH:mm}");
    }
}
public void UpdateAppointment()
{
    ShowAppointments();

    Console.Write("Введите ID записи: ");
    int id = int.Parse(Console.ReadLine() ?? "");

    var appointment = db.Appointments.Find(id);

    if (appointment == null)
        throw new Exception("Запись не найдена!");

    Console.Write("Введите новую дату и время: ");
    DateTime date = DateTime.Parse(Console.ReadLine() ?? "");

    if (date <= DateTime.Now)
        throw new Exception("Нельзя выбрать прошедшую дату!");

    if (db.Appointments.Any(a =>
        a.Id != id &&
        a.EmployeeId == appointment.EmployeeId &&
        a.Date == date))
    {
        throw new Exception("Мастер занят на это время!");
    }

    appointment.Date = date;
    db.SaveChanges();

    Console.WriteLine("Запись успешно перенесена!");
}
public void DeleteAppointment()
{
    ShowAppointments();

    Console.Write("Введите ID записи: ");
    int id = int.Parse(Console.ReadLine() ?? "");

    var appointment = db.Appointments.Find(id);

    if (appointment == null)
        throw new Exception("Запись не найдена!");

    Console.WriteLine("Внимание! Запись будет удалена.");
    Console.Write("Подтвердить удаление? (да/нет): ");

    if (Console.ReadLine()?.Trim().ToLower() != "да")
    {
        Console.WriteLine("Удаление отменено.");
        return;
    }

    db.Appointments.Remove(appointment);
    db.SaveChanges();

    Console.WriteLine("Запись успешно удалена!");
}
}