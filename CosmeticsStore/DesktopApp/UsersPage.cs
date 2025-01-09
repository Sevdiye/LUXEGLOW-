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
            InitializeUserRoleCheckBox();
            InitializeSorting();
        }
        private void InitializeSorting()
        {
            cbSort.SelectedIndex = 0;
        }
        private void InitializeUserRoleCheckBox()
        {
            if (checkedListBoxUserRole.Items.Count == 0)
            {
                foreach (var role in Enum.GetValues(typeof(UserRole)))
                {
                    checkedListBoxUserRole.Items.Add(role.ToString(), true);
                }
            }
        }
        private void LoadIntoGrid()
        {
            try
            {
                List<UserEntity> users = userManager.GetAllUsers();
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

                dataGridView1.Columns["Id"].HeaderText = "Id";
                dataGridView1.Columns["FirstName"].HeaderText = "First Name";
                dataGridView1.Columns["LastName"].HeaderText = "Last Name";
                dataGridView1.Columns["PhoneNumber"].HeaderText = "Phone";
                dataGridView1.Columns["Email"].HeaderText = "Email";
                dataGridView1.Columns["Address"].HeaderText = "Address";
                dataGridView1.Columns["UserRole"].HeaderText = "User Role";
            }
            else
            {
                MessageBox.Show("No users found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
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
                List<UserEntity> allUsers = userManager.GetAllUsers();

                var filteredUsers = allUsers
                    .Where(u => u.FirstName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                u.LastName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                u.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                u.PhoneNumber.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                u.Address.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                ApplyRoleFilter(filteredUsers);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while searching users: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ApplyRoleFilter(List<UserEntity> filteredUsers)
        { 
            var selectedRoles = checkedListBoxUserRole.CheckedItems.Cast<string>().ToList();

            if (selectedRoles.Count > 0)
            {
                filteredUsers = filteredUsers
                    .Where(u => selectedRoles.Contains(u.UserRole.ToString()))
                    .ToList();
            }
            BindUsersToGrid(filteredUsers);
        }


        private void ApplySorting()
        {
            try
            {
                List<UserEntity> allUsers = userManager.GetAllUsers();
                string sortOption = cbSort.SelectedItem?.ToString();

                if (string.IsNullOrEmpty(sortOption))
                    return;

                switch (sortOption)
                {
                    case "ID asc":
                        allUsers = allUsers.OrderBy(u => u.Id).ToList();
                        break;
                    case "ID desc":
                        allUsers = allUsers.OrderByDescending(u => u.Id).ToList();
                        break;
                    case "First Name asc":
                        allUsers = allUsers.OrderBy(u => u.FirstName).ToList();
                        break;
                    case "First Name desc":
                        allUsers = allUsers.OrderByDescending(u => u.FirstName).ToList();
                        break;
                    case "Last Name asc":
                        allUsers = allUsers.OrderBy(u => u.LastName).ToList();
                        break;
                    case "Last Name desc":
                        allUsers = allUsers.OrderByDescending(u => u.LastName).ToList();
                        break;
                    case "Phone number asc":
                        allUsers = allUsers.OrderBy(u => u.PhoneNumber).ToList();
                        break;
                    case "Phone number desc":
                        allUsers = allUsers.OrderByDescending(u => u.PhoneNumber).ToList();
                        break;
                    case "Email asc":
                        allUsers = allUsers.OrderBy(u => u.Email).ToList();
                        break;
                    case "Email desc":
                        allUsers = allUsers.OrderByDescending(u => u.Email).ToList();
                        break;
                    case "Address asc":
                        allUsers = allUsers.OrderBy(u => u.Address).ToList();
                        break;
                    case "Address desc":
                        allUsers = allUsers.OrderByDescending(u => u.Address).ToList();
                        break;
                }

                BindUsersToGrid(allUsers);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while sorting users: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void cbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSort.SelectedItem == null)
            {
                cbSort.SelectedIndex = 0;
            }
            ApplySorting();
        }

        private void checkedListBoxUserRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                List<UserEntity> allUsers = userManager.GetAllUsers();
                ApplyRoleFilter(allUsers);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while filtering users: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
