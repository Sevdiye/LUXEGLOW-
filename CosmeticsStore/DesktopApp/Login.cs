using Entity;
using Manager;
using System.ComponentModel.DataAnnotations;

using Models;
using DataAcceessLayer;  // Namespace where LoginDTO resides


namespace DesktopApp
{
    public partial class Login : Form
    {
        private UserManager userManager;
        public Login()
        {
            InitializeComponent();
            userManager = new UserManager(new UserDAO());
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            string email = emailTxb.Text;
            string password = passwordThx.Text; 

            
            var loginDto = new LoginDTO { EmailAddress = email, Password = password };

            
            var context = new ValidationContext(loginDto, null, null);
            var validationResults = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(loginDto, context, validationResults, true);

            if (!isValid)
            {
               
                foreach (var validationResult in validationResults)
                {
                    MessageBox.Show(validationResult.ErrorMessage);
                }
                return;
            }

            
            UserEntity user = userManager.FindUser(email, password);
            if (user != null)
            {
                
                if (user.UserRole == UserRole.Admin)
                {
                    MessageBox.Show("Welcome, Admin!");

                    MainForm mainForm = new MainForm();
                    this.Hide();
                    mainForm.Show(); 
                }
                else
                {
                    MessageBox.Show("Access denied. Only Admin users are allowed.");
                }
            }
            else
            {
                MessageBox.Show("Invalid email or password. Please try again.");
            }
        }
    }
    
}
