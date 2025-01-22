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
        private ProductManager _productManager;
        private Chart chartTopProducts; 

        public HomePage()
        {
            InitializeComponent();
            this._algorithmManager = new AlgorithmManager(new OrderDAO(), new ProductDAO());
            this._productManager =new ProductManager(new ProductDAO()); 
            InitializeChart();  
            LoadTopProductsChart(); 
        }

        private void InitializeChart()
        {
            chartTopProducts = new Chart
            {
                Dock = DockStyle.Fill, 
                ChartAreas = { new ChartArea("ChartArea1") }  
            };

            var chartArea = chartTopProducts.ChartAreas[0];
            chartArea.AxisX.Title = "Products";
            chartArea.AxisY.Title = "Total quantity sold";
            chartArea.AxisX.Interval = 1; 
            chartArea.AxisY.Interval = 5; 

            this.Controls.Add(chartTopProducts);
        }

        private void LoadTopProductsChart()
        {
            try
            {
                List<Product> topProducts = _productManager.GetMostSoldProducts();  

                chartTopProducts.Series.Clear();
                chartTopProducts.Titles.Clear();
                chartTopProducts.Titles.Add("Top 8 Most Sold Products");
                chartTopProducts.Titles[0].Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold);

                var series = new Series("Top Products")
                {
                    ChartType = SeriesChartType.Bar,
                    BorderWidth = 1,
                    IsValueShownAsLabel = true,
                    Color = System.Drawing.Color.Teal,
                    LabelForeColor = System.Drawing.Color.White
                };

                foreach (var product in topProducts)
                {
                    int totalQuantitySold = (int)product.GetExtraData("TotalQuantitySold");  
                    series.Points.AddXY(product.Name, totalQuantitySold);  
                }

                chartTopProducts.Series.Add(series);

                chartTopProducts.Legends.Add(new Legend("Product Legend")
                {
                    Docking = Docking.Top,
                    Alignment = StringAlignment.Center
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading chart: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }
}
