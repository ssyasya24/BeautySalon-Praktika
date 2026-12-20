using Microsoft.EntityFrameworkCore.Migrations;

namespace BeautySalon.Migrations;

public partial class ImportData : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            INSERT INTO Users (Id, Login, Password) VALUES
            (1, 'admin', '1234'),
            (2, 'manager', '5678');

            INSERT INTO Clients (Id, FullName, Phone) VALUES
            (1, 'Анна Иванова', '89001111111'),
            (2, 'Ольга Петрова', '89002222222'),
            (3, 'Ирина Смирнова', '89003333333');

            INSERT INTO Employees (Id, Name) VALUES
            (1, 'Мария'),
            (2, 'Елена'),
            (3, 'Виктория');

            INSERT INTO Services (Id, Name, Price) VALUES
            (1, 'Маникюр', 1500),
            (2, 'Стрижка', 2000),
            (3, 'Педикюр', 2500);

            INSERT INTO Appointments
            (Id, ClientId, EmployeeId, ServiceId, Date) VALUES
            (1, 1, 1, 1, '2026-12-21'),
            (2, 2, 2, 2, '2026-12-22'),
            (3, 1, 2, 2, '2026-12-23'),
            (4, 3, 1, 1, '2026-12-24'),
            (5, 2, 3, 3, '2026-12-25');

            INSERT INTO Products (Id, Name, Price) VALUES
            (1, 'Крем', 500),
            (2, 'Масло', 300),
            (3, 'Шампунь', 800);

            INSERT INTO Orders (Id, ClientId, UserId) VALUES
            (101, 1, 1),
            (102, 2, 1),
            (103, 1, 1),
            (104, 3, 2),
            (105, 2, 2);

            INSERT INTO OrderItems
            (Id, OrderId, ProductId, Quantity) VALUES
            (1, 101, 1, 1),
            (2, 101, 2, 2),
            (3, 102, 3, 1),
            (4, 103, 1, 2),
            (5, 104, 2, 1),
            (6, 104, 3, 1),
            (7, 105, 1, 1);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DELETE FROM OrderItems;
            DELETE FROM Orders;
            DELETE FROM Appointments;
            DELETE FROM Products;
            DELETE FROM Services;
            DELETE FROM Employees;
            DELETE FROM Clients;
            DELETE FROM Users;
            """);
    }
}