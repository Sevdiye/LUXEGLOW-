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
        private Chart chartTopProducts; // Declare the chart control

        public HomePage()
        {
            InitializeComponent();
            this._algorithmManager = new AlgorithmManager(new OrderDAO(), new ProductDAO());
            InitializeChart();  // Initialize the chart
            LoadTopProductsChart();  // Load chart when the form is initialized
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
            chartArea.AxisY.Title = "Price";
            chartArea.AxisX.Interval = 1; 
            chartArea.AxisY.Interval = 5; 

            this.Controls.Add(chartTopProducts);
        }

        private void LoadTopProductsChart()
        {
            try
            {
                List<Product> topProducts = _algorithmManager.GetMostPurchasedProducts();  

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
                    series.Points.AddXY(product.Name, product.Price);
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
