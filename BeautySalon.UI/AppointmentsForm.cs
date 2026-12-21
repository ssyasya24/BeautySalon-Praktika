
using BeautySalon.Data;
using BeautySalon.Models;

namespace BeautySalon.UI;

public class AppointmentsForm : Form
{
    private DataGridView table = new DataGridView();
    private ComboBox clients = new ComboBox();
    private ComboBox services = new ComboBox();
    private ComboBox employees = new ComboBox();
    private DateTimePicker date = new DateTimePicker();

    public AppointmentsForm()
    {
        Text = "Beauty Salon — Записи";
        ClientSize = new Size(950, 620);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(255, 240, 246);

        Label title = new Label
        {
            Text = "Записи к мастерам",
            Location = new Point(25, 20),
            Size = new Size(900, 45),
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(160, 80, 120)
        };

        Controls.Add(title);

        table.Location = new Point(25, 85);
        table.Size = new Size(900, 260);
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

        AddLabel("Клиент", 25, 365);
        AddLabel("Услуга", 325, 365);
        AddLabel("Мастер", 625, 365);

        SetupCombo(clients, 25, 395);
        SetupCombo(services, 325, 395);
        SetupCombo(employees, 625, 395);

        AddLabel("Дата и время", 25, 440);

        date.Location = new Point(25, 470);
        date.Size = new Size(280, 35);
        date.Format = DateTimePickerFormat.Custom;
        date.CustomFormat = "dd.MM.yyyy HH:mm";
        date.Value = DateTime.Now.AddHours(1);

        Controls.Add(date);

        AddButton("Записать", 25, 550, AddAppointment);
        AddButton("Перенести", 255, 550, UpdateAppointment);
        AddButton("Отменить запись", 485, 550, DeleteAppointment);
        AddButton("Назад", 715, 550, () => Close());

        LoadData();
        LoadAppointments();
    }

    private void AddLabel(string text, int x, int y)
    {
        Controls.Add(new Label
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(280, 25),
            Font = new Font("Segoe UI", 11)
        });
    }

    private void SetupCombo(ComboBox combo, int x, int y)
    {
        combo.Location = new Point(x, y);
        combo.Size = new Size(280, 35);
        combo.Font = new Font("Segoe UI", 11);
        combo.DropDownStyle = ComboBoxStyle.DropDownList;

        Controls.Add(combo);
    }

    private void AddButton(
        string text, int x, int y, Action action)
    {
        Button button = new Button
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(210, 45),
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

        clients.DisplayMember = "FullName";
        clients.ValueMember = "Id";
        clients.DataSource = db.Clients.ToList();

        services.DisplayMember = "Name";
        services.ValueMember = "Id";
        services.DataSource = db.Services.ToList();

        employees.DisplayMember = "Name";
        employees.ValueMember = "Id";
        employees.DataSource = db.Employees.ToList();
    }

    private void LoadAppointments()
    {
        using var db = new AppDbContext();

        table.DataSource = (
            from a in db.Appointments
            join c in db.Clients on a.ClientId equals c.Id
            join s in db.Services on a.ServiceId equals s.Id
            join m in db.Employees on a.EmployeeId equals m.Id
            orderby a.Date
            select new
            {
                ID = a.Id,
                Клиент = c.FullName,
                Услуга = s.Name,
                Мастер = m.Name,
                Дата = a.Date
            }).ToList();

        table.Columns["Дата"]!.DefaultCellStyle.Format =
            "dd.MM.yyyy HH:mm";
    }

    private DateTime SelectedDate()
    {
        return new DateTime(
            date.Value.Year,
            date.Value.Month,
            date.Value.Day,
            date.Value.Hour,
            date.Value.Minute,
            0);
    }

    private void AddAppointment()
    {
        using var db = new AppDbContext();

        if (clients.SelectedValue == null ||
            services.SelectedValue == null ||
            employees.SelectedValue == null)
        {
            throw new Exception("Заполните все поля!");
        }

        int employeeId = (int)employees.SelectedValue;
        DateTime selectedDate = SelectedDate();

        if (selectedDate <= DateTime.Now)
            throw new Exception("Нельзя выбрать прошедшую дату!");

        if (db.Appointments.Any(a =>
            a.EmployeeId == employeeId &&
            a.Date == selectedDate))
        {
            throw new Exception("Мастер занят на это время!");
        }

        var appointment = new Appointment
        {
            ClientId = (int)clients.SelectedValue,
            ServiceId = (int)services.SelectedValue,
            EmployeeId = employeeId,
            Date = selectedDate
        };

        db.Appointments.Add(appointment);
        db.SaveChanges();

        LoadAppointments();

        MessageBox.Show("Запись успешно создана!");
    }

    private int GetSelectedId()
    {
        if (table.SelectedRows.Count == 0)
            throw new Exception("Выберите запись в таблице!");

        return Convert.ToInt32(
            table.SelectedRows[0].Cells["ID"].Value);
    }

    private void UpdateAppointment()
    {
        using var db = new AppDbContext();

        int id = GetSelectedId();
        var appointment = db.Appointments.Find(id);

        if (appointment == null)
            throw new Exception("Запись не найдена!");

        DateTime selectedDate = SelectedDate();

        if (selectedDate <= DateTime.Now)
            throw new Exception("Нельзя выбрать прошедшую дату!");

        if (db.Appointments.Any(a =>
            a.Id != id &&
            a.EmployeeId == appointment.EmployeeId &&
            a.Date == selectedDate))
        {
            throw new Exception("Мастер занят на это время!");
        }

        appointment.Date = selectedDate;
        db.SaveChanges();

        LoadAppointments();

        MessageBox.Show("Запись успешно перенесена!");
    }

    private void DeleteAppointment()
    {
        using var db = new AppDbContext();

        int id = GetSelectedId();
        var appointment = db.Appointments.Find(id);

        if (appointment == null)
            throw new Exception("Запись не найдена!");

        var result = MessageBox.Show(
            "Вы действительно хотите удалить запись?",
            "Предупреждение",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (result != DialogResult.Yes)
            return;

        db.Appointments.Remove(appointment);
        db.SaveChanges();

        LoadAppointments();

        MessageBox.Show("Запись успешно отменена!");
    }
}
