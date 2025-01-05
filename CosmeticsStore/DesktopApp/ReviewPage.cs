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

namespace DesktopApp
{
    public partial class ReviewPage : Form
    {
        private ReviewManager reviewManager;

        public ReviewPage()
        {
            InitializeComponent();
            this.reviewManager = new ReviewManager(new ReviewDAO());

            // Call the method to load reviews when the form loads
            LoadReviews();
        }

        private void LoadReviews()
        {
            try
            {
                // Get all reviews from the ReviewManager
                List<Review> reviews = reviewManager.GetAllReviews();

                // Bind the reviews list to the DataGridView
                dataGridViewReviews.DataSource = reviews.Select(r => new
                {
                    r.Id,
                    UserName = r.User.FirstName + " " + r.User.LastName,
                    ProductName = r.Product.Name,
                    r.Description,
                    r.Stars
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading reviews: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if a row is selected
                if (dataGridViewReviews.SelectedRows.Count > 0)
                {
                    // Get the review Id of the selected row
                    int reviewId = (int)dataGridViewReviews.SelectedRows[0].Cells["Id"].Value;

                    // Confirm the deletion with the user
                    var result = MessageBox.Show("Are you sure you want to delete this review?", "Delete Review", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        // Delete the review using the ReviewManager
                        reviewManager.DeleteReview(reviewId);

                        // Reload the reviews to reflect the deletion
                        LoadReviews();
                        MessageBox.Show("Review deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Please select a review to delete.", "No Review Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while deleting the review: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
