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
            //LoadIntoGrid();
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

            }
            else
            {
                MessageBox.Show("No products found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void dataGridViewProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
