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

            LoadReviews();
            CheckAllStars();
            PopulateStarCheckBox();
        }

        private void LoadReviews()
        {
            try
            {
                List<Review> reviews = reviewManager.GetAllReviews();

                dataGridViewReviews.DataSource = reviews.Select(r => new
                {
                    r.Id,
                    UserId = r.User.Id,                // User ID
                    ProductId = r.Product.Id,          // Product ID
                    r.Description,                     // Review Description
                    r.Stars                            // Stars
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading reviews: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CheckAllStars()
        {
           
            for (int i = 0; i < checkedListBoxStars.Items.Count; i++)
            {
                checkedListBoxStars.SetItemChecked(i, true);
            }
        }
        private void PopulateStarCheckBox()
        {
            for (int i = 1; i <= 5; i++)
            {
                checkedListBoxStars.Items.Add(i);
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewReviews.SelectedRows.Count > 0)
                {
                    int reviewId = (int)dataGridViewReviews.SelectedRows[0].Cells["Id"].Value;

                    var result = MessageBox.Show("Are you sure you want to delete this review?", "Delete Review", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        reviewManager.DeleteReview(reviewId);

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

        private void checkedListBoxStars_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                List<int> selectedStars = checkedListBoxStars.CheckedItems.Cast<int>().ToList();

                if (!selectedStars.Any())
                {
                    dataGridViewReviews.DataSource = null;
                    return;
                }

                List<Review> reviews = reviewManager.GetAllReviews();

                reviews = reviews.Where(r => selectedStars.Contains(r.Stars)).ToList();

                BindReviewsToGrid(reviews);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while filtering reviews: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                List<Review> reviews = reviewManager.GetAllReviews();

                switch (cbSort.SelectedItem.ToString())
                {
                    case "ID asc":
                        reviews = reviews.OrderBy(r => r.Id).ToList();
                        break;
                    case "ID desc":
                        reviews = reviews.OrderByDescending(r => r.Id).ToList();
                        break;
                    case "User ID asc":
                        reviews = reviews.OrderBy(r => r.User.Id).ToList();
                        break;
                    case "User ID desc":
                        reviews = reviews.OrderByDescending(r => r.User.Id).ToList();
                        break;
                    case "Product ID asc":
                        reviews = reviews.OrderBy(r => r.Product.Id).ToList();
                        break;
                    case "Product ID desc":
                        reviews = reviews.OrderByDescending(r => r.Product.Id).ToList();
                        break;
                    case "Description asc":
                        reviews = reviews.OrderBy(r => r.Description).ToList();
                        break;
                    case "Description desc":
                        reviews = reviews.OrderByDescending(r => r.Description).ToList();
                        break;
                    case "Stars asc":
                        reviews = reviews.OrderBy(r => r.Stars).ToList();
                        break;
                    case "Stars desc":
                        reviews = reviews.OrderByDescending(r => r.Stars).ToList();
                        break;
                    default:
                        reviews = reviews.OrderBy(r => r.Id).ToList();
                        break;
                }

                dataGridViewReviews.DataSource = reviews.Select(r => new
                {
                    r.Id,
                    UserId = r.User.Id,
                    ProductId = r.Product.Id,
                    r.Description,
                    r.Stars
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while sorting reviews: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BindReviewsToGrid(List<Review> reviews)
        {
            dataGridViewReviews.DataSource = reviews.Select(r => new
            {
                r.Id,
                UserId = r.User.Id,
                ProductId = r.Product.Id,
                r.Description,
                r.Stars
            }).ToList();
        }
        private void SearchReview(string searchTerm)
        {
            try
            {
                List<Review> reviews = reviewManager.GetAllReviews();

                reviews = reviews.Where(r =>
                    r.User.Id.ToString().Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    r.Product.Id.ToString().Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    r.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    r.Stars.ToString().Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                ).ToList();

                BindReviewsToGrid(reviews);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while searching reviews: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                SearchReview(searchTerm);
            }
            else
            {
                LoadReviews();
            }
        }
    }
}
