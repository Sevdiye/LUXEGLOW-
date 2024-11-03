using DataAcceessLayer;
using Entity;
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
    public partial class CategoryPage : Form
    {
        private CategoryManager categoryManager;
        public CategoryPage()
        {
            InitializeComponent();
            this.categoryManager = new CategoryManager(new CategoryDAO());
            LoadCategoriesIntoGrid();
        }

        private void LoadCategoriesIntoGrid()
        {
            try
            {

                List<Entity.Category> categories = categoryManager.GetAllCategories();


                if (categories != null && categories.Count > 0)
                {

                    dataGridView1.DataSource = categories;


                }
                else
                {
                    MessageBox.Show("No categories found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading categories: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnAddNewProduct_Click(object sender, EventArgs e)
        {
            CRUDPages.AddCategory addCategoryForm = new CRUDPages.AddCategory(categoryManager);
            addCategoryForm.ShowDialog();
            LoadCategoriesIntoGrid();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            CRUDPages.EditCategory updateCategoryForm = new CRUDPages.EditCategory(categoryManager);
            updateCategoryForm.ShowDialog();
            LoadCategoriesIntoGrid();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a category to delete.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            int categoryId = (int)dataGridView1.SelectedRows[0].Cells["Id"].Value;


            DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this category?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dialogResult == DialogResult.Yes)
            {
                try
                {
                    categoryManager.DeleteCategory(categoryId);
                    MessageBox.Show("Category deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCategoriesIntoGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while deleting the category: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CategoryPage_Load(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                SearchCategory(searchTerm);
            }
            else
            {
                LoadCategoriesIntoGrid();
            }
        }
        private void BindCategoriesToGrid(List<Entity.Category> categories)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = categories;
        }
        private void SearchCategory(string searchTerm)
        {
            try
            {
                var all = categoryManager.GetAllCategories();

                var filtered = all
                    .Where(c => c.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                c.Type.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                BindCategoriesToGrid(filtered);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while searching users: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}

