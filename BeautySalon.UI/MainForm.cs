using BeautySalon.Data;
namespace BeautySalon.UI;

public class MainForm : Form
{
    private readonly int userId;
    private readonly bool isAdmin;

    public MainForm(int userId, string login)
    {
        this.userId = userId;
        isAdmin = login == "admin";

        Text = "Beauty Salon — Главное меню";
        ClientSize = new Size(800, 580);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(255, 240, 246);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        Label title = new Label
        {
            Text = "BEAUTY SALON",
            Font = new Font("Segoe UI", 28, FontStyle.Bold),
            ForeColor = Color.FromArgb(160, 80, 120),
            Location = new Point(50, 25),
            Size = new Size(700, 60),
            TextAlign = ContentAlignment.MiddleCenter
        };

        Label role = new Label
        {
            Text = "Добро пожаловать, " + login +
                (isAdmin ? " (Администратор)" : " (Менеджер)"),
            Font = new Font("Segoe UI", 12),
            Location = new Point(50, 90),
            Size = new Size(700, 35),
            TextAlign = ContentAlignment.MiddleCenter
        };

        Controls.Add(title);
        Controls.Add(role);

        AddButton("Записи к мастерам", 50, 150);
        AddButton("Услуги салона", 420, 150);

        AddButton("Мастера", 50, 230);
        AddButton("Клиенты", 420, 230);

        AddButton("Товары", 50, 310);
        AddButton("Корзина", 420, 310);

        if (isAdmin)
        {
            AddButton("Управление заказами", 50, 390);
        }

        Button exit = new Button
        {
            Text = "Выйти из аккаунта",
            Location = new Point(250, 490),
            Size = new Size(300, 45),
            Font = new Font("Segoe UI", 11),
            BackColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };

        exit.Click += (s, e) => Close();

        Controls.Add(exit);
    }

    private void AddButton(string text, int x, int y)
    {
        Button button = new Button
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(330, 60),
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            BackColor = Color.FromArgb(200, 120, 160),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };

        button.FlatAppearance.BorderSize = 0;

        
button.Click += (s, e) =>
{
    try
    {
        using var db = new AppDbContext();

        switch (text)
        {
            case "Услуги салона":
                using (var form = new TableForm(
                    "Услуги салона",
                    db.Services.ToList().Select(s => new
                    {
                        ID = s.Id,
                        Название = s.Name,
                        Цена = s.Price
                    }).ToList()))
                {
                    form.ShowDialog(this);
                }
                break;

            case "Мастера":
                using (var form = new TableForm(
                    "Мастера салона",
                    db.Employees.Select(m => new
                    {
                        ID = m.Id,
                        Имя = m.Name
                    }).ToList()))
                {
                    form.ShowDialog(this);
                }
                break;
                case "Клиенты":
                    using (var form = new ClientsForm())
                    {
                        form.ShowDialog(this);
                    }
                    break;

                    case "Записи к мастерам":
                    using (var form = new AppointmentsForm())
                    {
                        form.ShowDialog(this);
                    }
                    break;

                    case "Товары":
                    using (var form = new ProductsForm(isAdmin))
                    {
                        form.ShowDialog(this);
                    }
                    break;

                    case "Корзина":
                        using (var form = new CartForm(userId))
                        {
                            form.ShowDialog(this);
                        }
                        break;

                        case "Управление заказами":

                            if (!isAdmin)
                                throw new Exception("Доступ запрещён!");

                            using (var form = new OrdersForm())
                            {
                                form.ShowDialog(this);
                            }

                            break;

            default:
                MessageBox.Show("Раздел: " + text);
                break;
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show(
            ex.Message,
            "Ошибка",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
};


        Controls.Add(button);
    }
}
