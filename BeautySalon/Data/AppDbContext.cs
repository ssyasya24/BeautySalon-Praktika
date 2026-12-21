using Microsoft.EntityFrameworkCore;
using BeautySalon.Models;

namespace BeautySalon.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnConfiguring(
        DbContextOptionsBuilder options)
    {
        string path = Path.GetFullPath(Path.Combine(
    AppContext.BaseDirectory,
    "..", "..", "..", "..",
    "BeautySalon", "BeautySalon.db"));

options.UseSqlite($"Data Source={path}");
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Appointment>()
            .HasOne<Client>()
            .WithMany()
            .HasForeignKey(a => a.ClientId);

        model.Entity<Appointment>()
            .HasOne<Employee>()
            .WithMany()
            .HasForeignKey(a => a.EmployeeId);

        model.Entity<Appointment>()
            .HasOne<Service>()
            .WithMany()
            .HasForeignKey(a => a.ServiceId);

        model.Entity<Order>()
            .HasOne<Client>()
            .WithMany()
            .HasForeignKey(o => o.ClientId);

        model.Entity<Order>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(o => o.UserId);

        model.Entity<OrderItem>()
            .HasOne<Order>()
            .WithMany()
            .HasForeignKey(o => o.OrderId);

        model.Entity<OrderItem>()
            .HasOne<Product>()
            .WithMany()
            .HasForeignKey(o => o.ProductId);
    }
}