using Entity;
using Manager;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesktopApp.CRUDPages
{
    public partial class UpdateProduct : Form
    {
        private Product selectedProduct;

        private ProductManager productManager;
        private CategoryManager categoryManager;
        // private string productImagePath;
        private byte[] productImageBytes;
        public UpdateProduct(Product product, ProductManager productManager)
        {
            InitializeComponent();
            this.productManager = productManager;
            this.selectedProduct = product; // Store the selected product

            // Initialize ComboBoxes
            comboBoxSkinType.DataSource = Enum.GetValues(typeof(SkinType));
            comboBoxFinishType.DataSource = Enum.GetValues(typeof(FinishType));
            comboBoxCoverage.DataSource = Enum.GetValues(typeof(Coverage));

            LoadProductDetails();
        }
        //private void PopulateProductsIntoComboBox()
        //{
        //    try
        //    {
        //        var products = productManager.GetAllProducts();

        //        if (products == null || !products.Any())
        //        {
        //            MessageBox.Show("No products available.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //            return;
        //        }

        //        cbbUpdate.DataSource = products.Select(p => new
        //        {
        //            Text = $"{p.Id} - {p.Name}",
        //            Value = p.Id
        //        }).ToList();

        //        cbbUpdate.DisplayMember = "Text";
        //        cbbUpdate.ValueMember = "Value";
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("An error occurred while loading products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}
        private void LoadProductDetails()
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("No product details available.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            txtProductName.Text = selectedProduct.Name;
            txtPrice.Text = selectedProduct.Price.ToString();
            txtDescription.Text = selectedProduct.Description;
            numericUpDownQuantity.Value = selectedProduct.Quantity;

            // Polymorphism for Makeup or Skincare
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

            // Load image if available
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
                pictureBox1.Image = null;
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
                    // Display selected image in PictureBox
                    pictureBox1.Image = Image.FromFile(openFileDialog.FileName);

                    // Convert the image to byte[]
                    using (MemoryStream ms = new MemoryStream())
                    {
                        Image.FromFile(openFileDialog.FileName).Save(ms, ImageFormat.Png);
                        productImageBytes = ms.ToArray();
                    }
                }
            }
        }

        private void LoadProductDetails(Product product)
        {
            //ClearForm();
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtProductName.Text) || string.IsNullOrEmpty(txtPrice.Text) || string.IsNullOrEmpty(txtDescription.Text))
                {
                    MessageBox.Show("Please fill in all the required fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                decimal price;
                if (!decimal.TryParse(txtPrice.Text, out price))
                {
                    MessageBox.Show("Invalid price format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int quantity = (int)numericUpDownQuantity.Value;

                Product updatedProduct;

                // Depending on the type of product (Makeup or Skincare)
                if (selectedProduct is Makeup makeupProduct)
                {
                    updatedProduct = new Makeup(
                        makeupProduct.Id,
                        txtProductName.Text,
                        price,
                        txtDescription.Text,
                        makeupProduct.Category,  // Keep the existing Category (no changes)
                        quantity,
                        "Makeup",
                        txtColor.Text,
                        (FinishType)comboBoxFinishType.SelectedItem,
                        (Coverage)comboBoxCoverage.SelectedItem,
                        productImageBytes
                     );

                }
                else if (selectedProduct is Skincare skincareProduct)
                {
                    updatedProduct = new Skincare(
             skincareProduct.Id,
             txtProductName.Text,
             price,
             txtDescription.Text,
             skincareProduct.Category,  // Keep the existing Category (no changes)
             quantity,
             "Skincare",
             (SkinType)comboBoxSkinType.SelectedItem,
             txtHowToUse.Text,
             productImageBytes
         );
                }
                else
                {
                    MessageBox.Show("Unknown product type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Add Debugging: Ensure this line is being called
                MessageBox.Show("Saving product...");

                // Update the product
                productManager.UpdateProduct(updatedProduct);

                // Add Debugging: Check if this line is reached
                MessageBox.Show("Product updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Add Debugging: Check where the exception is occurring
                MessageBox.Show($"An error occurred while saving the product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateProduct_Load(object sender, EventArgs e)
        {

        }
    }
}
