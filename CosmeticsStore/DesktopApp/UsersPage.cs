using Manager;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesktopApp
{
    public partial class UsersPage : Form
    {
        private UserManager userManager;
        public UsersPage()
        {
            InitializeComponent();
            this.userManager = new UserManager();
            LoadIntoGrid();
        }
        private void LoadIntoGrid()
        {
            try
            {

                List<Entity.UserEntity> users = userManager.GetAllUsers();


                if (users != null && users.Count > 0)
                {

                    dataGridView1.DataSource = users;


                }
                else
                {
                    MessageBox.Show("No users found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading categories: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void UsersPage_Load(object sender, EventArgs e)
        {

        }
    }
}
