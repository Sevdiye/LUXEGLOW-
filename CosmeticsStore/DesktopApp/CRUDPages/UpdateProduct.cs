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
        // private string productImagePath;
        private byte[] productImageBytes;
        public UpdateProduct(ProductManager productManager, CategoryManager categoryManager)
        {

            InitializeComponent();
            //PopulateComboBoxes();
            this.productManager = productManager;
            this.categoryManager = categoryManager;
            PopulateProductsIntoComboBox();
            cbbUpdate.SelectedIndexChanged += cbbUpdate_SelectedIndexChanged;
            comboBoxSkinType.DataSource = Enum.GetValues(typeof(SkinType));
            comboBoxFinishType.DataSource = Enum.GetValues(typeof(FinishType));
            comboBoxCoverage.DataSource = Enum.GetValues(typeof(Coverage));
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
            if (cbbUpdate.SelectedValue == null)
            {
                MessageBox.Show("Please select a product.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int selectedProductId = (int)cbbUpdate.SelectedValue;
            Product selectedProduct = productManager.GetProductById(selectedProductId);

            if (selectedProduct == null)
            {
                MessageBox.Show("Product not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtPrice.Text = selectedProduct.Price.ToString();
            txtDescription.Text = selectedProduct.Description;
            numericUpDownQuantity.Value = selectedProduct.Quantity;

            // Polymorphism: Handle specific product types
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

            // Image loading
            if (selectedProduct.Image != null && selectedProduct.Image.Length > 0)
            {
                try
                {
                    using (MemoryStream ms = new MemoryStream(selectedProduct.Image))
                    {
                        pictureBox1.Image = Image.FromStream(ms);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading image: {ex.Message}", "Image Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                pictureBox1.Image = null;  // In case the image is null or empty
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
                    pictureBox1.Image = Image.FromFile(openFileDialog.FileName);

                    productImageBytes = File.ReadAllBytes(openFileDialog.FileName);
                }
            }
        }
        
        private void LoadProductDetails(Product product)
        {
            ClearForm();

            // Now load the product details
            txtProductName.Text = product.Name;
            txtPrice.Text = product.Price.ToString();
            txtDescription.Text = product.Description;
            numericUpDownQuantity.Value = product.Quantity;

            // Set Image if exists
            if (product.Image != null && product.Image.Length > 0)
            {
                try
                {
                    using (var ms = new MemoryStream(product.Image))
                    {
                        pictureBox1.Image = Image.FromStream(ms);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading image: {ex.Message}", "Image Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            // Handle polymorphism (Makeup or Skincare)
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
            //HideMakeupControls();
            //HideSkincareControls();

            //// Load common product details
            //txtProductName.Text = product.Name;
            //txtPrice.Text = product.Price.ToString();
            //txtDescription.Text = product.Description;
            //numericUpDownQuantity.Value = product.Quantity;
            //string baseImagePath = @"D:\SEM 2\Individual Project\home-interior-design-application\CosmeticsStore\WebApp\wwwroot";
            //if (!string.IsNullOrEmpty(product.Picture))
            //{
            //    try
            //    {
            //        string fullPath = Path.Combine(baseImagePath, product.Picture.TrimStart('/'));

            //        if (File.Exists(fullPath))
            //        {
            //            pictureBox1.Image = Image.FromFile(fullPath);
            //        }
            //        else
            //        {
            //            MessageBox.Show($"Image file not found at path: {fullPath}", "Image Load Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //            pictureBox1.Image = null; 
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show($"Error loading image: {ex.Message}", "Image Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }
            //}
            //else
            //{
            //    pictureBox1.Image = null;
            //}

            //if (product is Makeup makeupProduct)
            //{
            //    ShowMakeupControls();
            //    txtColor.Text = makeupProduct.Color;
            //    comboBoxFinishType.SelectedItem = makeupProduct.FinishType;
            //    comboBoxCoverage.SelectedItem = makeupProduct.Coverage;
            //}
            //else if (product is Skincare skincareProduct)
            //{
            //    ShowSkincareControls();
            //    comboBoxSkinType.SelectedItem = skincareProduct.SkinType;
            //    txtHowToUse.Text = skincareProduct.HowToUse;
            //}

        }

        private void cbbUpdate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbUpdate.SelectedItem != null)
            {
                try
                {
                    var selectedValue = ((dynamic)cbbUpdate.SelectedItem).Value;

                    Product selectedProduct = productManager.GetProductById(selectedValue);

                    if (selectedProduct != null)
                    {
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
