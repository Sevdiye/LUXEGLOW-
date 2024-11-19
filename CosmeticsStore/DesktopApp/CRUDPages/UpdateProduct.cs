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
        private byte[] productImage;
        public UpdateProduct(ProductManager productManager, CategoryManager categoryManager)
        {
            InitializeComponent();
            InitializeComponent();
            //PopulateComboBoxes();
            this.productManager = productManager;
            this.categoryManager = categoryManager;
            PopulateProductDropdown();
        }
        private void PopulateProductDropdown()
        {
            try
            {
                List<Entity.Product> products = productManager.GetAllProducts();

                cbbUpdate.Items.Clear();

                foreach (var product in products)
                {
                    cbbUpdate.Items.Add(new
                    {
                        Text = $"{product.Id} - {product.Name}",
                        Value = product.Id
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
        private void PopulateCategoryComboBox(string categoryType)
        {
            List<Category> categories = categoryManager.GetAllCategories();
            var filteredCategories = categories.Where(c => c.Type == categoryType).ToList();

            cbbCategory.DataSource = filteredCategories;
            cbbCategory.DisplayMember = "Name";
            cbbCategory.ValueMember = "Id";
        }
        private void ClearForm()
        {
            cbbUpdate.SelectedIndex = -1;
            txtPrice.Clear();
            txtDescription.Clear();
            cbbCategory.SelectedIndex = -1;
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
            cbbCategory.SelectedItem = selectedProduct.Category;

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
                    // Display the selected image in the PictureBox
                    pictureBox1.Image = Image.FromFile(openFileDialog.FileName);

                    // Convert the image to a byte array for saving
                    using (MemoryStream ms = new MemoryStream())
                    {
                        pictureBox1.Image.Save(ms, pictureBox1.Image.RawFormat);
                        productImage = ms.ToArray();
                    }
                }
            }
        }
        private void LoadProductDetails(Product product)
        {
            txtProductName.Text = product.Name;
            txtPrice.Text = product.Price.ToString();
            txtDescription.Text = product.Description;
            numericUpDownQuantity.Value = product.Quantity;
            cbbCategory.SelectedItem = product.Category;

            // Display the image in PictureBox, if applicable
            if (!string.IsNullOrEmpty(product.Picture))
            {
                try
                {
                    pictureBox1.Image = Image.FromFile(product.Picture); // Load from file path
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading image: {ex.Message}", "Image Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                pictureBox1.Image = null; // Clear the picture box if no image is available
            }

            // Check if the product is of type Makeup and load specific details
            if (product is Makeup makeupProduct)
            {
                txtColor.Text = makeupProduct.Color;
                comboBoxFinishType.SelectedItem = makeupProduct.FinishType;
                comboBoxCoverage.SelectedItem = makeupProduct.Coverage;
            }
            // Check if the product is of type Skincare and load specific details
            else if (product is Skincare skincareProduct)
            {
                comboBoxSkinType.SelectedItem = skincareProduct.SkinType;
                txtHowToUse.Text = skincareProduct.HowToUse;
            }

        }
    }
}
