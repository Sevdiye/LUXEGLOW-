using System.Security.Cryptography;
using System.Text;

namespace Entity
{
    public class UserEntity
    {
        private int id;
        private string firstName;
        private string lastName;
        private string phoneNumber;
        private string email;
        private string password;
        private byte[] passwordSalt;
        private string address;
        private UserRole userRole;

        public int Id => id;
        public string FirstName => firstName;
        public string LastName => lastName;
        public string PhoneNumber => phoneNumber;
        public string Email => email;
        public string Password => password;
        public byte[] PasswordSalt => passwordSalt;
        public string Address => address;
        public UserRole UserRole => userRole;

    
        public UserEntity(int id, string firstName, string lastName, string phoneNumber, string email, string password, byte[] passwordSalt, string address, UserRole userRole)
        {
            this.id = id;
            this.firstName = firstName;
            this.lastName = lastName;
            this.phoneNumber = phoneNumber;
            this.email = email;
            this.password = password;
            this.passwordSalt = passwordSalt;
            this.address = address;
            this.userRole = userRole;
        }
        public UserEntity() { }
        

        public bool ChangePassword(string oldPassword, string newPassword)
        {
            if (IsPassCorrect(oldPassword))
            {
                this.passwordSalt = GenerateSalt();
                this.password = HashPassword(newPassword, this.PasswordSalt);
                return true;
            }
            return false;
        }

        public static byte[] GenerateSalt(int length = 32)
        {
            byte[] salt = new byte[length];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }
            return salt;
        }

        public static string HashPassword(string password, byte[] salt)
        {
            byte[] saltedPassword = Encoding.UTF8.GetBytes(password).Concat(salt).ToArray();

            using (var sha256 = SHA256.Create())
            {
                byte[] hashedPassword = sha256.ComputeHash(saltedPassword);
                return BitConverter.ToString(hashedPassword).Replace("-", "").ToLower();
            }
        }

        public bool IsPassCorrect(string inputPass)
        {
            return HashPassword(inputPass, this.PasswordSalt) == this.Password;
        }
        public UserEntity Update(string firstName = null, string lastName = null, string phoneNumber = null,
                                 string email = null, string password = null, byte[] passwordSalt = null,
                                 string address = null, UserRole? userRole = null)
        {
            return new UserEntity(
                this.Id,
                firstName ?? this.FirstName,
                lastName ?? this.LastName,
                phoneNumber ?? this.PhoneNumber,
                email ?? this.Email,
                password ?? this.Password,
                passwordSalt ?? this.PasswordSalt,
                address ?? this.Address,
                userRole ?? this.UserRole
            );
        }
    }
}
