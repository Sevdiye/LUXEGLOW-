using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Manager;
using Entity;
using System.Windows.Forms.DataVisualization.Charting;
using DataAcceessLayer;


namespace DesktopApp
{
    public partial class HomePage : Form
    {
          private AlgorithmManager _algorithmManager;
        public HomePage()
        {
            InitializeComponent();
            this._algorithmManager = new AlgorithmManager(new OrderDAO(), new ProductDAO());
          //  LoadMostSoldProductsChart();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
