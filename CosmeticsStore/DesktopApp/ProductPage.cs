using DataAcceessLayer;
using DataAccessLayer;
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
    public partial class ProductPage : Form
    {
        private ProductManager productManager;
        private CategoryManager categoryManager;

        public ProductPage()
        {
            InitializeComponent();
            this.productManager = new ProductManager(new ProductDAO());
            this.categoryManager = new CategoryManager(new CategoryDAO());
            LoadIntoGrid();
        }

        private void btnAddNewProduct_Click(object sender, EventArgs e)
        {
            CRUDPages.AddProduct addCategoryForm = new CRUDPages.AddProduct(productManager, categoryManager);
            addCategoryForm.ShowDialog();
        }
        private void LoadIntoGrid()
        {
            try
            {

                var products = productManager.GetAllProducts();
                dataGridViewProducts.AutoGenerateColumns = true;
                BindCategoriesToGrid(products);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading categories: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BindCategoriesToGrid(List<Product> products)
        {
            if (products != null && products.Count > 0)
            {
                dataGridViewProducts.DataSource = products;
                dataGridViewProducts.Columns["Category"].Visible = false;

            }
            else
            {
                MessageBox.Show("No products found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void dataGridViewProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                SearchProduct(searchTerm);
            }
            else
            {
                LoadIntoGrid();
            }
        }

        private void SearchProduct(string searchTerm)
        {
            try
            {
                var allProducts = productManager.GetAllProducts();

            
                string lowerCaseSearchTerm = searchTerm.ToLower();

                var filteredProducts = allProducts
                    .Where(product =>
                        (!string.IsNullOrEmpty(product.Name) && product.Name.Contains(lowerCaseSearchTerm, StringComparison.OrdinalIgnoreCase)) ||
                        (!string.IsNullOrEmpty(product.Type) && product.Type.Contains(lowerCaseSearchTerm, StringComparison.OrdinalIgnoreCase)) ||
                        (!string.IsNullOrEmpty(product.Description) && product.Description.Contains(lowerCaseSearchTerm, StringComparison.OrdinalIgnoreCase)) ||
                        (!string.IsNullOrEmpty(product.Category?.Name) && product.Category.Name.Contains(lowerCaseSearchTerm, StringComparison.OrdinalIgnoreCase)) ||
                        product.Price.ToString().Contains(lowerCaseSearchTerm) ||
                        product.Quantity.ToString().Contains(lowerCaseSearchTerm)
                    )
                    .ToList();

                BindCategoriesToGrid(filteredProducts);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while searching for products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridViewProducts.SelectedRows.Count > 0)
            {
                // Get the selected product
                var selectedRow = dataGridViewProducts.SelectedRows[0];
                var selectedProduct = (Product)selectedRow.DataBoundItem;

                // Confirm deletion
                var confirmResult = MessageBox.Show($"Are you sure you want to delete the product '{selectedProduct.Name}'?",
                                                     "Confirm Deletion",
                                                     MessageBoxButtons.YesNo,
                                                     MessageBoxIcon.Warning);

                if (confirmResult == DialogResult.Yes)
                {
                    try
                    {
                     
                        productManager.DeleteProduct(selectedProduct.Id);

                        
                        LoadIntoGrid();

                        MessageBox.Show("Product deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while deleting the product: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a product to delete.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
