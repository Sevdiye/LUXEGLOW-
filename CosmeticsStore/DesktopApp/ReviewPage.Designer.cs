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
            label3 = new Label();
            label4 = new Label();
            checkedListBoxStars = new CheckedListBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewReviews).BeginInit();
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
            dataGridViewReviews.Location = new Point(67, 226);
            dataGridViewReviews.Name = "dataGridViewReviews";
            dataGridViewReviews.RowHeadersWidth = 51;
            dataGridViewReviews.Size = new Size(962, 649);
            dataGridViewReviews.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(67, 171);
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
            btnDelete.Location = new Point(1111, 807);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(225, 68);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // cbSort
            // 
            cbSort.FormattingEnabled = true;
            cbSort.Items.AddRange(new object[] { "ID asc, ID desc, User asc, User desc, Product asc, Product desc, Description asc, Description desc, Stars asc, Stars desc" });
            cbSort.Location = new Point(1220, 223);
            cbSort.Name = "cbSort";
            cbSort.Size = new Size(169, 28);
            cbSort.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(1111, 223);
            label3.Name = "label3";
            label3.Size = new Size(85, 28);
            label3.TabIndex = 11;
            label3.Text = "Sort by: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(1111, 288);
            label4.Name = "label4";
            label4.Size = new Size(58, 28);
            label4.TabIndex = 12;
            label4.Text = "Stars:";
            // 
            // checkedListBoxStars
            // 
            checkedListBoxStars.FormattingEnabled = true;
            checkedListBoxStars.Location = new Point(1111, 344);
            checkedListBoxStars.Name = "checkedListBoxStars";
            checkedListBoxStars.Size = new Size(296, 180);
            checkedListBoxStars.TabIndex = 13;
            // 
            // ReviewPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(1697, 1002);
            Controls.Add(checkedListBoxStars);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(cbSort);
            Controls.Add(btnDelete);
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
        private Label label3;
        private Label label4;
        private CheckedListBox checkedListBoxStars;
    }
}