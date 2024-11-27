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
    public partial class UpdateProduct : Form
    {
        private ProductManager productManager;
        private CategoryManager categoryManager;
        private string productImagePath;
        public UpdateProduct(ProductManager productManager, CategoryManager categoryManager)
        {

            InitializeComponent();
            //PopulateComboBoxes();
            this.productManager = productManager;
            this.categoryManager = categoryManager;
            PopulateProductsIntoComboBox();
            cbbUpdate.SelectedIndexChanged += cbbUpdate_SelectedIndexChanged;
            //FinishType finishType = (FinishType)comboBoxFinishType.SelectedItem;
            //Coverage coverage = (Coverage)comboBoxCoverage.SelectedItem;
            //SkinType skinType = (SkinType)comboBoxSkinType.SelectedItem;
        }
        private void PopulateProductsIntoComboBox()
        {
            try
            {
                var products = productManager.GetAllProducts();

                if (products == null || !products.Any())
                {
                    MessageBox.Show("No products available.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                cbbUpdate.DataSource = products.Select(p => new
                {
                    Text = $"{p.Id} - {p.Name}",
                    Value = p.Id
                }).ToList();

                cbbUpdate.DisplayMember = "Text";
                cbbUpdate.ValueMember = "Value";
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnClosePage_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void PopulateComboBoxes()
        {

            comboBoxCoverage.DataSource = Enum.GetValues(typeof(Coverage));
            comboBoxFinishType.DataSource = Enum.GetValues(typeof(FinishType));
            comboBoxSkinType.DataSource = Enum.GetValues(typeof(SkinType));
        }
       
        private void ClearForm()
        {
            cbbUpdate.SelectedIndex = -1;
            txtPrice.Clear();
            txtDescription.Clear();
         //   cbbCategory.SelectedIndex = -1;
            numericUpDownQuantity.Value = 0;
            txtColor.Clear();
            comboBoxCoverage.SelectedIndex = -1;
            comboBoxFinishType.SelectedIndex = -1;
            txtHowToUse.Clear();
            comboBoxSkinType.SelectedIndex = -1;

            HideMakeupControls();
            HideSkincareControls();
        }
        private void ShowMakeupControls()
        {
            lblColor.Visible = true;
            txtColor.Visible = true;
            lblFinishType.Visible = true;
            comboBoxFinishType.Visible = true;
            lblCoverage.Visible = true;
            comboBoxCoverage.Visible = true;
        }
        private void HideMakeupControls()
        {
            lblColor.Visible = false;
            txtColor.Visible = false;
            lblFinishType.Visible = false;
            comboBoxFinishType.Visible = false;
            lblCoverage.Visible = false;
            comboBoxCoverage.Visible = false;
        }
        private void ShowSkincareControls()
        {
            lblSkinType.Visible = true;
            comboBoxSkinType.Visible = true;
            lblHowToUse.Visible = true;
            txtHowToUse.Visible = true;

        }
        private void HideSkincareControls()
        {
            lblSkinType.Visible = false;
            comboBoxSkinType.Visible = false;
            lblHowToUse.Visible = false;
            txtHowToUse.Visible = false;

        }

        private void btnUpdateProduct_Click(object sender, EventArgs e)
        {

            int selectedProductId = (int)cbbUpdate.SelectedValue;
            Product selectedProduct = productManager.GetProductById(selectedProductId);

            // Populate common fields first
            txtPrice.Text = selectedProduct.Price.ToString();
            txtDescription.Text = selectedProduct.Description;
            numericUpDownQuantity.Value = selectedProduct.Quantity;
          //  cbbCategory.SelectedItem = selectedProduct.Category;

            // Now handle specific fields for Makeup or Skincare via polymorphism
            if (selectedProduct is Makeup makeupProduct)
            {
                ShowMakeupControls();
                txtColor.Text = makeupProduct.Color;
                comboBoxFinishType.SelectedItem = makeupProduct.FinishType;
                comboBoxCoverage.SelectedItem = makeupProduct.Coverage;
            }
            else if (selectedProduct is Skincare skincareProduct)
            {
                ShowSkincareControls();
                comboBoxSkinType.SelectedItem = skincareProduct.SkinType;
                txtHowToUse.Text = skincareProduct.HowToUse;
            }

            // If there's an image path, load and show the image in the picture box
            if (!string.IsNullOrEmpty(selectedProduct.Picture))
            {
                try
                {
                    pictureBox1.Image = Image.FromFile(selectedProduct.Picture); // Load from file path
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading image: {ex.Message}", "Image Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void numericUpDownQuantity_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnUploadPic_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {

                    string fileName = Path.GetFileName(openFileDialog.FileName);


                    string savePath = Path.Combine(Application.StartupPath, "wwwroot", "images", fileName);


                    string directoryPath = Path.GetDirectoryName(savePath);
                    if (!Directory.Exists(directoryPath))
                    {
                        Directory.CreateDirectory(directoryPath);
                    }


                    File.Copy(openFileDialog.FileName, savePath, overwrite: true);


                    pictureBox1.Image = Image.FromFile(savePath);


                    productImagePath = "/images/" + fileName;
                }
            }
        }
        private void LoadProductDetails(Product product)
        {
            HideMakeupControls();
            HideSkincareControls();

            // Load common product details
            txtProductName.Text = product.Name;
            txtPrice.Text = product.Price.ToString();
            txtDescription.Text = product.Description;
            numericUpDownQuantity.Value = product.Quantity;
            string baseImagePath = @"D:\SEM 2\Individual Project\home-interior-design-application\CosmeticsStore\WebApp\wwwroot";
            if (!string.IsNullOrEmpty(product.Picture))
            {
                try
                {
                    // Resolve the full path of the image
                    string fullPath = Path.Combine(baseImagePath, product.Picture.TrimStart('/'));

                    // Check if the file exists before attempting to load it
                    if (File.Exists(fullPath))
                    {
                        pictureBox1.Image = Image.FromFile(fullPath); // Load the image
                    }
                    else
                    {
                        MessageBox.Show($"Image file not found at path: {fullPath}", "Image Load Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        pictureBox1.Image = null; // Clear the image if not found
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading image: {ex.Message}", "Image Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                pictureBox1.Image = null; // Clear the image if no path is available
            }

            // Product-specific details
            if (product is Makeup makeupProduct)
            {
                ShowMakeupControls();
                txtColor.Text = makeupProduct.Color;
                comboBoxFinishType.SelectedItem = makeupProduct.FinishType;
                comboBoxCoverage.SelectedItem = makeupProduct.Coverage;
            }
            else if (product is Skincare skincareProduct)
            {
                ShowSkincareControls();
                comboBoxSkinType.SelectedItem = skincareProduct.SkinType;
                txtHowToUse.Text = skincareProduct.HowToUse;
            }

        }

        private void cbbUpdate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbUpdate.SelectedItem != null)
            {
                try
                {
                    // Get the selected product's ID
                    var selectedValue = ((dynamic)cbbUpdate.SelectedItem).Value;

                    // Retrieve the product details using the ProductManager
                    Product selectedProduct = productManager.GetProductById(selectedValue);

                    if (selectedProduct != null)
                    {
                        // Load the product details into the form
                        LoadProductDetails(selectedProduct);
                    }
                    else
                    {
                        MessageBox.Show("Selected product could not be found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
