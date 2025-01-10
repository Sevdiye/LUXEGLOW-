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
            dataGridViewOrders.CellFormatting += dataGridViewOrders_CellFormatting;
            PopulateOrderStatusCheckBox();
            InitializeSorting();
        }
        private void InitializeSorting()
        {
            cbSort.SelectedIndex = 0;
        }
        private void PopulateOrderStatusCheckBox()
        {
            if (checkedListBoxOrderStatus.Items.Count == 0)
            {
                foreach (var status in Enum.GetValues(typeof(OrderStatus)))
                {
                    if (!status.ToString().Equals("Cart", StringComparison.OrdinalIgnoreCase))
                    {
                        checkedListBoxOrderStatus.Items.Add(status.ToString(), true);
                    }
                }
            }
        }
        private void LoadOrdersIntoGrid()
        {
            try
            {
                List<Entity.Order> orders = orderManager.GetAllOrders();

                var filteredOrders = orders.Where(o => o.Status != OrderStatus.Cart).ToList();

                BindOrdersToGrid(filteredOrders);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading orders: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindOrdersToGrid(List<Order> orders)
        {
            var filteredOrders = orders.Select(o => new
            {
                o.Id,
                UserId = o.User.Id,
                o.OrderDate,
                o.TotalAmount,
                o.Address,
                o.Status 
            }).ToList();

            dataGridViewOrders.DataSource = filteredOrders;

            dataGridViewOrders.Columns["Id"].HeaderText = "Order ID";
            dataGridViewOrders.Columns["UserId"].HeaderText = "User ID";
            dataGridViewOrders.Columns["OrderDate"].HeaderText = "Order Date";
            dataGridViewOrders.Columns["TotalAmount"].HeaderText = "Total Price (€)";
            dataGridViewOrders.Columns["Address"].HeaderText = "Address";
            dataGridViewOrders.Columns["Status"].HeaderText = "Order Status"; 
        }
        private void dataGridViewOrders_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridViewOrders.Columns[e.ColumnIndex].Name == "OrderDate" && e.Value is DateTime date)
            {
                e.Value = date.ToString("dd-MM-yyyy");
                e.FormattingApplied = true;
            }
            else if (dataGridViewOrders.Columns[e.ColumnIndex].Name == "TotalAmount" && e.Value is decimal amount)
            {
                e.Value = $"{amount} €";
                e.FormattingApplied = true;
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

                    // Fetching the user's email
                    string userEmail = userManager.GetEmailByOrderId(orderId);

                    if (!string.IsNullOrEmpty(userEmail))
                    {
                        // Create a user entity object for the email context
                        UserEntity user = userManager.GetUserByEmail(userEmail);

                        // Send the status update email using the correct strategy
                        emailStrategy.SendEmail(user, selectedOrder); // Send the email using the strategy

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
                MessageBox.Show("No further updates are allowed!", "Invalid Status", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void checkedListBoxOrderStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                List<Order> allOrders = orderManager.GetAllOrders();

                List<string> selectedStatuses = checkedListBoxOrderStatus.CheckedItems.Cast<string>().ToList();

                if (selectedStatuses.Count > 0)
                {
                    var filteredOrders = allOrders
                        .Where(order => selectedStatuses.Contains(order.Status.ToString()))
                        .ToList();

                    BindOrdersToGrid(filteredOrders);
                }
                else
                {
                    BindOrdersToGrid(new List<Order>());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while filtering orders: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ApplySorting(List<Order> ordersToSort)
        {
            try
            {
                if (cbSort.SelectedItem == null)
                {
                    MessageBox.Show("Please select a sorting option.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                switch (cbSort.SelectedItem.ToString())
                {
                    case "ID asc":
                        ordersToSort = ordersToSort.OrderBy(o => o.Id).ToList();
                        break;
                    case "ID desc":
                        ordersToSort = ordersToSort.OrderByDescending(o => o.Id).ToList();
                        break;
                    case "User ID asc":
                        ordersToSort = ordersToSort.OrderBy(o => o.User.Id).ToList();
                        break;
                    case "User ID desc":
                        ordersToSort = ordersToSort.OrderByDescending(o => o.User.Id).ToList();
                        break;
                    case "Order Date asc":
                        ordersToSort = ordersToSort.OrderBy(o => o.OrderDate).ToList();
                        break;
                    case "Order Date desc":
                        ordersToSort = ordersToSort.OrderByDescending(o => o.OrderDate).ToList();
                        break;
                    case "Total Price asc":
                        ordersToSort = ordersToSort.OrderBy(o => o.TotalAmount).ToList();
                        break;
                    case "Total Price desc":
                        ordersToSort = ordersToSort.OrderByDescending(o => o.TotalAmount).ToList();
                        break;
                    case "Address asc":
                        ordersToSort = ordersToSort.OrderBy(o => o.Address).ToList();
                        break;
                    case "Address desc":
                        ordersToSort = ordersToSort.OrderByDescending(o => o.Address).ToList();
                        break;
                    default:
                        MessageBox.Show("Invalid sorting option selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                }

                BindOrdersToGrid(ordersToSort);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while sorting orders: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string searchText = txtSearch.Text.Trim().ToLower();

                if (string.IsNullOrWhiteSpace(searchText))
                {
                    LoadOrdersIntoGrid();
                    return;
                }

                List<Order> allOrders = orderManager.GetAllOrders();

                var filteredOrders = allOrders.Where(o =>
                    o.Id.ToString().Contains(searchText) || 
                    o.User.Id.ToString().Contains(searchText) ||
                    o.Address.ToLower().Contains(searchText) || 
                    o.TotalAmount.ToString().Contains(searchText) ||
                    o.Status.ToString().ToLower().Contains(searchText) 
                ).ToList();

                BindOrdersToGrid(filteredOrders);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while searching for orders: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSort.SelectedItem == null)
            {
                cbSort.SelectedIndex = 0;
            } 

            List<Order> allOrders = orderManager.GetAllOrders();

            List<string> selectedStatuses = checkedListBoxOrderStatus.CheckedItems.Cast<string>().ToList();
            if (selectedStatuses.Count > 0)
            {
                allOrders = allOrders.Where(order => selectedStatuses.Contains(order.Status.ToString())).ToList();
            }
            ApplySorting(allOrders);
        }
    }
}
