
using BeautySalon.Data;
using BeautySalon.Models;

namespace BeautySalon.UI;

public class ClientsForm : Form
{
    private DataGridView table = new DataGridView();
    private TextBox name = new TextBox();
    private TextBox phone = new TextBox();

    public ClientsForm()
    {
        Text = "Beauty Salon — Клиенты";
        ClientSize = new Size(800, 550);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(255, 240, 246);

        Label title = new Label
        {
            Text = "Клиенты салона",
            Location = new Point(25, 20),
            Size = new Size(750, 45),
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(160, 80, 120)
        };

        table.Location = new Point(25, 85);
        table.Size = new Size(750, 250);
        table.ReadOnly = true;
        table.AllowUserToAddRows = false;
        table.AllowUserToDeleteRows = false;
        table.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;
        table.BackgroundColor = Color.White;
        table.RowHeadersVisible = false;
        table.Font = new Font("Segoe UI", 11);

        table.EnableHeadersVisualStyles = false;
        table.ColumnHeadersDefaultCellStyle.BackColor =
            Color.FromArgb(200, 120, 160);
        table.ColumnHeadersDefaultCellStyle.ForeColor =
            Color.White;

        Label subtitle = new Label
        {
            Text = "Добавление нового клиента",
            Location = new Point(25, 350),
            Size = new Size(500, 35),
            Font = new Font("Segoe UI", 14, FontStyle.Bold)
        };

        name.Location = new Point(25, 400);
        name.Size = new Size(360, 35);
        name.Font = new Font("Segoe UI", 12);
        name.PlaceholderText = "ФИО клиента";

        phone.Location = new Point(415, 400);
        phone.Size = new Size(360, 35);
        phone.Font = new Font("Segoe UI", 12);
        phone.PlaceholderText = "Номер телефона";

        Button add = new Button
        {
            Text = "Добавить клиента",
            Location = new Point(25, 470),
            Size = new Size(360, 45),
            BackColor = Color.FromArgb(200, 120, 160),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };

        add.Click += AddClient;

        Button back = new Button
        {
            Text = "Назад",
            Location = new Point(415, 470),
            Size = new Size(360, 45),
            BackColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };

        back.Click += (s, e) => Close();

        Controls.AddRange(new Control[]
        {
            title, table, subtitle,
            name, phone, add, back
        });

        LoadClients();
    }

    private void LoadClients()
    {
        using var db = new AppDbContext();

        table.DataSource = db.Clients.Select(c => new
        {
            ID = c.Id,
            ФИО = c.FullName,
            Телефон = c.Phone
        }).ToList();
    }

    private void AddClient(object? sender, EventArgs e)
    {
        try
        {
            using var db = new AppDbContext();

            if (string.IsNullOrWhiteSpace(name.Text) ||
                string.IsNullOrWhiteSpace(phone.Text))
            {
                throw new Exception("Заполните все поля!");
            }

            if (db.Clients.Any(c => c.Phone == phone.Text.Trim()))
            {
                throw new Exception(
                    "Клиент с таким номером уже существует!");
            }

            var client = new Client
            {
                FullName = name.Text.Trim(),
                Phone = phone.Text.Trim()
            };

            db.Clients.Add(client);
            db.SaveChanges();

            name.Clear();
            phone.Clear();

            LoadClients();

            MessageBox.Show(
                "Клиент успешно добавлен!",
                "Успешно",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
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
