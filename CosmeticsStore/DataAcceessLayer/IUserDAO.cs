using Entity;

namespace DataAcceessLayer
{
    public interface IUserDAO
    {
        bool IsEmailInUse(string email);
        void AddUser(UserEntity user);
        void UpdateUser(UserEntity user);
        List<UserEntity> GetAllUsers();
        UserEntity GetUserByEmail(string email);
        UserEntity GetUserById(int id);
        string GetEmailByOrderId(int orderId);
        void DeleteUser(int userId);
    }
}