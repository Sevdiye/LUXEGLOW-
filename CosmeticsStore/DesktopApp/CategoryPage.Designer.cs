namespace DesktopApp
{
    partial class CategoryPage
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
            pictureBox1 = new PictureBox();
            label1 = new Label();
            btnAddNewProduct = new Button();
            dataGridView1 = new DataGridView();
            label2 = new Label();
            button1 = new Button();
            button2 = new Button();
            label3 = new Label();
            btnSearch = new Button();
            txtSearch = new TextBox();
            label4 = new Label();
            label5 = new Label();
            checkedListBoxMakeupOrSkincare = new CheckedListBox();
            label6 = new Label();
            label7 = new Label();
            cbSort = new ComboBox();
            panel2 = new Panel();
            label8 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkGray;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1733, 128);
            panel1.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(28, 33);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(145, 62);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(247, 38);
            label1.Name = "label1";
            label1.Size = new Size(235, 57);
            label1.TabIndex = 0;
            label1.Text = "Categories";
            // 
            // btnAddNewProduct
            // 
            btnAddNewProduct.BackColor = Color.PaleVioletRed;
            btnAddNewProduct.Font = new Font("Segoe UI", 14F);
            btnAddNewProduct.ForeColor = Color.White;
            btnAddNewProduct.Location = new Point(57, 191);
            btnAddNewProduct.Name = "btnAddNewProduct";
            btnAddNewProduct.Size = new Size(127, 58);
            btnAddNewProduct.TabIndex = 2;
            btnAddNewProduct.Text = "Add ";
            btnAddNewProduct.UseVisualStyleBackColor = false;
            btnAddNewProduct.Click += btnAddNewProduct_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(57, 366);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(962, 640);
            dataGridView1.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(57, 319);
            label2.Name = "label2";
            label2.Size = new Size(157, 32);
            label2.TabIndex = 4;
            label2.Text = "All categories";
           // label2.Click += label2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.PaleVioletRed;
            button1.Font = new Font("Segoe UI", 14F);
            button1.ForeColor = Color.White;
            button1.Location = new Point(384, 191);
            button1.Name = "button1";
            button1.Size = new Size(127, 58);
            button1.TabIndex = 5;
            button1.Text = "Edit";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.PaleVioletRed;
            button2.Font = new Font("Segoe UI", 14F);
            button2.ForeColor = Color.White;
            button2.Location = new Point(792, 191);
            button2.Name = "button2";
            button2.Size = new Size(129, 58);
            button2.TabIndex = 6;
            button2.Text = "Delete ";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 8F);
            label3.Location = new Point(731, 252);
            label3.Name = "label3";
            label3.Size = new Size(244, 19);
            label3.TabIndex = 7;
            label3.Text = "Select the category you want to delete";
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.ControlDarkDark;
            btnSearch.Font = new Font("Segoe UI", 10F);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(1568, 215);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(105, 43);
            btnSearch.TabIndex = 15;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(1175, 231);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(351, 27);
            txtSearch.TabIndex = 14;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(1175, 191);
            label4.Name = "label4";
            label4.Size = new Size(70, 28);
            label4.TabIndex = 13;
            label4.Text = "Search";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 8F);
            label5.Location = new Point(343, 252);
            label5.Name = "label5";
            label5.Size = new Size(227, 19);
            label5.TabIndex = 16;
            label5.Text = "Click to open update category page";
            // 
            // checkedListBoxMakeupOrSkincare
            // 
            checkedListBoxMakeupOrSkincare.FormattingEnabled = true;
            checkedListBoxMakeupOrSkincare.Items.AddRange(new object[] { "Makeup", "Skincare" });
            checkedListBoxMakeupOrSkincare.Location = new Point(17, 135);
            checkedListBoxMakeupOrSkincare.Name = "checkedListBoxMakeupOrSkincare";
            checkedListBoxMakeupOrSkincare.Size = new Size(296, 70);
            checkedListBoxMakeupOrSkincare.TabIndex = 21;
            checkedListBoxMakeupOrSkincare.SelectedIndexChanged += checkedListBoxMakeupOrSkincare_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.Location = new Point(17, 88);
            label6.Name = "label6";
            label6.Size = new Size(57, 28);
            label6.TabIndex = 20;
            label6.Text = "Type:";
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
            cbSort.Items.AddRange(new object[] { "ID asc", "ID desc", "Name asc", "Name desc", "Type asc", "Type desc" });
            cbSort.Location = new Point(128, 24);
            cbSort.Name = "cbSort";
            cbSort.Size = new Size(169, 28);
            cbSort.TabIndex = 18;
            cbSort.SelectedIndexChanged += cbSort_SelectedIndexChanged;
            // 
            // panel2
            // 
            panel2.BackColor = Color.WhiteSmoke;
            panel2.Controls.Add(label7);
            panel2.Controls.Add(cbSort);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(checkedListBoxMakeupOrSkincare);
            panel2.Location = new Point(1175, 366);
            panel2.Name = "panel2";
            panel2.Size = new Size(351, 248);
            panel2.TabIndex = 23;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 8F);
            label8.Location = new Point(28, 252);
            label8.Name = "label8";
            label8.Size = new Size(207, 19);
            label8.TabIndex = 24;
            label8.Text = "Click to open add category page";
            // 
            // CategoryPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(1733, 1096);
            Controls.Add(label8);
            Controls.Add(label5);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(button2);
            Controls.Add(btnAddNewProduct);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Controls.Add(panel2);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CategoryPage";
            Text = "CategoryPage";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button btnAddNewProduct;
        private PictureBox pictureBox1;
        private Label label1;
        private DataGridView dataGridView1;
        private Label label2;
        private Button button1;
        private Button button2;
        private Label label3;
        private Button btnSearch;
        private TextBox txtSearch;
        private Label label4;
        private Label label5;
        private CheckedListBox checkedListBoxMakeupOrSkincare;
        private Label label6;
        private Label label7;
        private ComboBox cbSort;
        private Panel panel2;
        private Label label8;
    }
}