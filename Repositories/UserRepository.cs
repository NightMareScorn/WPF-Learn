using WPF_Learn.Data;
using WPF_Learn.Models;
using Microsoft.EntityFrameworkCore;

namespace WPF_Learn.Repositories
{
    internal class UserRepository
    {
        private readonly AppDbContext _appDbContext;

        public UserRepository()
        {
            _appDbContext = new AppDbContext();
            _appDbContext.Database.Migrate();
        }

        public User FindUserByEmail(string email)
        {
            return _appDbContext.Users.FirstOrDefault(u => u.Email == email);
        }

        public bool Exists(string email, string password)
        {
            return _appDbContext.Users.Any(u => u.Email == email && u.Password == password);
        }

        public void AddNewUser(User user)
        {
            _appDbContext.Users.Add(user);
            _appDbContext.SaveChanges();
        }
    }
}
