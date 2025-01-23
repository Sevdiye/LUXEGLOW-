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
        private OrderManager orderManager;

        private int currentPageProducts = 1;
        private int currentPageMakeup = 1;
        private int currentPageSkincare = 1;

        private int pageSizeProducts = 20;
        private int pageSizeMakeup = 15;
        private int pageSizeSkincare = 15;

        public ProductPage()
        {
            InitializeComponent();
            this.productManager = new ProductManager(new ProductDAO());
            this.categoryManager = new CategoryManager(new CategoryDAO());
            this.orderManager = new OrderManager(new OrderDAO());
            LoadIntoGrid();
            LoadIntoGridSkincare();
            LoadIntoGridMakeup();
            PopulateCategoryList();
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
                List<Product> products = productManager.GetAllProductsPaginated(currentPageProducts, pageSizeProducts);
                dataGridViewProducts.AutoGenerateColumns = true;
                BindCategoriesToGrid(products);

                dataGridViewProducts.Columns["Id"].HeaderText = "ID";
                dataGridViewProducts.Columns["Name"].HeaderText = "Name";
                dataGridViewProducts.Columns["Price"].HeaderText = "Price";
                dataGridViewProducts.Columns["Description"].HeaderText = "Description";
                dataGridViewProducts.Columns["CategoryName"].HeaderText = "Category Name";
                dataGridViewProducts.Columns["Quantity"].HeaderText = "Quantity";

                int totalProductCount = productManager.GetTotalProductsCount();
                UpdatePaginationControls(currentPageProducts, totalProductCount, pageSizeProducts, btnPrevious, btnNext, lblPageNumber);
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
                // Transform the data for display
                var productDisplayList = products.Select(product => new
                {
                    product.Id,
                    product.Name,
                    product.Price,
                    product.Description,
                    CategoryName = product.Category?.Name,
                    product.Quantity
                }).ToList();

                dataGridViewProducts.DataSource = productDisplayList;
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
                var selectedProductData = (dynamic)selectedRow.DataBoundItem;

                var confirmResult = MessageBox.Show($"Are you sure you want to delete the product '{selectedProductData.Name}'?",
                                                     "Confirm Deletion",
                                                     MessageBoxButtons.YesNo,
                                                     MessageBoxIcon.Warning);

                if (confirmResult == DialogResult.Yes)
                {
                    try
                    {
                        bool isProductInCart = orderManager.IsProductInCart(selectedProductData.Id);

                        if (isProductInCart)
                        {
                            MessageBox.Show("Cannot delete product as it is currently in a cart.",
                                            "Error",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Error);
                            return;
                        }
                       
                        var selectedProduct = productManager.GetProductById(selectedProductData.Id);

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
                var makeupProducts = productManager.GetAllMakeupProducts(currentPageMakeup, pageSizeMakeup, "NameAsc");
                dataGridViewMakeup.AutoGenerateColumns = true;
                dataGridViewMakeup.DataSource = makeupProducts;

           
                dataGridViewMakeup.Columns["Id"].HeaderText = "ID";
                dataGridViewMakeup.Columns["Name"].HeaderText = "Name";
                dataGridViewMakeup.Columns["Price"].HeaderText = "Price";
                dataGridViewMakeup.Columns["Category"].HeaderText = "Category ID";
                dataGridViewMakeup.Columns["Description"].HeaderText = "Description";
                dataGridViewMakeup.Columns["Category"].HeaderText = "Category";
                dataGridViewMakeup.Columns["Quantity"].HeaderText = "Quantity";

               
                dataGridViewMakeup.Columns["Image"].Visible = false;
                dataGridViewMakeup.Columns["Type"].Visible = false;

                int totalMakeupCount = productManager.GetTotalMakeupProductsCount();
                UpdatePaginationControls(currentPageMakeup, totalMakeupCount, pageSizeMakeup, btnPreviousMakeup, btnNextMakeup, lblPageNumberMakeup);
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
                var skincareProducts = productManager.GetAllSkincareProducts(currentPageSkincare, pageSizeSkincare, "NameAsc");
                dataGridViewSkincare.AutoGenerateColumns = true;
                dataGridViewSkincare.DataSource = skincareProducts;

                dataGridViewSkincare.Columns["Id"].HeaderText = "ID";
                dataGridViewSkincare.Columns["Name"].HeaderText = "Name";
                dataGridViewSkincare.Columns["Price"].HeaderText = "Price";
                dataGridViewSkincare.Columns["Description"].HeaderText = "Description";
                dataGridViewSkincare.Columns["Category"].HeaderText = "Category";
                dataGridViewSkincare.Columns["Quantity"].HeaderText = "Quantity";

                dataGridViewSkincare.Columns["Category"].Visible = false;
                dataGridViewSkincare.Columns["Image"].Visible = false;
                dataGridViewSkincare.Columns["Type"].Visible = false;

                int totalSkincareCount = productManager.GetTotaSkincareProductsCount();
                UpdatePaginationControls(currentPageSkincare, totalSkincareCount, pageSizeSkincare, btnPreviousSkincare, btnNextSkincare, lblPageNumberSkincare);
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
                var selectedRow = dataGridViewProducts.SelectedRows[0];
                var selectedProductData = (dynamic)selectedRow.DataBoundItem; 

                try
                {
                    var selectedProduct = productManager.GetProductById(selectedProductData.Id);

                    if (selectedProduct != null)
                    {
                        using (CRUDPages.UpdateProduct updateProductForm = new CRUDPages.UpdateProduct(selectedProduct, productManager))
                        {
                            if (updateProductForm.ShowDialog() == DialogResult.OK)
                            {
                                LoadIntoGrid();
                                LoadIntoGridSkincare();
                                LoadIntoGridMakeup();
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Could not retrieve the selected product details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a product to edit.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void UpdatePaginationControls(int currentPage, int totalItemCount, int pageSize, Button btnPrevious, Button btnNext, Label lblPageNumber)
        {
            int totalPages = (int)Math.Ceiling((double)totalItemCount / pageSize);

            btnPrevious.Enabled = currentPage > 1;
            btnNext.Enabled = currentPage < totalPages;

            lblPageNumber.Text = $"Page {currentPage} of {totalPages}";
        }


        private void btnNext_Click(object sender, EventArgs e)
        {
            currentPageProducts++;
            LoadIntoGrid();
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (currentPageProducts > 1)
            {
                currentPageProducts--;
                LoadIntoGrid();
            }
        }

        private void btnPreviousSkincare_Click(object sender, EventArgs e)
        {
            if (currentPageSkincare > 1)
            {
                currentPageSkincare--;
                LoadIntoGridSkincare();
            }
        }

        private void btnNextSkincare_Click(object sender, EventArgs e)
        {
            currentPageSkincare++;
            LoadIntoGridSkincare();
        }

        private void btnNextMakeup_Click(object sender, EventArgs e)
        {
            currentPageMakeup++;
            LoadIntoGridMakeup();
        }

        private void btnPreviousMakeup_Click(object sender, EventArgs e)
        {
            if (currentPageMakeup > 1)
            {
                currentPageMakeup--;
                LoadIntoGridMakeup();
            }
        }
        private void PopulateCategoryList()
        {
            try
            {
                List<Category> categories = categoryManager.GetAllCategories();
         
                checkedListBoxCategory.Items.Clear();

                foreach (var category in categories)
                {
                    checkedListBoxCategory.Items.Add(category.Name);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading categories: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void checkedListBoxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            List<string> selectedCategories = checkedListBoxCategory.CheckedItems.Cast<string>().ToList();

            if (selectedCategories.Any())
            {
                try
                {
                    List<Product> allProducts = productManager.GetAllProducts();

                    List<Product> filteredProducts = allProducts
                        .Where(product => selectedCategories.Contains(product.Category.Name))
                        .ToList();

                    BindCategoriesToGrid(filteredProducts);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while filtering products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                LoadIntoGrid();
            }
        }
      
       

        private void cbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string selectedSortOption = cbSort.SelectedItem.ToString();

                List<Product> sortedProducts;

                switch (selectedSortOption)
                {
                    case "ID asc":
                        sortedProducts = productManager.GetAllProducts().OrderBy(p => p.Id).ToList();
                        break;
                    case "ID desc":
                        sortedProducts = productManager.GetAllProducts().OrderByDescending(p => p.Id).ToList();
                        break;
                    case "Name asc":
                        sortedProducts = productManager.GetAllProducts().OrderBy(p => p.Name).ToList();
                        break;
                    case "Name desc":
                        sortedProducts = productManager.GetAllProducts().OrderByDescending(p => p.Name).ToList();
                        break;
                    case "Price asc":
                        sortedProducts = productManager.GetAllProducts().OrderBy(p => p.Price).ToList();
                        break;
                    case "Price desc":
                        sortedProducts = productManager.GetAllProducts().OrderByDescending(p => p.Price).ToList();
                        break;
                    case "Category ID asc":
                        sortedProducts = productManager.GetAllProducts().OrderBy(p => p.Category?.Id).ToList();
                        break;
                    case "Category ID desc":
                        sortedProducts = productManager.GetAllProducts().OrderByDescending(p => p.Category?.Id).ToList();
                        break;
                    case "Quantity asc":
                        sortedProducts = productManager.GetAllProducts().OrderBy(p => p.Quantity).ToList();
                        break;
                    case "Quantity desc":
                        sortedProducts = productManager.GetAllProducts().OrderByDescending(p => p.Quantity).ToList();
                        break;
                    default:
                        MessageBox.Show("Invalid sorting option selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                }

                BindCategoriesToGrid(sortedProducts);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while sorting products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
