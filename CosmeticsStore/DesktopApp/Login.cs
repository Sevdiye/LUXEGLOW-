namespace DesktopApp
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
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
            if (email == "admin@outlook.com" && password == "admin12345")
            {
       
                MessageBox.Show("Welcome, Admin!");
               
                HomePage mainForm = new HomePage();
                this.Hide();
                mainForm.Show(); 
            }
            else
            {
                
                MessageBox.Show("Invalid email or password. Please try again.");
            }
        }
    }
}
