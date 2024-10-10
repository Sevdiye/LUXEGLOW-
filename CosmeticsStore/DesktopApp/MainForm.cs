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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        public void AddControls(ProductPage f)
        {
            panelCentral.Controls.Clear();
            f.Dock = DockStyle.Fill;
            f.TopLevel = false;
            panelCentral.Controls.Add(f);
            f.Show();
        }
        public void AddControls(CategoryPage c)
        {
            panelCentral.Controls.Clear();
            c.Dock = DockStyle.Fill;
            c.TopLevel = false;
            panelCentral.Controls.Add(c);
            c.Show();
        }
        public void AddControls(MainForm h)
        {

            h.Dock = DockStyle.Fill;
            h.TopLevel = false;

            h.Show();
        }
        private void HomePage_Load(object sender, EventArgs e)
        {

        }

        private void btnCloseApp_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnProductPage_Click(object sender, EventArgs e)
        {
            AddControls(new ProductPage());
        }

        private void btnCategoryPage_Click(object sender, EventArgs e)
        {
            AddControls(new CategoryPage());
        }

        private void btnHomePage_Click(object sender, EventArgs e)
        {


        }

        private void btnUserPage_Click(object sender, EventArgs e)
        {

        }

        private void btnOrderPage_Click(object sender, EventArgs e)
        {

        }
    }
}
