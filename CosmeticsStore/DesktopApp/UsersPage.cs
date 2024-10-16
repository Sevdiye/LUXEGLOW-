using DataAcceessLayer;
using Entity;
using Manager;
using Microsoft.VisualBasic.ApplicationServices;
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
            this.userManager = new UserManager(new UserDAO());
            LoadIntoGrid();
        }
        private void LoadIntoGrid()
        {
            try
            {
                var users = userManager.GetAllUsers();
                BindUsersToGrid(users);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading users: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindUsersToGrid(List<UserEntity> users)
        {
            if (users != null && users.Count > 0)
            {
                dataGridView1.DataSource = users;

                dataGridView1.Columns["Password"].Visible = false;
                dataGridView1.Columns["PasswordSalt"].Visible = false;
            }
            else
            {
                MessageBox.Show("No users found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void UsersPage_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                SearchUsers(searchTerm);
            }
            else
            {
                LoadIntoGrid();
            }

        }
        private void SearchUsers(string searchTerm)
        {
            try
            {
                var allUsers = userManager.GetAllUsers();

                var filteredUsers = allUsers
                    .Where(u => u.FirstName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                u.LastName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                u.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                u.PhoneNumber.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                u.Address.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                BindUsersToGrid(filteredUsers);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while searching users: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
