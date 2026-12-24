# BeautySalon — информационная система салона красоты

Учебный проект для автоматизации работы сотрудников салона красоты.

## Функциональность

- Авторизация и разграничение прав доступа.
- Просмотр услуг и мастеров.
- Управление клиентами.
- Создание, перенос и отмена записей.
- Управление товарами.
- Поиск, фильтрация и сортировка.
- Работа с корзиной.
- Оформление и обработка заказов.

## Роли пользователей

**Менеджер** — работа с клиентами, записями, товарами и корзиной.

**Администратор** — управление товарами и заказами, а также все функции менеджера.

## Стек технологий

- C#
- .NET 9
- Windows Forms
- SQLite
- Entity Framework Core
- xUnit
- Git и GitHub

## База данных

База данных состоит из восьми таблиц:

- Users
- Clients
- Employees
- Services
- Appointments
- Products
- Orders
- OrderItems

Для создания и изменения структуры базы данных используются миграции Entity Framework Core.

[ER-диаграмма](docs/screenshots/er_diagram_new.png)

## Структура проекта

- `BeautySalon/` — модели, база данных, авторизация и миграции.
- `BeautySalon.UI/` — графическое приложение.
- `BeautySalon.Tests/` — автоматические тесты.
- `docs/` — документация, диаграммы и скриншоты.
- `INFO.md` — подробное описание разработки.

## Запуск приложения

Требования: Windows 10/11 и .NET SDK 9.0.

```powershell
dotnet restore BeautySalon.UI
dotnet run --project BeautySalon.UI
```

## Демонстрационные учётные записи

| Роль | Логин | Пароль |
|---|---|---|
| Администратор | admin | 1234 |
| Менеджер | manager | 5678 |

Учётные записи предназначены для демонстрации учебного проекта.

## Тестирование

```powershell
dotnet test BeautySalon.Tests
```

## Скриншоты приложения

- [Авторизация](docs/screenshots_ui/login.png)
- [Главное меню](docs/screenshots_ui/admin_menu.png)
- [Записи к мастерам](docs/screenshots_ui/appointments.png)
- [Товары](docs/screenshots_ui/products.png)
- [Корзина](docs/screenshots_ui/cart.png)
- [Заказы](docs/screenshots_ui/orders.png)
- [Результаты тестирования](docs/screenshots/unit_tests.png)

## Документация

[Подробное описание проекта (INFO.md)](INFO.md)