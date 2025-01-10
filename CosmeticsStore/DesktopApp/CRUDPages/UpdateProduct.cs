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
        private byte[] productImageBytes;
        public UpdateProduct(Product product, ProductManager productManager)
        {
            InitializeComponent();
            this.productManager = productManager;
            this.selectedProduct = product;

            comboBoxSkinType.DataSource = Enum.GetValues(typeof(SkinType));
            comboBoxFinishType.DataSource = Enum.GetValues(typeof(FinishType));
            comboBoxCoverage.DataSource = Enum.GetValues(typeof(Coverage));

            LoadProductDetails();
        }
        private void LoadProductDetails()
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("No product details available.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            txtNameProduct.Text = selectedProduct.Name;
            txtPrice.Text = selectedProduct.Price.ToString();
            txtDescription.Text = selectedProduct.Description;
            numericUpDownQuantity.Value = selectedProduct.Quantity;
            lblDisplayCategory.Text = selectedProduct.Category.Name;
            // polymorphism for Makeup or Skincare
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
        private void btnUploadPic_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {

                    pictureBox1.Image = Image.FromFile(openFileDialog.FileName);

                    using (MemoryStream ms = new MemoryStream())
                    {
                        Image.FromFile(openFileDialog.FileName).Save(ms, ImageFormat.Png);
                        productImageBytes = ms.ToArray();
                    }
                }
            }
        }

        private void LoadProductDetailsComboBox(Product product)
        {
            txtNameProduct.Text = product.Name;
            txtPrice.Text = product.Price.ToString();
            txtDescription.Text = product.Description;
            numericUpDownQuantity.Value = product.Quantity;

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
                    var selectedValue = ((dynamic)cbbUpdate.SelectedItem).Value;

                    Product selectedProduct = productManager.GetProductById(selectedValue);

                    if (selectedProduct != null)
                    {
                        LoadProductDetailsComboBox(selectedProduct);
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

        private void UpdateProduct_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNameProduct.Text) ||
                    string.IsNullOrWhiteSpace(txtPrice.Text) ||
                    string.IsNullOrWhiteSpace(txtDescription.Text))
                {
                    MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!decimal.TryParse(txtPrice.Text, out decimal price))
                {
                    MessageBox.Show("Invalid price format.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (price < 0)
                {
                    MessageBox.Show("Price cannot be negative.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                price = Math.Round(price, 2);
                Product updatedProduct;

                if (selectedProduct is Makeup makeupProduct)
                {
                    updatedProduct = new Makeup(
                        makeupProduct.Id,
                        txtNameProduct.Text,
                        price,
                        txtDescription.Text,
                        makeupProduct.Category,
                        (int)numericUpDownQuantity.Value,
                        "Makeup",
                        txtColor.Text,
                        (FinishType)comboBoxFinishType.SelectedItem,
                        (Coverage)comboBoxCoverage.SelectedItem,
                        productImageBytes ?? selectedProduct.Image
                    );
                }
                else if (selectedProduct is Skincare skincareProduct)
                {
                    updatedProduct = new Skincare(
                        skincareProduct.Id,
                        txtNameProduct.Text,
                        price,
                        txtDescription.Text,
                        skincareProduct.Category,
                        (int)numericUpDownQuantity.Value,
                        "Skincare",
                        (SkinType)comboBoxSkinType.SelectedItem,
                        txtHowToUse.Text,
                        productImageBytes ?? selectedProduct.Image
                    );
                }
                else
                {
                    MessageBox.Show("Unsupported product type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                productManager.UpdateProduct(updatedProduct);
                MessageBox.Show("Product updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUploadPic_Click_1(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {

                    pictureBox1.Image = Image.FromFile(openFileDialog.FileName);

                    using (MemoryStream ms = new MemoryStream())
                    {
                        Image.FromFile(openFileDialog.FileName).Save(ms, ImageFormat.Png);
                        productImageBytes = ms.ToArray();
                    }
                }
            }
        }

        private void btnClosePage_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
