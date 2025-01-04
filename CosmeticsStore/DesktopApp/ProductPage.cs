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
    public partial class ProductPage : Form
    {
        private ProductManager productManager;
        private CategoryManager categoryManager;
        private int currentPage = 1;
        private int pageSize = 15;
        public ProductPage()
        {
            InitializeComponent();
            this.productManager = new ProductManager(new ProductDAO());
            this.categoryManager = new CategoryManager(new CategoryDAO());
            LoadIntoGrid();
            LoadIntoGridSkincare();
            LoadIntoGridMakeup();
        }

        private void btnAddNewProduct_Click(object sender, EventArgs e)
        {
            CRUDPages.AddProduct addCategoryForm = new CRUDPages.AddProduct(productManager, categoryManager);
            addCategoryForm.ShowDialog();

            LoadIntoGrid();
            LoadIntoGridSkincare();
            LoadIntoGridMakeup();

        }
        private void LoadIntoGrid()
        {
            try
            {
                // Use the paginated method to get a subset of products for the current page
                var products = productManager.GetAllProductsPaginated(currentPage, pageSize);
                dataGridViewProducts.AutoGenerateColumns = true;
                BindCategoriesToGrid(products);

                // Optionally, update the total product count to handle pagination correctly
                int totalProductCount = productManager.GetTotalProductsCount();
                UpdatePaginationControls(totalProductCount);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BindCategoriesToGrid(List<Product> products)
        {
            if (products != null && products.Count > 0)
            {
                dataGridViewProducts.DataSource = products;
               // dataGridViewProducts.Columns["Category"].Visible = false;
                dataGridViewProducts.Columns["Image"].Visible = false;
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
                LoadIntoGridSkincare();
                LoadIntoGridMakeup();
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

                var selectedRow = dataGridViewProducts.SelectedRows[0];
                var selectedProduct = (Product)selectedRow.DataBoundItem;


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
                        LoadIntoGridMakeup();
                        LoadIntoGridSkincare();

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
        private void LoadIntoGridMakeup()
        {
            try
            {
                var makeupProducts = productManager.GetAllMakeupProducts(currentPage, pageSize, "NameAsc");
                dataGridViewMakeup.AutoGenerateColumns = true;
                dataGridViewMakeup.DataSource = makeupProducts;
                dataGridViewMakeup.Columns["Category"].Visible = false;
                dataGridViewMakeup.Columns["Image"].Visible = false;
                dataGridViewMakeup.Columns["Type"].Visible = false;

                // Optionally, update the total product count to handle pagination correctly
                int totalMakeupCount = productManager.GetTotalMakeupProductsCount();
                UpdatePaginationControls(totalMakeupCount);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading makeup products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadIntoGridSkincare()
        {
            try
            {
                var skincareProducts = productManager.GetAllSkincareProducts(currentPage, pageSize, "NameAsc");
                dataGridViewSkincare.AutoGenerateColumns = true;
                dataGridViewSkincare.DataSource = skincareProducts;
                dataGridViewSkincare.Columns["Category"].Visible = false;
                dataGridViewSkincare.Columns["Image"].Visible = false;
                dataGridViewSkincare.Columns["Type"].Visible = false;

                // Optionally, update the total product count to handle pagination correctly
                int totalSkincareCount = productManager.GetTotaSkincareProductsCount();
                UpdatePaginationControls(totalSkincareCount);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading skincare products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridViewProducts.SelectedRows.Count > 0)
            {
                // Get the selected product
                var selectedRow = dataGridViewProducts.SelectedRows[0];
                var selectedProduct = (Product)selectedRow.DataBoundItem;

                // Redirect to UpdateProduct page with the selected product
                CRUDPages.UpdateProduct updateProductForm = new CRUDPages.UpdateProduct(selectedProduct, productManager);
                updateProductForm.ShowDialog();

                // Reload grid to reflect changes
                LoadIntoGrid();
                LoadIntoGridSkincare();
                LoadIntoGridMakeup();
            }
            else
            {
                MessageBox.Show("Please select a product to edit.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void UpdatePaginationControls(int totalProductCount)
        {
            int totalPages = (int)Math.Ceiling((double)totalProductCount / pageSize);

            
            btnPrevious.Enabled = currentPage > 1;
            btnNext.Enabled = currentPage < totalPages;

          
            lblPageNumber.Text = $"Page {currentPage} of {totalPages}";
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage++;
               
                LoadIntoGrid();
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            currentPage--;
            
            LoadIntoGrid();
        }
    }
}
