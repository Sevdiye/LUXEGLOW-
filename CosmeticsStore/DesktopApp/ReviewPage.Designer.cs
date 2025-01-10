namespace DesktopApp
{
    partial class ReviewPage
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            pictureBox2 = new PictureBox();
            label1 = new Label();
            dataGridViewReviews = new DataGridView();
            label2 = new Label();
            btnDelete = new Button();
            cbSort = new ComboBox();
            label4 = new Label();
            checkedListBoxStars = new CheckedListBox();
            btnSearch = new Button();
            txtSearch = new TextBox();
            label5 = new Label();
            panel2 = new Panel();
            label7 = new Label();
            label8 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewReviews).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkGray;
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1733, 128);
            panel1.TabIndex = 5;
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(15, 38);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(145, 62);
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(247, 38);
            label1.Name = "label1";
            label1.Size = new Size(165, 57);
            label1.TabIndex = 0;
            label1.Text = "Review";
            // 
            // dataGridViewReviews
            // 
            dataGridViewReviews.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewReviews.Location = new Point(46, 314);
            dataGridViewReviews.Name = "dataGridViewReviews";
            dataGridViewReviews.RowHeadersWidth = 51;
            dataGridViewReviews.Size = new Size(962, 649);
            dataGridViewReviews.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(46, 265);
            label2.Name = "label2";
            label2.Size = new Size(127, 32);
            label2.TabIndex = 8;
            label2.Text = "All reviews";
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.PaleVioletRed;
            btnDelete.Font = new Font("Segoe UI", 14F);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(63, 162);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(146, 54);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // cbSort
            // 
            cbSort.FormattingEnabled = true;
            cbSort.Items.AddRange(new object[] { "ID asc", "ID desc,", "User ID asc", "User desc", "Product ID asc", "Product ID desc", "Description asc", "Description desc", "Stars asc", "Stars desc" });
            cbSort.Location = new Point(144, 24);
            cbSort.Name = "cbSort";
            cbSort.Size = new Size(169, 28);
            cbSort.TabIndex = 10;
            cbSort.SelectedIndexChanged += cbSort_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(17, 87);
            label4.Name = "label4";
            label4.Size = new Size(58, 28);
            label4.TabIndex = 12;
            label4.Text = "Stars:";
            // 
            // checkedListBoxStars
            // 
            checkedListBoxStars.FormattingEnabled = true;
            checkedListBoxStars.Location = new Point(17, 129);
            checkedListBoxStars.Name = "checkedListBoxStars";
            checkedListBoxStars.Size = new Size(296, 180);
            checkedListBoxStars.TabIndex = 13;
            checkedListBoxStars.SelectedIndexChanged += checkedListBoxStars_SelectedIndexChanged;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.ControlDarkDark;
            btnSearch.Font = new Font("Segoe UI", 10F);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(1479, 183);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(105, 43);
            btnSearch.TabIndex = 18;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(1073, 199);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(351, 27);
            txtSearch.TabIndex = 17;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(1073, 158);
            label5.Name = "label5";
            label5.Size = new Size(70, 28);
            label5.TabIndex = 16;
            label5.Text = "Search";
            // 
            // panel2
            // 
            panel2.BackColor = Color.WhiteSmoke;
            panel2.Controls.Add(label7);
            panel2.Controls.Add(checkedListBoxStars);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(cbSort);
            panel2.Location = new Point(1073, 314);
            panel2.Name = "panel2";
            panel2.Size = new Size(351, 337);
            panel2.TabIndex = 30;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F);
            label7.Location = new Point(17, 24);
            label7.Name = "label7";
            label7.Size = new Size(85, 28);
            label7.TabIndex = 19;
            label7.Text = "Sort by: ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 8F);
            label8.Location = new Point(29, 228);
            label8.Name = "label8";
            label8.Size = new Size(230, 19);
            label8.TabIndex = 31;
            label8.Text = "Select the review you want to delete";
            // 
            // ReviewPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(1697, 1002);
            Controls.Add(label8);
            Controls.Add(panel2);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnDelete);
            Controls.Add(label5);
            Controls.Add(label2);
            Controls.Add(dataGridViewReviews);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ReviewPage";
            Text = "ReviewPage";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewReviews).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox2;
        private Label label1;
        private DataGridView dataGridViewReviews;
        private Label label2;
        private Button btnDelete;
        private ComboBox cbSort;
        private Label label4;
        private CheckedListBox checkedListBoxStars;
        private Button btnSearch;
        private TextBox txtSearch;
        private Label label5;
        private Panel panel2;
        private Label label7;
        private Label label8;
    }
}