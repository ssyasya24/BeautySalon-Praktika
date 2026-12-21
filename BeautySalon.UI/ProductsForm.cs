
using BeautySalon.Data;
using BeautySalon.Models;

namespace BeautySalon.UI;

public class ProductsForm : Form
{
    private DataGridView table = new DataGridView();

    private TextBox search = new TextBox();
    private TextBox maxPrice = new TextBox();
    private ComboBox sort = new ComboBox();

    private TextBox name = new TextBox();
    private TextBox price = new TextBox();

    private readonly bool isAdmin;

    public ProductsForm(bool isAdmin)
    {
        this.isAdmin = isAdmin;

        Text = "Beauty Salon — Товары";
        ClientSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(255, 240, 246);

        Label title = new Label
        {
            Text = "Товары салона",
            Location = new Point(25, 20),
            Size = new Size(850, 45),
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(160, 80, 120)
        };

        Controls.Add(title);

        SetupTextBox(search, "Поиск товара", 25, 85, 250);
        SetupTextBox(maxPrice, "Максимальная цена", 295, 85, 200);

        sort.Location = new Point(515, 85);
        sort.Size = new Size(200, 35);
        sort.Font = new Font("Segoe UI", 11);
        sort.DropDownStyle = ComboBoxStyle.DropDownList;

        sort.Items.AddRange(new string[]
        {
            "Без сортировки",
            "Цена по возрастанию",
            "Цена по убыванию"
        });

        sort.SelectedIndex = 0;
        Controls.Add(sort);

        AddButton("Найти", 735, 80, 140, LoadProducts);

        table.Location = new Point(25, 140);
        table.Size = new Size(850, 280);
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
        table.Font = new Font("Segoe UI", 11);

        table.EnableHeadersVisualStyles = false;

        table.ColumnHeadersDefaultCellStyle.BackColor =
            Color.FromArgb(200, 120, 160);

        table.ColumnHeadersDefaultCellStyle.ForeColor =
            Color.White;

        Controls.Add(table);

        if (isAdmin)
        {
            SetupTextBox(name, "Название товара", 25, 450, 400);
            SetupTextBox(price, "Цена товара", 450, 450, 425);

            AddButton("Добавить", 25, 510, 260, AddProduct);
            AddButton("Изменить", 320, 510, 260, UpdateProduct);

            table.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    name.Text = Convert.ToString(
                        table.Rows[e.RowIndex].Cells["Название"].Value);

                    price.Text = Convert.ToString(
                        table.Rows[e.RowIndex].Cells["Цена"].Value);
                }
            };
        }

        AddButton("Назад", 615, 510, 260, () => Close());

        LoadProducts();
    }

    private void SetupTextBox(
        TextBox box, string placeholder,
        int x, int y, int width)
    {
        box.Location = new Point(x, y);
        box.Size = new Size(width, 35);
        box.Font = new Font("Segoe UI", 11);
        box.PlaceholderText = placeholder;

        Controls.Add(box);
    }

    private void AddButton(
        string text, int x, int y,
        int width, Action action)
    {
        Button button = new Button
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(width, 45),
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

    private void LoadProducts()
    {
        using var db = new AppDbContext();

        var products = db.Products.ToList();

        if (!string.IsNullOrWhiteSpace(search.Text))
        {
            products = products.Where(p =>
                p.Name.Contains(
                    search.Text.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (!string.IsNullOrWhiteSpace(maxPrice.Text))
        {
            if (!decimal.TryParse(maxPrice.Text, out decimal max)
                || max < 0)
            {
                throw new Exception("Введите корректную цену!");
            }

            products = products.Where(p => p.Price <= max)
                .ToList();
        }

        if (sort.SelectedIndex == 1)
        {
            products = products.OrderBy(p => p.Price).ToList();
        }

        if (sort.SelectedIndex == 2)
        {
            products = products.OrderByDescending(p => p.Price)
                .ToList();
        }

        table.DataSource = products.Select(p => new
        {
            ID = p.Id,
            Название = p.Name,
            Цена = p.Price
        }).ToList();
    }

    private decimal GetPrice()
    {
        if (string.IsNullOrWhiteSpace(name.Text))
            throw new Exception("Введите название товара!");

        if (!decimal.TryParse(price.Text, out decimal value)
            || value <= 0)
        {
            throw new Exception("Цена должна быть больше нуля!");
        }

        return value;
    }

    private void AddProduct()
    {
        if (!isAdmin)
            throw new Exception("Доступ запрещён!");

        decimal value = GetPrice();

        using var db = new AppDbContext();

        var product = new Product
        {
            Name = name.Text.Trim(),
            Price = value
        };

        db.Products.Add(product);
        db.SaveChanges();

        ResetFields();

        MessageBox.Show("Товар успешно добавлен!");
    }

    private void UpdateProduct()
    {
        if (!isAdmin)
            throw new Exception("Доступ запрещён!");

        if (table.SelectedRows.Count == 0)
            throw new Exception("Выберите товар в таблице!");

        decimal value = GetPrice();

        int id = Convert.ToInt32(
            table.SelectedRows[0].Cells["ID"].Value);

        using var db = new AppDbContext();

        var product = db.Products.Find(id);

        if (product == null)
            throw new Exception("Товар не найден!");

        product.Name = name.Text.Trim();
        product.Price = value;

        db.SaveChanges();

        ResetFields();

        MessageBox.Show("Товар успешно изменён!");
    }

    private void ResetFields()
    {
        name.Clear();
        price.Clear();
        search.Clear();
        maxPrice.Clear();
        sort.SelectedIndex = 0;

        LoadProducts();
    }
}
