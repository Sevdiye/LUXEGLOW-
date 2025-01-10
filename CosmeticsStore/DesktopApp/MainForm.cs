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
            AddControls(new HomePage());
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
        public void AddControls(HomePage h)
        {
            panelCentral.Controls.Clear();
            h.Dock = DockStyle.Fill;
            h.TopLevel = false;
            panelCentral.Controls.Add(h);
            h.Show();
        }
        public void AddControls(OrderPage o)
        {
            panelCentral.Controls.Clear();
            o.Dock = DockStyle.Fill;
            o.TopLevel = false;
            panelCentral.Controls.Add(o);
            o.Show();
        }
        public void AddControls(UsersPage u)
        {
            panelCentral.Controls.Clear();
            u.Dock = DockStyle.Fill;
            u.TopLevel = false;
            panelCentral.Controls.Add(u);
            u.Show();
        }
        public void AddControls(ReviewPage r)
        {
            panelCentral.Controls.Clear();
            r.Dock = DockStyle.Fill;
            r.TopLevel = false;
            panelCentral.Controls.Add(r);
            r.Show();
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

            AddControls(new HomePage());
        }

        private void btnUserPage_Click(object sender, EventArgs e)
        {
            AddControls(new UsersPage());
        }

        private void btnOrderPage_Click(object sender, EventArgs e)
        {
            AddControls(new OrderPage());
        }

        private void btnReviewPage_Click(object sender, EventArgs e)
        {
            AddControls(new ReviewPage());
        }
    }
}
