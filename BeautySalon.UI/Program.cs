using System.Windows.Forms;
using BeautySalon.Data;
using BeautySalon.Services;

namespace BeautySalon.UI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        using (var db = new AppDbContext())
        {
            var hasher = new PasswordHasher();

            foreach (var user in db.Users.ToList())
            {
                if (!user.Password.Contains(':'))
                    user.Password = hasher.Hash(user.Password);
            }

            db.SaveChanges();
        }

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new LoginForm());
    }
}