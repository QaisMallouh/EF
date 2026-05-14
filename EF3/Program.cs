using EF3.Data;
using EF3.Models;

namespace EF3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext app = new ApplicationDbContext();
           


            var Users = new List<User> { 
                new User { Id = 1, Name = "Ahmed Al-Rashidi", Price = 1500.75m }
            , new User { Id = 2, Name = "Sara Mohammed", Price = 2300.50m },
                new User { Id = 3, Name = "Omar Khalid", Price = 980.25m },
                new User { Id = 4, Name = "Fatima Hassan", Price = 4750.00m },
                new User { Id = 5, Name = "Youssef Nasser", Price = 320.99m },
                new User { Id = 6, Name = "Layla Ibrahim", Price = 8100.60m },
                new User { Id = 7, Name = "Kareem Saleh", Price = 150.30m },
                new User { Id = 8, Name = "Nour El-Din", Price = 5500.45m },
                new User { Id = 9, Name = "Rania Mahmoud", Price = 730.80m }
                , new User { Id = 10, Name = "Ziad Tarek", Price = 999.99m }
                , };




            var result = Users.Where(p => p.Price > 1500).Select(p => new { Name = p.Name, Price = p.Price });


           foreach(var user in result)
            {
                Console.WriteLine(user.Name);
                Console.WriteLine(user.Price);

            }


            app.SaveChanges();
        }
    }
}
