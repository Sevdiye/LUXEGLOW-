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

namespace DesktopApp.CRUDPages
{
    public partial class EditCategory : Form
    {
        private CategoryManager categoryManager;
        public EditCategory(CategoryManager categoryManager)
        {
            InitializeComponent();
            this.categoryManager = categoryManager;

            LoadCategoriesIntoComboBox();
        }

        private void LoadCategoriesIntoComboBox()
        {
            try
            {
                List<Entity.Category> categories = categoryManager.GetAllCategories();

                cbbUpdate.Items.Clear();

                foreach (var category in categories)
                {
                    cbbUpdate.Items.Add(new
                    {
                        Text = $"{category.Id} - {category.Name}",
                        Value = category.Id
                    });
                }

                cbbUpdate.DisplayMember = "Text";
                cbbUpdate.ValueMember = "Value";
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading categories: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == WM_NCHITTEST)
                m.Result = (IntPtr)(HT_CAPTION);
        }

        private const int WM_NCHITTEST = 0x84;
        private const int HT_CLIENT = 0x1;
        private const int HT_CAPTION = 0x2;

        private void btnUpdateProduct_Click(object sender, EventArgs e)
        {
            if (cbbUpdate.SelectedItem == null)
            {
                MessageBox.Show("Please select a category to update.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int categoryId = (int)((dynamic)cbbUpdate.SelectedItem).Value;
            string newCategoryName = txtNameCategory.Text;
            string newCategoryType = cbbType.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(newCategoryName))
            {
                MessageBox.Show("Please enter a valid category name.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(newCategoryType))
            {
                MessageBox.Show("Please select a valid category type.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Check if the updated category name already exists (excluding the current category being updated)
                bool categoryExists = categoryManager.GetAllCategories()
                                                      .Any(c => c.Name.Equals(newCategoryName, StringComparison.OrdinalIgnoreCase) && c.Id != categoryId);

                if (categoryExists)
                {
                    MessageBox.Show("A category with this name already exists. Please choose a different name.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Proceed with updating the category
                Category updatedCategory = new Category(categoryId, newCategoryName, newCategoryType);
                categoryManager.UpdateCategory(updatedCategory);

                MessageBox.Show("Category updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadCategoriesIntoComboBox();
                txtNameCategory.Clear();
                cbbType.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while updating the category: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnClosePage_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbbType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbbUpdate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbUpdate.SelectedItem != null)
            {
                int selectedCategoryId = (int)((dynamic)cbbUpdate.SelectedItem).Value;
                Category selectedCategory = categoryManager.GetCategoryById(selectedCategoryId);

                if (selectedCategory != null)
                {
                    txtNameCategory.Text = selectedCategory.Name;

                    // Check if the type exists in the cbbType items
                    if (cbbType.Items.Contains(selectedCategory.Type))
                    {
                        cbbType.SelectedItem = selectedCategory.Type; // Set selected item based on type
                    }

                }
            }
        }
    }

}
