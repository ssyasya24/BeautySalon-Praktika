
using BeautySalon.Data;
using BeautySalon.Services;

namespace BeautySalon.UI;

public class LoginForm : Form
{
    private TextBox login = new TextBox();
    private TextBox password = new TextBox();

    public LoginForm()
    {
        Text = "Beauty Salon — Авторизация";
        ClientSize = new Size(420, 400);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(255, 240, 246);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        Label title = new Label
        {
            Text = "BEAUTY SALON",
            Font = new Font("Segoe UI", 26, FontStyle.Bold),
            ForeColor = Color.FromArgb(160, 80, 120),
            Location = new Point(35, 40),
            Size = new Size(350, 50),
            TextAlign = ContentAlignment.MiddleCenter
        };

        Label subtitle = new Label
        {
            Text = "Вход в систему",
            Font = new Font("Segoe UI", 13),
            Location = new Point(60, 100),
            Size = new Size(300, 30),
            TextAlign = ContentAlignment.MiddleCenter
        };

        login.Location = new Point(60, 165);
        login.Size = new Size(300, 35);
        login.Font = new Font("Segoe UI", 12);
        login.PlaceholderText = "Логин";

        password.Location = new Point(60, 220);
        password.Size = new Size(300, 35);
        password.Font = new Font("Segoe UI", 12);
        password.PlaceholderText = "Пароль";
        password.UseSystemPasswordChar = true;

        Button button = new Button
        {
            Text = "Войти",
            Location = new Point(60, 285),
            Size = new Size(300, 45),
            BackColor = Color.FromArgb(200, 120, 160),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat
        };

        button.FlatAppearance.BorderSize = 0;
        button.Click += LoginClick;

        AcceptButton = button;

        Controls.AddRange(new Control[]
        {
            title, subtitle, login, password, button
        });
    }

    private void LoginClick(object? sender, EventArgs e)
    {
        try
        {
            using var db = new AppDbContext();
            var auth = new AuthService(db);

            var user = auth.Login(login.Text, password.Text);

            if (user == null)
                throw new Exception("Неверный логин или пароль!");

            Hide();

try
{
    using var main = new MainForm(user.Id, user.Login);
    main.ShowDialog();
}
finally
{
    password.Clear();
    Show();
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
    }
}
