
using BeautySalon.Data;

namespace BeautySalon.UI;

public class OrdersForm : Form
{
    private DataGridView orders = new DataGridView();
    private DataGridView items = new DataGridView();

    private NumericUpDown quantity = new NumericUpDown();
    private ComboBox status = new ComboBox();
    private Label total = new Label();

    public OrdersForm()
    {
        Text = "Beauty Salon — Управление заказами";
        ClientSize = new Size(950, 720);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(255, 240, 246);

        Label title = new Label
        {
            Text = "Управление заказами",
            Location = new Point(25, 20),
            Size = new Size(900, 45),
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(160, 80, 120)
        };

        Controls.Add(title);

        SetupTable(orders, 25, 85, 900, 200);

        AddLabel("Состав выбранного заказа", 25, 300);

        SetupTable(items, 25, 335, 900, 170);

        total.Location = new Point(25, 515);
        total.Size = new Size(500, 35);
        total.Font = new Font("Segoe UI", 15, FontStyle.Bold);
        total.ForeColor = Color.FromArgb(160, 80, 120);

        Controls.Add(total);

        AddLabel("Количество товара", 25, 560);
        AddLabel("Статус заказа", 480, 560);

        quantity.Location = new Point(25, 590);
        quantity.Size = new Size(180, 35);
        quantity.Minimum = 1;
        quantity.Maximum = int.MaxValue;

        Controls.Add(quantity);

        status.Location = new Point(480, 590);
        status.Size = new Size(200, 35);
        status.DropDownStyle = ComboBoxStyle.DropDownList;

        status.Items.AddRange(new string[]
        {
            "Новый",
            "В обработке",
            "Выполнен",
            "Отменён"
        });

        status.SelectedIndex = 0;
        Controls.Add(status);

        AddButton("Изменить количество",
            220, 585, 230, UpdateQuantity);

        AddButton("Изменить статус",
            695, 585, 230, UpdateStatus);

        AddButton("Назад",
            695, 655, 230, () => Close());

        orders.SelectionChanged += (s, e) =>
        {
            try
            {
                LoadItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        };

        items.CellClick += (s, e) =>
        {
            if (e.RowIndex >= 0)
            {
                quantity.Value = Convert.ToInt32(
                    items.Rows[e.RowIndex]
                    .Cells["Количество"].Value);
            }
        };

        LoadOrders();
    }

    private void AddLabel(string text, int x, int y)
    {
        Controls.Add(new Label
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(400, 30),
            Font = new Font("Segoe UI", 12, FontStyle.Bold)
        });
    }

    private void SetupTable(
        DataGridView table, int x, int y,
        int width, int height)
    {
        table.Location = new Point(x, y);
        table.Size = new Size(width, height);
        table.ReadOnly = true;
        table.AllowUserToAddRows = false;
        table.AllowUserToDeleteRows = false;
        table.MultiSelect = false;
        table.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;
        table.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;
        table.BackgroundColor = Color.White;
        table.RowHeadersVisible = false;

        table.EnableHeadersVisualStyles = false;

        table.ColumnHeadersDefaultCellStyle.BackColor =
            Color.FromArgb(200, 120, 160);

        table.ColumnHeadersDefaultCellStyle.ForeColor =
            Color.White;

        Controls.Add(table);
    }

    private void AddButton(
        string text, int x, int y,
        int width, Action action)
    {
        Button button = new Button
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(width, 40),
            BackColor = Color.FromArgb(200, 120, 160),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };

        button.FlatAppearance.BorderSize = 0;

        button.Click += (s, e) =>
        {
            try
            {
                action();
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

    private void LoadOrders()
    {
        using var db = new AppDbContext();

        orders.DataSource = (
            from o in db.Orders
            join c in db.Clients on o.ClientId equals c.Id
            join u in db.Users on o.UserId equals u.Id
            orderby o.Id descending
            select new
            {
                ID = o.Id,
                Клиент = c.FullName,
                Сотрудник = u.Login,
                Статус = o.Status
            }).ToList();

        LoadItems();
    }

    private int GetOrderId()
    {
        if (orders.SelectedRows.Count == 0)
            throw new Exception("Выберите заказ!");

        return Convert.ToInt32(
            orders.SelectedRows[0].Cells["ID"].Value);
    }

    private void LoadItems()
    {
        if (orders.SelectedRows.Count == 0 ||
            !orders.Columns.Contains("ID"))
        {
            items.DataSource = null;
            total.Text = "Итого: 0 руб.";
            return;
        }

        int id = GetOrderId();

        using var db = new AppDbContext();

        var order = db.Orders.Find(id);

        if (order != null)
            status.SelectedItem = order.Status;

        var data = (
            from i in db.OrderItems
            join p in db.Products on i.ProductId equals p.Id
            where i.OrderId == id
            select new
            {
                ID = i.Id,
                Название = p.Name,
                Цена = p.Price,
                Количество = i.Quantity
            }).ToList()
            .Select(i => new
            {
                i.ID,
                i.Название,
                i.Цена,
                i.Количество,
                Сумма = i.Цена * i.Количество
            }).ToList();

        items.DataSource = data;

        total.Text = "Итого: " +
            data.Sum(i => i.Сумма) + " руб.";
    }

    private void UpdateQuantity()
    {
        int orderId = GetOrderId();

        if (items.SelectedRows.Count == 0)
            throw new Exception("Выберите товар!");

        int itemId = Convert.ToInt32(
            items.SelectedRows[0].Cells["ID"].Value);

        using var db = new AppDbContext();

        var order = db.Orders.Find(orderId);

        if (order == null)
            throw new Exception("Заказ не найден!");

        if (order.Status == "Выполнен" ||
            order.Status == "Отменён")
        {
            throw new Exception(
                "Нельзя изменять закрытый заказ!");
        }

        var item = db.OrderItems.Find(itemId);

        if (item == null || item.OrderId != orderId)
            throw new Exception("Товар не найден!");

        item.Quantity = (int)quantity.Value;

        db.SaveChanges();

        LoadItems();

        MessageBox.Show("Количество успешно изменено!");
    }

    private void UpdateStatus()
    {
        int id = GetOrderId();

        if (status.SelectedItem == null)
            throw new Exception("Выберите статус!");

        using var db = new AppDbContext();

        var order = db.Orders.Find(id);

        if (order == null)
            throw new Exception("Заказ не найден!");

        var result = MessageBox.Show(
            "Вы действительно хотите изменить статус заказа?",
            "Подтверждение",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (result != DialogResult.Yes)
            return;

        order.Status = status.SelectedItem.ToString()!;

        db.SaveChanges();

        LoadOrders();

        MessageBox.Show("Статус успешно изменён!");
    }
}
