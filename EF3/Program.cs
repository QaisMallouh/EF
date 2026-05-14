using EF3.Data;
using EF3.Models;

namespace EF3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext app = new ApplicationDbContext();
            List<User> Users = new List<User>()
            {
                new User()
                {
                    Name= "Omar",
                    Price=2500
                },
                 new User()
                {
                    Name= "Khaled",
                    Price=2000
                }

            };
            app.Users.AddRange(Users);

           
           



           





            app.SaveChanges();
        }
    }
}
