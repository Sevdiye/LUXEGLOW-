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
            InitializeFilters();
            InitializeSorting();
        }
        private void InitializeFilters()
        {
            foreach (int index in Enumerable.Range(0, checkedListBoxMakeupOrSkincare.Items.Count))
            {
                checkedListBoxMakeupOrSkincare.SetItemChecked(index, true);
            }
        }
        private void InitializeSorting()
        {
            cbSort.SelectedIndex = 0;   
        }
        private void LoadCategoriesIntoGrid()
        {
            try
            {
                List<Category> categories = categoryManager.GetAllCategories();
                if (categories != null && categories.Count > 0)
                {
                    BindCategoriesToGrid(categories);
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
        private void BindCategoriesToGrid(List<Entity.Category> categories)
        {
            var displayData = categories.Select(c => new
            {
                c.Id,
                c.Name,
                c.Type
            }).ToList();

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = displayData;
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
        //update
        private void button1_Click(object sender, EventArgs e)
        {
            CRUDPages.EditCategory updateCategoryForm = new CRUDPages.EditCategory(categoryManager);
            updateCategoryForm.ShowDialog();
            LoadCategoriesIntoGrid();
        }
        //delete
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a category to delete.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int categoryId = (int)dataGridView1.SelectedRows[0].Cells["Id"].Value;

            DialogResult dialogResult = MessageBox.Show(
                "Are you sure you want to delete this category?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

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
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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

        private void SearchCategory(string searchTerm)
        {
            try
            {
                List<Category> allCategories = categoryManager.GetAllCategories();

                List<Category> filteredCategories = allCategories
                    .Where(c => c.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) || c.Type.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                BindCategoriesToGrid(filteredCategories);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while searching categories: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplySorting(List<Category> categoriesToSort)
        {
            try
            {
                if (cbSort.SelectedItem == null)
                {
                    MessageBox.Show("Please select a sorting option.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                switch (cbSort.SelectedItem.ToString())
                {
                    case "ID asc":
                        categoriesToSort = categoriesToSort.OrderBy(c => c.Id).ToList();
                        break;
                    case "ID desc":
                        categoriesToSort = categoriesToSort.OrderByDescending(c => c.Id).ToList();
                        break;
                    case "Name asc":
                        categoriesToSort = categoriesToSort.OrderBy(c => c.Name).ToList();
                        break;
                    case "Name desc":
                        categoriesToSort = categoriesToSort.OrderByDescending(c => c.Name).ToList();
                        break;
                }

                BindCategoriesToGrid(categoriesToSort);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while sorting categories: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<Category> ApplyFilters()
        {
            List<Category> allCategories = categoryManager.GetAllCategories();
            List<string> selectedTypes = checkedListBoxMakeupOrSkincare.CheckedItems.Cast<string>().ToList();

            if (selectedTypes.Count == 2)
            {
                return allCategories;
            }
            else if (selectedTypes.Contains("Makeup") && !selectedTypes.Contains("Skincare"))
            {
                return allCategories.Where(c => c.Type == "Makeup").ToList();
            }
            else if (!selectedTypes.Contains("Makeup") && selectedTypes.Contains("Skincare"))
            {
                return allCategories.Where(c => c.Type == "Skincare").ToList();
            }
            else
            {
                return new List<Category>(); 
            }
        }
        private void cbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSort.SelectedItem == null)
            {
                cbSort.SelectedIndex = 0; 
            }
            List<Category> filteredCategories = ApplyFilters();
            ApplySorting(filteredCategories);
        }

        private void checkedListBoxMakeupOrSkincare_SelectedIndexChanged(object sender, EventArgs e)
        {
            List<Category> filteredCategories = ApplyFilters();
            ApplySorting(filteredCategories);
        }
    }
}

