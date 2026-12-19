using System.Reflection.Metadata;
using folder.Models;
namespace folder.Repositories;

public interface IUserRepository
{
    IReadOnlyList<User> GetAll();
    bool Add(User user);
    bool Update(User user);
    bool Delete(int id);

}