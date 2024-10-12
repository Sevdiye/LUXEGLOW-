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

        public ProductPage()
        {
            InitializeComponent();
            this.productManager = new ProductManager();
        }

        private void btnAddNewProduct_Click(object sender, EventArgs e)
        {
            CRUDPages.AddProduct addCategoryForm = new CRUDPages.AddProduct(productManager);
            addCategoryForm.ShowDialog();
        }
    }
}
