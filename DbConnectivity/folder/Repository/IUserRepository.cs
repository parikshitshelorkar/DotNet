using System.Reflection.Metadata;
using folder.Models;
namespace folder.Repositories;

public interface IUserRepository
{
    IReadOnlyList<User> Getall();
    bool AddUser(User user);
    bool Update(User user);
    bool Delete(User user);

}