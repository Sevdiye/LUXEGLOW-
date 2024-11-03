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
        public UpdateProduct(ProductManager productManager, CategoryManager categoryManager)
        {
            InitializeComponent();
            InitializeComponent();
            PopulateComboBoxes();
            this.productManager = productManager;
            this.categoryManager = categoryManager;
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


            List<Category> filteredCategories = categories.Where(c => c.Type == categoryType).ToList();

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

        }
    }
}
