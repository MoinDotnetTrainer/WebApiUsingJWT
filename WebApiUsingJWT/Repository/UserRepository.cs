using Microsoft.EntityFrameworkCore;
using WebApiUsingJWT.Models;

namespace WebApiUsingJWT.Repository
{
    public class UserRepository : IUserRepository
    {
        public readonly AppDb _context;
        public UserRepository(AppDb context) { _context = context; }
        public async Task<IEnumerable<Users>> GetAllUsers()
        {
            return await _context.Users.ToListAsync();
        }
        public async Task<Users> InsertUser(Users user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }
        public async Task<Users> Login(LoginModel obj)
        {
            return await _context.Users.FirstOrDefaultAsync(x => x.Email == obj.EmailId && x.Password == obj.Password);
        }
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
