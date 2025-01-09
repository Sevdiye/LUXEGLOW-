using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entity;
using Manager;

namespace DesktopApp.CRUDPages
{
    public partial class AddCategory : Form
    {
        private CategoryManager categoryManager;

        public AddCategory(CategoryManager categoryManager)
        {
            InitializeComponent();
            this.categoryManager = categoryManager;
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
        private void btnAddNewProduct_Click(object sender, EventArgs e)
        {
            string categoryName = txtNameCategory.Text;
            string categoryType = cbbType.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(categoryName))
            {
                MessageBox.Show("Please enter a category name", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(categoryType))
            {
                MessageBox.Show("Please select a category type", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Check if the category with the same name already exists
                bool categoryExists = categoryManager.GetAllCategories()
                                                     .Any(c => c.Name.Equals(categoryName, StringComparison.OrdinalIgnoreCase));

                if (categoryExists)
                {
                    MessageBox.Show("A category with this name already exists. Please choose a different name.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Proceed with adding the new category
                Category newCategory = new Category(0, categoryName, categoryType);

                categoryManager.AddCategory(newCategory);

                MessageBox.Show("Category added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear the input fields
                txtNameCategory.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while adding the category: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClosePage_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
