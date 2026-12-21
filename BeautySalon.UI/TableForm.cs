
namespace BeautySalon.UI;

public class TableForm : Form
{
    public TableForm(string title, object data)
    {
        Text = "Beauty Salon — " + title;
        ClientSize = new Size(750, 450);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(255, 240, 246);

        Label label = new Label
        {
            Text = title,
            Location = new Point(25, 20),
            Size = new Size(700, 45),
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(160, 80, 120)
        };

        DataGridView table = new DataGridView
        {
            Location = new Point(25, 85),
            Size = new Size(700, 280),
            DataSource = data,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            RowHeadersVisible = false,
            BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 11)
        };

        table.EnableHeadersVisualStyles = false;

        table.ColumnHeadersDefaultCellStyle.BackColor =
            Color.FromArgb(200, 120, 160);

        table.ColumnHeadersDefaultCellStyle.ForeColor =
            Color.White;

        table.DefaultCellStyle.SelectionBackColor =
            Color.FromArgb(235, 190, 215);

        table.DefaultCellStyle.SelectionForeColor =
            Color.Black;

        table.RowTemplate.Height = 35;

        Button back = new Button
        {
            Text = "Назад",
            Location = new Point(525, 385),
            Size = new Size(200, 40),
            BackColor = Color.FromArgb(200, 120, 160),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };

        back.FlatAppearance.BorderSize = 0;
        back.Click += (s, e) => Close();

        Controls.AddRange(new Control[]
        {
            label, table, back
        });
    }
}
