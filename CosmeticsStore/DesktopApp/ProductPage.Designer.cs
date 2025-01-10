namespace DesktopApp
{
    partial class ProductPage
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
            label1 = new Label();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            button2 = new Button();
            btnAddNewProduct = new Button();
            button1 = new Button();
            label2 = new Label();
            dataGridViewProducts = new DataGridView();
            btnSearch = new Button();
            txtSearch = new TextBox();
            label4 = new Label();
            tabControl1 = new TabControl();
            tabPageAllPr = new TabPage();
            panel2 = new Panel();
            label7 = new Label();
            cbSort = new ComboBox();
            label6 = new Label();
            checkedListBoxCategory = new CheckedListBox();
            label8 = new Label();
            label5 = new Label();
            lblPageNumber = new Label();
            btnNext = new Button();
            btnPrevious = new Button();
            tabPageSkincarePr = new TabPage();
            lblPageNumberSkincare = new Label();
            btnPreviousSkincare = new Button();
            btnNextSkincare = new Button();
            dataGridViewSkincare = new DataGridView();
            tabPageMakeupPr = new TabPage();
            lblPageNumberMakeup = new Label();
            btnNextMakeup = new Button();
            btnPreviousMakeup = new Button();
            dataGridViewMakeup = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewProducts).BeginInit();
            tabControl1.SuspendLayout();
            tabPageAllPr.SuspendLayout();
            panel2.SuspendLayout();
            tabPageSkincarePr.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSkincare).BeginInit();
            tabPageMakeupPr.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMakeup).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(247, 38);
            label1.Name = "label1";
            label1.Size = new Size(181, 57);
            label1.TabIndex = 0;
            label1.Text = "Product";
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkGray;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1733, 128);
            panel1.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(145, 62);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.WhiteSmoke;
            label3.Font = new Font("Segoe UI", 8F);
            label3.Location = new Point(665, 88);
            label3.Name = "label3";
            label3.Size = new Size(239, 19);
            label3.TabIndex = 13;
            label3.Text = "Select the product you want to delete";
            // 
            // button2
            // 
            button2.BackColor = Color.PaleVioletRed;
            button2.Font = new Font("Segoe UI", 14F);
            button2.ForeColor = Color.White;
            button2.Location = new Point(721, 27);
            button2.Name = "button2";
            button2.Size = new Size(127, 58);
            button2.TabIndex = 12;
            button2.Text = "Delete";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // btnAddNewProduct
            // 
            btnAddNewProduct.BackColor = Color.PaleVioletRed;
            btnAddNewProduct.Font = new Font("Segoe UI", 14F);
            btnAddNewProduct.ForeColor = Color.White;
            btnAddNewProduct.Location = new Point(63, 27);
            btnAddNewProduct.Name = "btnAddNewProduct";
            btnAddNewProduct.Size = new Size(127, 58);
            btnAddNewProduct.TabIndex = 8;
            btnAddNewProduct.Text = "Add";
            btnAddNewProduct.UseVisualStyleBackColor = false;
            btnAddNewProduct.Click += btnAddNewProduct_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.PaleVioletRed;
            button1.Font = new Font("Segoe UI", 14F);
            button1.ForeColor = Color.White;
            button1.Location = new Point(384, 27);
            button1.Name = "button1";
            button1.Size = new Size(127, 58);
            button1.TabIndex = 11;
            button1.Text = "Edit ";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(64, 276);
            label2.Name = "label2";
            label2.Size = new Size(141, 32);
            label2.TabIndex = 10;
            label2.Text = "All products";
            // 
            // dataGridViewProducts
            // 
            dataGridViewProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewProducts.Location = new Point(22, 149);
            dataGridViewProducts.Name = "dataGridViewProducts";
            dataGridViewProducts.RowHeadersWidth = 51;
            dataGridViewProducts.Size = new Size(981, 515);
            dataGridViewProducts.TabIndex = 9;
            dataGridViewProducts.CellContentClick += dataGridViewProducts_CellContentClick;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.ControlDarkDark;
            btnSearch.Font = new Font("Segoe UI", 10F);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(1423, 64);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(105, 43);
            btnSearch.TabIndex = 18;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(1065, 73);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(327, 27);
            txtSearch.TabIndex = 17;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(1065, 36);
            label4.Name = "label4";
            label4.Size = new Size(70, 28);
            label4.TabIndex = 16;
            label4.Text = "Search";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPageAllPr);
            tabControl1.Controls.Add(tabPageSkincarePr);
            tabControl1.Controls.Add(tabPageMakeupPr);
            tabControl1.Location = new Point(40, 180);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1573, 776);
            tabControl1.TabIndex = 19;
            // 
            // tabPageAllPr
            // 
            tabPageAllPr.Controls.Add(panel2);
            tabPageAllPr.Controls.Add(btnSearch);
            tabPageAllPr.Controls.Add(label8);
            tabPageAllPr.Controls.Add(txtSearch);
            tabPageAllPr.Controls.Add(label5);
            tabPageAllPr.Controls.Add(label4);
            tabPageAllPr.Controls.Add(lblPageNumber);
            tabPageAllPr.Controls.Add(dataGridViewProducts);
            tabPageAllPr.Controls.Add(button1);
            tabPageAllPr.Controls.Add(btnNext);
            tabPageAllPr.Controls.Add(btnAddNewProduct);
            tabPageAllPr.Controls.Add(button2);
            tabPageAllPr.Controls.Add(btnPrevious);
            tabPageAllPr.Controls.Add(label3);
            tabPageAllPr.Location = new Point(4, 29);
            tabPageAllPr.Name = "tabPageAllPr";
            tabPageAllPr.Size = new Size(1565, 743);
            tabPageAllPr.TabIndex = 2;
            tabPageAllPr.Text = "All products";
            tabPageAllPr.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.BackColor = Color.WhiteSmoke;
            panel2.Controls.Add(label7);
            panel2.Controls.Add(cbSort);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(checkedListBoxCategory);
            panel2.Location = new Point(1065, 142);
            panel2.Name = "panel2";
            panel2.Size = new Size(327, 430);
            panel2.TabIndex = 26;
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
            // cbSort
            // 
            cbSort.FormattingEnabled = true;
            cbSort.Items.AddRange(new object[] { "ID asc", "ID desc", "Name asc", "Name desc", "Price asc ", "Price desc", "Category ID asc", "Category ID desc", "Quantity asc", "Quantity desc" });
            cbSort.Location = new Point(128, 24);
            cbSort.Name = "cbSort";
            cbSort.Size = new Size(169, 28);
            cbSort.TabIndex = 18;
            cbSort.SelectedIndexChanged += cbSort_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.Location = new Point(17, 88);
            label6.Name = "label6";
            label6.Size = new Size(96, 28);
            label6.TabIndex = 20;
            label6.Text = "Category:";
            // 
            // checkedListBoxCategory
            // 
            checkedListBoxCategory.FormattingEnabled = true;
            checkedListBoxCategory.Location = new Point(17, 135);
            checkedListBoxCategory.Name = "checkedListBoxCategory";
            checkedListBoxCategory.Size = new Size(296, 268);
            checkedListBoxCategory.TabIndex = 21;
            checkedListBoxCategory.SelectedIndexChanged += checkedListBoxCategory_SelectedIndexChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 8F);
            label8.Location = new Point(22, 88);
            label8.Name = "label8";
            label8.Size = new Size(207, 19);
            label8.TabIndex = 25;
            label8.Text = "Click to open add category page";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.WhiteSmoke;
            label5.Font = new Font("Segoe UI", 8F);
            label5.Location = new Point(334, 88);
            label5.Name = "label5";
            label5.Size = new Size(245, 19);
            label5.TabIndex = 18;
            label5.Text = "Select the product you want to update";
            // 
            // lblPageNumber
            // 
            lblPageNumber.AutoSize = true;
            lblPageNumber.Font = new Font("Segoe UI", 11F);
            lblPageNumber.Location = new Point(415, 695);
            lblPageNumber.Name = "lblPageNumber";
            lblPageNumber.Size = new Size(0, 25);
            lblPageNumber.TabIndex = 17;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(798, 691);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(94, 29);
            btnNext.TabIndex = 15;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // btnPrevious
            // 
            btnPrevious.Location = new Point(111, 691);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(94, 29);
            btnPrevious.TabIndex = 14;
            btnPrevious.Text = "Previous";
            btnPrevious.UseVisualStyleBackColor = true;
            btnPrevious.Click += btnPrevious_Click;
            // 
            // tabPageSkincarePr
            // 
            tabPageSkincarePr.Controls.Add(lblPageNumberSkincare);
            tabPageSkincarePr.Controls.Add(btnPreviousSkincare);
            tabPageSkincarePr.Controls.Add(btnNextSkincare);
            tabPageSkincarePr.Controls.Add(dataGridViewSkincare);
            tabPageSkincarePr.Location = new Point(4, 29);
            tabPageSkincarePr.Name = "tabPageSkincarePr";
            tabPageSkincarePr.Padding = new Padding(3);
            tabPageSkincarePr.Size = new Size(1565, 743);
            tabPageSkincarePr.TabIndex = 0;
            tabPageSkincarePr.Text = "Skincare products";
            tabPageSkincarePr.UseVisualStyleBackColor = true;
            // 
            // lblPageNumberSkincare
            // 
            lblPageNumberSkincare.AutoSize = true;
            lblPageNumberSkincare.Font = new Font("Segoe UI", 11F);
            lblPageNumberSkincare.Location = new Point(626, 672);
            lblPageNumberSkincare.Name = "lblPageNumberSkincare";
            lblPageNumberSkincare.Size = new Size(0, 25);
            lblPageNumberSkincare.TabIndex = 21;
            // 
            // btnPreviousSkincare
            // 
            btnPreviousSkincare.Location = new Point(140, 672);
            btnPreviousSkincare.Name = "btnPreviousSkincare";
            btnPreviousSkincare.Size = new Size(94, 29);
            btnPreviousSkincare.TabIndex = 20;
            btnPreviousSkincare.Text = "Previous";
            btnPreviousSkincare.UseVisualStyleBackColor = true;
            btnPreviousSkincare.Click += btnPreviousSkincare_Click;
            // 
            // btnNextSkincare
            // 
            btnNextSkincare.Location = new Point(1226, 672);
            btnNextSkincare.Name = "btnNextSkincare";
            btnNextSkincare.Size = new Size(94, 29);
            btnNextSkincare.TabIndex = 16;
            btnNextSkincare.Text = "Next";
            btnNextSkincare.UseVisualStyleBackColor = true;
            btnNextSkincare.Click += btnNextSkincare_Click;
            // 
            // dataGridViewSkincare
            // 
            dataGridViewSkincare.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSkincare.Location = new Point(24, 19);
            dataGridViewSkincare.Name = "dataGridViewSkincare";
            dataGridViewSkincare.RowHeadersWidth = 51;
            dataGridViewSkincare.Size = new Size(1497, 607);
            dataGridViewSkincare.TabIndex = 0;
            // 
            // tabPageMakeupPr
            // 
            tabPageMakeupPr.Controls.Add(lblPageNumberMakeup);
            tabPageMakeupPr.Controls.Add(btnNextMakeup);
            tabPageMakeupPr.Controls.Add(btnPreviousMakeup);
            tabPageMakeupPr.Controls.Add(dataGridViewMakeup);
            tabPageMakeupPr.Location = new Point(4, 29);
            tabPageMakeupPr.Name = "tabPageMakeupPr";
            tabPageMakeupPr.Padding = new Padding(3);
            tabPageMakeupPr.Size = new Size(1565, 743);
            tabPageMakeupPr.TabIndex = 1;
            tabPageMakeupPr.Text = "Makeup products";
            tabPageMakeupPr.UseVisualStyleBackColor = true;
            // 
            // lblPageNumberMakeup
            // 
            lblPageNumberMakeup.AutoSize = true;
            lblPageNumberMakeup.Font = new Font("Segoe UI", 11F);
            lblPageNumberMakeup.Location = new Point(650, 701);
            lblPageNumberMakeup.Name = "lblPageNumberMakeup";
            lblPageNumberMakeup.Size = new Size(0, 25);
            lblPageNumberMakeup.TabIndex = 23;
            // 
            // btnNextMakeup
            // 
            btnNextMakeup.Location = new Point(1288, 697);
            btnNextMakeup.Name = "btnNextMakeup";
            btnNextMakeup.Size = new Size(94, 29);
            btnNextMakeup.TabIndex = 22;
            btnNextMakeup.Text = "Next";
            btnNextMakeup.UseVisualStyleBackColor = true;
            btnNextMakeup.Click += btnNextMakeup_Click;
            // 
            // btnPreviousMakeup
            // 
            btnPreviousMakeup.Location = new Point(188, 697);
            btnPreviousMakeup.Name = "btnPreviousMakeup";
            btnPreviousMakeup.Size = new Size(94, 29);
            btnPreviousMakeup.TabIndex = 21;
            btnPreviousMakeup.Text = "Previous";
            btnPreviousMakeup.UseVisualStyleBackColor = true;
            btnPreviousMakeup.Click += btnPreviousMakeup_Click;
            // 
            // dataGridViewMakeup
            // 
            dataGridViewMakeup.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMakeup.Location = new Point(42, 26);
            dataGridViewMakeup.Name = "dataGridViewMakeup";
            dataGridViewMakeup.RowHeadersWidth = 51;
            dataGridViewMakeup.Size = new Size(1461, 647);
            dataGridViewMakeup.TabIndex = 0;
            // 
            // ProductPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(1718, 1077);
            Controls.Add(tabControl1);
            Controls.Add(label2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ProductPage";
            Text = "Product";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewProducts).EndInit();
            tabControl1.ResumeLayout(false);
            tabPageAllPr.ResumeLayout(false);
            tabPageAllPr.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            tabPageSkincarePr.ResumeLayout(false);
            tabPageSkincarePr.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSkincare).EndInit();
            tabPageMakeupPr.ResumeLayout(false);
            tabPageMakeupPr.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMakeup).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label3;
        private Button button2;
        private Button btnAddNewProduct;
        private Button button1;
        private Label label2;
        private DataGridView dataGridViewProducts;
        private Button btnSearch;
        private TextBox txtSearch;
        private Label label4;
        private TabControl tabControl1;
        private TabPage tabPageSkincarePr;
        private TabPage tabPageMakeupPr;
        private TabPage tabPageAllPr;
        private DataGridView dataGridViewSkincare;
        private DataGridView dataGridViewMakeup;
        private Button btnNext;
        private Button btnPrevious;
        private Label lblPageNumber;
        private Button btnNextSkincare;
        private Button btnPreviousSkincare;
        private Button btnNextMakeup;
        private Button btnPreviousMakeup;
        private Label lblPageNumberSkincare;
        private Label lblPageNumberMakeup;
        private Label label5;
        private Label label8;
        private Panel panel2;
        private Label label7;
        private ComboBox cbSort;
        private Label label6;
        private CheckedListBox checkedListBoxCategory;
    }
}