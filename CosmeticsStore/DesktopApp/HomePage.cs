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
    public partial class HomePage : Form
    {
        public HomePage()
        {
            InitializeComponent();
        }
        public void AddControls(ProductPage f)
        {
            panelCentral.Controls.Clear();
            f.Dock= DockStyle.Fill; 
            f.TopLevel = false;
            panelCentral.Controls.Add(f);
            f.Show();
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
    }
}
