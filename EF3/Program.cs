using EF3.Data;
using EF3.Models;

namespace EF3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext app = new ApplicationDbContext();
            app.Users.Update(new User() { Id = 3, Name = "Qais" });












            app.SaveChanges();
        }
    }
}
