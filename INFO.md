# BeautySalon-Praktika

## Техническое задание

### Название и тематика проекта

BeautySalon — информационная система для сотрудников салона красоты.

### Цель проекта

Автоматизация работы салона красоты, учёта клиентов, услуг, записей на процедуры, товаров и заказов.

### Требования заказчика

- Авторизация пользователей.
- Разграничение прав администратора и менеджера.
- Просмотр услуг и мастеров.
- Управление клиентами и записями.
- Просмотр, добавление и изменение товаров.
- Поиск, фильтрация и сортировка товаров.
- Работа с корзиной и оформление заказов.
- Управление заказами.
- Обработка ошибок.
- Графический интерфейс.

### Стек разработки

- C#.
- .NET 9.
- SQLite.
- Entity Framework Core.
- Windows Forms.
- xUnit.
- Visual Studio Code.
- Git и GitHub.

## 1. Проектирование базы данных

### 1.1. Ненормализованные данные

Исходные данные заказчика содержат повторяющуюся информацию о клиентах, сотрудниках, услугах, товарах и заказах.

[Ненормализованные данные Excel](docs/UnnormalizedData.xlsx)

![Ненормализованные данные](docs/screenshots/Ненормальные_данные.png)

### 1.2. Нормализация данных

В результате нормализации создано восемь взаимосвязанных таблиц:

| Таблица | Назначение |
|---|---|
| Users | Пользователи |
| Clients | Клиенты |
| Employees | Сотрудники |
| Services | Услуги |
| Appointments | Записи |
| Products | Товары |
| Orders | Заказы |
| OrderItems | Состав заказов |

[Нормализованные данные Excel](docs/NormalizedData.xlsx)

### 1.3. ER-диаграмма

![ER-диаграмма](docs/screenshots/er_diagram_new.png)

### 1.4. Миграции

Для создания базы данных и переноса исходных данных используются миграции Entity Framework Core.

- InitialCreate — создание таблиц.
- ImportData — перенос исходных данных.
- AddOrderStatus — добавление статуса заказа.

![Создание базы данных](docs/screenshots/initial_migration.png)
![Перенос данных](docs/screenshots/import_migration.png)
![История миграций](docs/screenshots/migration_history.png)

Примеры заполненных таблиц:

- [Clients](docs/screenshots/client.png)
- [Appointments](docs/screenshots/appointments.png)
- [Orders](docs/screenshots/orders.png)
- [OrderItems](docs/screenshots/orderltems.png)

## 2. Разработка алгоритмов и приложения

### 2.1. Блок-схемы

**Авторизация**

![Авторизация](docs/screenshots/authorization.png)

**Обновление товара**

![Обновление товара](docs/screenshots/update_product.png)

**Добавление товара в корзину**

![Добавление в корзину](docs/screenshots/add_to_cart.png)

### 2.2. Подключение к базе данных

Приложение подключено к SQLite через Entity Framework Core. Для хранения паролей используется хеширование с солью на основе PBKDF2.

Первоначально алгоритмы проверялись в консольном приложении. После создания графического интерфейса неиспользуемый консольный код был удалён.

Скриншоты первоначального этапа разработки:

- [Авторизация](docs/screenshots/login_test.png)
- [Главное меню](docs/screenshots/main_menu.png)
- [Список товаров](docs/screenshots/product_list.png)
- [Поиск](docs/screenshots/product_search.png)
- [Фильтрация](docs/screenshots/product_filter.png)
- [Сортировка](docs/screenshots/product_sort.png)
- [Обновление товара](docs/screenshots/product_update.png)
- [Добавление в корзину](docs/screenshots/cart_add.png)
- [Корзина](docs/screenshots/cart_view.png)
- [Оформление заказа](docs/screenshots/checkout.png)
- [Заказ в базе данных](docs/screenshots/new_order.png)
- [Состав заказа](docs/screenshots/new_order_items.png)

## 3. Разработка пользовательского интерфейса

Графический интерфейс разработан с использованием Windows Forms. Все окна выполнены в едином стиле.

### 3.1. Авторизация и главное меню

![Авторизация](docs/screenshots_ui/login.png)
![Меню администратора](docs/screenshots_ui/admin_menu.png)
![Меню менеджера](docs/screenshots_ui/manager_menu.png)

