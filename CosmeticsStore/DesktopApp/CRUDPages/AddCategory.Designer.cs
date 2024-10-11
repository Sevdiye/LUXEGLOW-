namespace DesktopApp.CRUDPages
{
    partial class AddCategory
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
            label2 = new Label();
            txtNameCategory = new TextBox();
            btnAddNewProduct = new Button();
            btnClosePage = new Button();
            cbbType = new ComboBox();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            label1.ForeColor = Color.PaleVioletRed;
            label1.Location = new Point(42, 27);
            label1.Name = "label1";
            label1.Size = new Size(301, 57);
            label1.TabIndex = 1;
            label1.Text = "Add Category";
            // 
            // label2
            // 
            label2.AccessibleRole = AccessibleRole.ScrollBar;
            label2.AutoSize = true;
            label2.ForeColor = Color.DimGray;
            label2.Location = new Point(42, 128);
            label2.Name = "label2";
            label2.Size = new Size(52, 20);
            label2.TabIndex = 2;
            label2.Text = "Name:";
            // 
            // txtNameCategory
            // 
            txtNameCategory.Location = new Point(42, 161);
            txtNameCategory.Multiline = true;
            txtNameCategory.Name = "txtNameCategory";
            txtNameCategory.Size = new Size(374, 34);
            txtNameCategory.TabIndex = 3;
            // 
            // btnAddNewProduct
            // 
            btnAddNewProduct.BackColor = Color.PaleVioletRed;
            btnAddNewProduct.Font = new Font("Segoe UI", 10F);
            btnAddNewProduct.ForeColor = Color.White;
            btnAddNewProduct.Location = new Point(146, 323);
            btnAddNewProduct.Name = "btnAddNewProduct";
            btnAddNewProduct.Size = new Size(209, 49);
            btnAddNewProduct.TabIndex = 4;
            btnAddNewProduct.Text = "Add new category";
            btnAddNewProduct.UseVisualStyleBackColor = false;
            btnAddNewProduct.Click += btnAddNewProduct_Click;
            // 
            // btnClosePage
            // 
            btnClosePage.BackColor = Color.DarkGray;
            btnClosePage.Font = new Font("Segoe UI", 10F);
            btnClosePage.ForeColor = Color.White;
            btnClosePage.Location = new Point(447, 27);
            btnClosePage.Name = "btnClosePage";
            btnClosePage.Size = new Size(42, 37);
            btnClosePage.TabIndex = 5;
            btnClosePage.Text = "X";
            btnClosePage.UseVisualStyleBackColor = false;
            btnClosePage.Click += btnClosePage_Click;
            // 
            // cbbType
            // 
            cbbType.FormattingEnabled = true;
            cbbType.Items.AddRange(new object[] { "Makeup", "Skincare" });
            cbbType.Location = new Point(42, 251);
            cbbType.Name = "cbbType";
            cbbType.Size = new Size(374, 28);
            cbbType.TabIndex = 6;
            // 
            // label3
            // 
            label3.AccessibleRole = AccessibleRole.ScrollBar;
            label3.AutoSize = true;
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(42, 216);
            label3.Name = "label3";
            label3.Size = new Size(43, 20);
            label3.TabIndex = 7;
            label3.Text = "Type:";
            // 
            // AddCategory
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(515, 400);
            Controls.Add(label3);
            Controls.Add(cbbType);
            Controls.Add(btnClosePage);
            Controls.Add(btnAddNewProduct);
            Controls.Add(txtNameCategory);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AddCategory";
            Text = "AddCategory";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtNameCategory;
        private Button btnAddNewProduct;
        private Button btnClosePage;
        private ComboBox cbbType;
        private Label label3;
    }
}