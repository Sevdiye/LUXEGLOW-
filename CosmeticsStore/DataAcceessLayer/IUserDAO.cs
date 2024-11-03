using Entity;

namespace DataAcceessLayer
{
    public interface IUserDAO
    {
        void AddUser(UserEntity user);
        void UpdateUser(UserEntity user);
        List<UserEntity> GetAllUsers();
        UserEntity GetUserByEmail(string email);
        UserEntity GetUserById(int id);
    }
}