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

        // Method to populate the ComboBox with category ID and Name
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
            string newCategoryName = txtNameCategory.Text.Trim();


            if (string.IsNullOrEmpty(newCategoryName))
            {
                MessageBox.Show("Please enter a valid category name.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {

                Entity.Category updatedCategory = new Entity.Category(categoryId, newCategoryName);

                categoryManager.UpdateCategory(updatedCategory);

                MessageBox.Show("Category updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


                LoadCategoriesIntoComboBox();
                txtNameCategory.Clear();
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
    }

}