### 3.2. Клиенты, услуги и мастера

- [Список услуг](docs/screenshots_ui/services.png)
- [Список мастеров](docs/screenshots_ui/employees.png)
- [Список клиентов](docs/screenshots_ui/clients.png)
- [Добавление клиента](docs/screenshots_ui/client_add.png)

### 3.3. Записи на процедуры

Реализовано создание, изменение и удаление записей.

![Записи](docs/screenshots_ui/appointments.png)

- [Создание записи](docs/screenshots_ui/appointment_add.png)
- [Перенос записи](docs/screenshots_ui/appointment_update.png)

### 3.4. Работа с товарами

Реализованы просмотр, поиск, фильтрация и сортировка товаров.

![Товары](docs/screenshots_ui/products.png)
![Поиск](docs/screenshots_ui/product_search.png)
![Фильтрация](docs/screenshots_ui/product_filter.png)
![Сортировка](docs/screenshots_ui/product_sort.png)

## 4. Функционал администратора и менеджера

| Функция | Администратор | Менеджер |
|---|---|---|
| Авторизация | Да | Да |
| Просмотр услуг и мастеров | Да | Да |
| Управление клиентами | Да | Да |
| Управление записями | Да | Да |
| Просмотр и поиск товаров | Да | Да |
| Добавление и изменение товаров | Да | Нет |
| Работа с корзиной | Да | Да |
| Оформление заказов | Да | Да |
| Управление заказами | Да | Нет |

### 4.1. Управление товарами

- [Добавление товара](docs/screenshots_ui/product_add.png)
- [Изменение товара](docs/screenshots_ui/product_update.png)
- [Интерфейс менеджера](docs/screenshots_ui/manager_products.png)

### 4.2. Корзина и оформление заказа

![Корзина](docs/screenshots_ui/cart.png)
![Оформление заказа](docs/screenshots_ui/checkout.png)

### 4.3. Управление заказами

Администратор может просматривать заказы, изменять количество товаров и статус заказа.

![Заказы](docs/screenshots_ui/orders.png)

- [Изменение количества](docs/screenshots_ui/order_update.png)
- [Изменение статуса](docs/screenshots_ui/order_status.png)

### 4.4. Обработка ошибок

Для обработки исключений используется try-catch. Предусмотрены проверки введённых данных и подтверждения действий.

- [Ошибка авторизации](docs/screenshots_ui/login_error.png)
- [Ошибка добавления клиента](docs/screenshots_ui/client_error.png)
- [Ошибка создания записи](docs/screenshots_ui/appointment_error.png)
- [Подтверждение отмены записи](docs/screenshots_ui/appointment_warning.png)
- [Ошибка стоимости товара](docs/screenshots_ui/product_error.png)
- [Ошибка пустой корзины](docs/screenshots_ui/cart_error.png)
- [Подтверждение изменения статуса](docs/screenshots_ui/order_warning.png)
- [Ошибка изменения заказа](docs/screenshots_ui/order_error.png)

## 5. Тестирование

### 5.1. Отладка

Отладка выполнялась с использованием точек останова в Visual Studio Code.

![Отладка](docs/screenshots/debug.png)

### 5.2. Unit-тестирование

Для автоматического тестирования используется xUnit.

| Тест | Результат |
|---|---|
| CorrectPasswordTest | Пройден |
| WrongPasswordTest | Пройден |

![Результаты тестирования](docs/screenshots/unit_tests.png)

### 5.3. Blackbox-тестирование

| Проверка | Ожидаемый результат |
|---|---|
| Неправильный пароль | Ошибка авторизации |
| Поиск отсутствующего товара | Пустой результат |

![Проверка авторизации](docs/screenshots/blackbox_login.png)
![Проверка поиска](docs/screenshots/blackbox_search.png)

После завершения разработки повторно проверены сборка проекта, автоматические тесты и работа графического приложения. Все проверки прошли успешно.

## 6. Заключение

В результате практической работы разработана информационная система салона красоты. Создана база данных из восьми таблиц, реализованы миграции, авторизация, графический интерфейс, разграничение прав доступа и управление основными рабочими процессами салона. Проведены отладка и тестирование приложения.