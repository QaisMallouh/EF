using EF3.Data;
using EF3.Models;

namespace EF3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext app = new ApplicationDbContext();
            app.Users.Remove(new User() { Id = 4 });












            app.SaveChanges();
        }
    }
}
