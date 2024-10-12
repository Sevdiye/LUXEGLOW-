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
    public partial class AddProduct : Form
    {
        private ProductManager productManager;
        public AddProduct(ProductManager productManager)
        {
            InitializeComponent();
            PopulateComboBoxes();
            this.productManager = productManager;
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


        private void PopulateComboBoxes()
        {

            comboBoxCoverage.DataSource = Enum.GetValues(typeof(Coverage));
            comboBoxFinishType.DataSource = Enum.GetValues(typeof(FinishType));
            comboBoxSkinType.DataSource = Enum.GetValues(typeof(SkinType));
        }

        private void btnClosePage_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddNewProduct_Click(object sender, EventArgs e)
        {

        }

        private void radioButtonMakeup_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonMakeup.Checked)
            {
                ShowMakeupControls();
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

    }
}
