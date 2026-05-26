using WebApiUsingJWT.Models;

namespace WebApiUsingJWT.Repository
{
    public interface IUserRepository
    {

        Task<IEnumerable<Users>> GetAllUsers();

        Task<Users> InsertUser(Users users);

        Task<Users> Login(LoginModel obj);

        Task SaveAsync();

    }
}
