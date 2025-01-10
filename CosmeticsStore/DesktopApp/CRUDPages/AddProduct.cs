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
using System.Xml.Linq;

namespace DesktopApp.CRUDPages
{
    public partial class AddProduct : Form
    {
        private ProductManager productManager;
        private CategoryManager categoryManager;
        private byte[] productImageBytes;

        public AddProduct(ProductManager productManager, CategoryManager categoryManager)
        {
            InitializeComponent();
            PopulateComboBoxes();
            this.productManager = productManager;
            this.categoryManager = categoryManager;
            SetDefaultImage();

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
        private void SetDefaultImage()
        {
            string defaultImagePath = Path.Combine(Application.StartupPath, "wwwroot", "images", "noimageavailable.jpg");
            if (File.Exists(defaultImagePath))
            {
                productImageBytes = File.ReadAllBytes(defaultImagePath);
                pictureBox1.Image = Image.FromFile(defaultImagePath);
            }
            else
            {
                MessageBox.Show("Default image not found", "Default Image Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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


            List<Category> filteredCategories = categories.Where(c => c.Type == categoryType).ToList();

            cbbCategory.DataSource = filteredCategories;
            cbbCategory.DisplayMember = "Name";
            cbbCategory.ValueMember = "Id";
        }


        private void btnClosePage_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddNewProduct_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Please enter a valid price greater than 0.", "Invalid Price", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (price < 0)
            {
                MessageBox.Show("Price cannot be negative.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            price = Math.Round(price, 2);
            string name = txtNameProduct.Text;
            string description = txtDescription.Text;
            int quantity = (int)numericUpDownQuantity.Value;

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter the product name.", "Product Name Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(description))
            {
                MessageBox.Show("Please enter a description.", "Description Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (quantity < 0)
            {
                MessageBox.Show("Quantity cannot be negative.", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cbbCategory.SelectedItem == null)
            {
                MessageBox.Show("Please select a category.", "Category Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedCategory = (Category)cbbCategory.SelectedItem;

            if (productImageBytes == null || productImageBytes.Length == 0)
            {
                MessageBox.Show("Please upload a product image.", "Image Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (radioButtonMakeup.Checked)
            {
                string type = "Makeup";
                string color = txtColor.Text;
                FinishType finishType = (FinishType)comboBoxFinishType.SelectedItem;
                Coverage coverage = (Coverage)comboBoxCoverage.SelectedItem;

                if (string.IsNullOrEmpty(color))
                {
                    MessageBox.Show("Please enter a color.", "Color Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (finishType == null)
                {
                    MessageBox.Show("Please select a finish type.", "Finish Type Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (coverage == null)
                {
                    MessageBox.Show("Please select a coverage.", "Coverage Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var product = new Makeup(0, name, price, description, selectedCategory, quantity, type, color, finishType, coverage, productImageBytes);
                productManager.AddProduct(product);
            }
            else if (radioButtonSkincare.Checked)
            {
                string type = "Skincare";
                SkinType skinType = (SkinType)comboBoxSkinType.SelectedItem;
                string howToUse = txtHowToUse.Text;

                if (skinType == null)
                {
                    MessageBox.Show("Please select a skin type.", "Skin Type Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrEmpty(howToUse))
                {
                    MessageBox.Show("Please enter how to use instructions.", "How to Use Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var product = new Skincare(0, name, price, description, selectedCategory, quantity, type, skinType, howToUse, productImageBytes);
                productManager.AddProduct(product);
            }
            else
            {
                MessageBox.Show("Please select either Makeup or Skincare.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearForm();
        }
    
        private void ClearForm()
        {
            txtNameProduct.Clear();
            txtPrice.Clear();
            txtDescription.Clear();
            cbbCategory.SelectedIndex = -1;
            numericUpDownQuantity.Value = 0;
            txtColor.Clear();
            comboBoxCoverage.SelectedIndex = -1;
            comboBoxFinishType.SelectedIndex = -1;
            txtHowToUse.Clear();
            comboBoxSkinType.SelectedIndex = -1;
            radioButtonMakeup.Checked = false;
            radioButtonSkincare.Checked = false;
            HideMakeupControls();
            HideSkincareControls();
            SetDefaultImage();
        }
        private void radioButtonMakeup_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonMakeup.Checked)
            {
                ShowMakeupControls();
                PopulateCategoryComboBox("Makeup");
            }
            else
            {
                HideMakeupControls();
            }
        }
        private void radioButtonSkincare_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonSkincare.Checked)
            {
                ShowSkincareControls();
                PopulateCategoryComboBox("Skincare");
            }
            else
            {
                HideSkincareControls();
            }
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
    }
}
