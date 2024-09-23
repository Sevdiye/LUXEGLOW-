namespace Entity
{
    public class User
    {
        private int id;
        private string firstName;
        private string lastName;
        private string phoneNumber;
        private string email;
        private string password;
        private string address;
        private UserRole userRole;

        public int Id => id;
        public string FirstName => firstName;
        public string LastName => lastName;
        public string PhoneNumber => phoneNumber;
        public string Email => email;
        public string Password => password;
        public string Address => address;
        public UserRole UserRole => userRole;

    
        public User(int id, string firstName, string lastName, string phoneNumber, string email, string password, string address, UserRole userRole)
        {
            this.id = id;
            this.firstName = firstName;
            this.lastName = lastName;
            this.phoneNumber = phoneNumber;
            this.email = email;
            this.password = password;
            this.address = address;
            this.userRole = userRole;
        }
    }
}
