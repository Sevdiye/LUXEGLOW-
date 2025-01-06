using DataAcceessLayer;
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
using Manager.EmailStrategy;

namespace DesktopApp
{
    public partial class OrderPage : Form
    {
        private OrderManager orderManager;
        private UserManager userManager; 
        private IEmailStrategy emailStrategy;

        public OrderPage()
        {
            InitializeComponent();
            this.orderManager = new OrderManager(new OrderDAO());
            this.userManager = new UserManager(new UserDAO()); 
            this.emailStrategy = new OrderStatusUpdateStrategy();  
            LoadOrdersIntoGrid();
        }

        private void LoadOrdersIntoGrid()
        {
            try
            {
                List<Entity.Order> orders = orderManager.GetAllOrders();

                // Filter out orders with status "Cart"
                var filteredOrders = orders.Where(o => o.Status != OrderStatus.Cart).ToList();

                if (filteredOrders != null && filteredOrders.Count > 0)
                {
                    dataGridViewOrders.DataSource = filteredOrders;
                }
                else
                {
                    MessageBox.Show("No orders found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading orders: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
           if (dataGridViewOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an order to update its status.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int orderId = (int)dataGridViewOrders.SelectedRows[0].Cells["Id"].Value;
            Order selectedOrder = orderManager.GetOrderById(orderId);

            if (selectedOrder != null && selectedOrder.Status != OrderStatus.Delivered && selectedOrder.Status != OrderStatus.Cancelled)
            {
                DialogResult dialogResult = MessageBox.Show($"Are you sure you want to update the status of order #{orderId}?",
                    "Confirm Status Update", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (dialogResult == DialogResult.Yes)
                {
                    OrderStatus newStatus = selectedOrder.Status switch
                    {
                        OrderStatus.Pending => OrderStatus.Processing,
                        OrderStatus.Processing => OrderStatus.Shipped,
                        OrderStatus.Shipped => OrderStatus.Delivered,
                        _ => selectedOrder.Status
                    };

                    orderManager.UpdateOrderStatus(orderId, newStatus);

                    string userEmail = userManager.GetEmailByOrderId(orderId);

                    if (!string.IsNullOrEmpty(userEmail))
                    {
                        emailStrategy.SendEmail(userEmail, $"Order #{orderId} Status Update", $"Your order status has been updated to {newStatus}");
                        MessageBox.Show($"Order #{orderId} status updated to {newStatus}. Email has been sent to {userEmail}.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show($"No user found for order #{orderId}. Email not sent.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    LoadOrdersIntoGrid();
                }
            }
            else
            {
                MessageBox.Show("No further updates are allowed!",
                    "Invalid Status", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {

        }
    }
}
