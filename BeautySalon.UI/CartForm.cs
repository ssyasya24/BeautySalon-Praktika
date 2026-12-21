
using BeautySalon.Data;
using BeautySalon.Models;

namespace BeautySalon.UI;

public class CartForm : Form
{
    private readonly int userId;

    private Dictionary<int, int> cart = new();

    private ComboBox products = new ComboBox();
    private ComboBox clients = new ComboBox();
    private NumericUpDown quantity = new NumericUpDown();

    private DataGridView table = new DataGridView();
    private Label total = new Label();

    public CartForm(int userId)
    {
        this.userId = userId;

        Text = "Beauty Salon — Корзина";
        ClientSize = new Size(850, 600);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(255, 240, 246);

        Label title = new Label
        {
            Text = "Корзина товаров",
            Location = new Point(25, 20),
            Size = new Size(800, 45),
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(160, 80, 120)
        };

        Controls.Add(title);

        AddLabel("Товар", 25, 80);
        AddLabel("Количество", 380, 80);

        SetupCombo(products, 25, 110, 330);

        quantity.Location = new Point(380, 110);
        quantity.Size = new Size(150, 35);
        quantity.Minimum = 1;
        quantity.Maximum = 1000;
        quantity.Value = 1;

        Controls.Add(quantity);

        AddButton("В корзину", 555, 105, 270, AddToCart);

        table.Location = new Point(25, 170);
        table.Size = new Size(800, 240);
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

        total.Location = new Point(25, 425);
        total.Size = new Size(500, 35);
        total.Font = new Font("Segoe UI", 16, FontStyle.Bold);
        total.ForeColor = Color.FromArgb(160, 80, 120);

        Controls.Add(total);

        AddButton("Удалить товар", 555, 420, 270, RemoveProduct);

        AddLabel("Выберите клиента", 25, 470);
        SetupCombo(clients, 25, 500, 330);

        AddButton("Оформить заказ", 380, 495, 240, Checkout);
        AddButton("Назад", 645, 495, 180, () => Close());

        LoadData();
        LoadCart();
    }

    private void AddLabel(string text, int x, int y)
    {
        Controls.Add(new Label
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(250, 25),
            Font = new Font("Segoe UI", 11)
        });
    }

    private void SetupCombo(
        ComboBox combo, int x, int y, int width)
    {
        combo.Location = new Point(x, y);
        combo.Size = new Size(width, 35);
        combo.DropDownStyle = ComboBoxStyle.DropDownList;
        combo.Font = new Font("Segoe UI", 11);

        Controls.Add(combo);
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

    private void LoadData()
    {
        using var db = new AppDbContext();

        products.DisplayMember = "Name";
        products.ValueMember = "Id";
        products.DataSource = db.Products.ToList();

        clients.DisplayMember = "FullName";
        clients.ValueMember = "Id";
        clients.DataSource = db.Clients.ToList();
    }

    private void AddToCart()
    {
        if (products.SelectedValue == null)
            throw new Exception("Выберите товар!");

        int id = (int)products.SelectedValue;
        int count = (int)quantity.Value;

        if (cart.ContainsKey(id))
            cart[id] += count;
        else
            cart.Add(id, count);

        LoadCart();
    }

    private void LoadCart()
    {
        using var db = new AppDbContext();

        var items = db.Products.ToList()
            .Where(p => cart.ContainsKey(p.Id))
            .Select(p => new
            {
                ID = p.Id,
                Название = p.Name,
                Цена = p.Price,
                Количество = cart[p.Id],
                Сумма = p.Price * cart[p.Id]
            }).ToList();

        table.DataSource = items;

        total.Text = "Итого: " +
            items.Sum(p => p.Сумма) + " руб.";
    }

    private void RemoveProduct()
    {
        if (table.SelectedRows.Count == 0)
            throw new Exception("Выберите товар в корзине!");

        int id = Convert.ToInt32(
            table.SelectedRows[0].Cells["ID"].Value);

        cart.Remove(id);

        LoadCart();
    }

    private void Checkout()
    {
        if (cart.Count == 0)
            throw new Exception("Корзина пуста!");

        if (clients.SelectedValue == null)
            throw new Exception("Выберите клиента!");

        var result = MessageBox.Show(
            "Подтвердить оформление заказа?",
            "Подтверждение",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result != DialogResult.Yes)
            return;

        using var db = new AppDbContext();
        using var transaction = db.Database.BeginTransaction();

        var order = new Order
        {
            ClientId = (int)clients.SelectedValue,
            UserId = userId,
            Status = "Новый"
        };

        db.Orders.Add(order);
        db.SaveChanges();

        foreach (var item in cart)
        {
            db.OrderItems.Add(new OrderItem
            {
                OrderId = order.Id,
                ProductId = item.Key,
                Quantity = item.Value
            });
        }

        db.SaveChanges();
        transaction.Commit();

        cart.Clear();
        LoadCart();

        MessageBox.Show(
            "Заказ №" + order.Id + " успешно оформлен!",
            "Успешно",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}
