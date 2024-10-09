using Entity;

namespace DataAcceessLayer
{
    public interface IUserDAO
    {
        void AddUser(User user);
        List<User> GetAllUsers();
        void UpdateUser(User user);
    }
}