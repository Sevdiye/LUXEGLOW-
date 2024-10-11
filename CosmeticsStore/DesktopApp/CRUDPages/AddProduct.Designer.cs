namespace DesktopApp.CRUDPages
{
    partial class AddProduct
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
            label3 = new Label();
            cbbType = new ComboBox();
            btnClosePage = new Button();
            btnAddNewProduct = new Button();
            txtNameProduct = new TextBox();
            label2 = new Label();
            label1 = new Label();
            cbbCategory = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtDescription = new TextBox();
            txtPrice = new TextBox();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AccessibleRole = AccessibleRole.ScrollBar;
            label3.AutoSize = true;
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(39, 222);
            label3.Name = "label3";
            label3.Size = new Size(43, 20);
            label3.TabIndex = 14;
            label3.Text = "Type:";
            // 
            // cbbType
            // 
            cbbType.FormattingEnabled = true;
            cbbType.Items.AddRange(new object[] { "Makeup", "Skincare" });
            cbbType.Location = new Point(39, 257);
            cbbType.Name = "cbbType";
            cbbType.Size = new Size(374, 28);
            cbbType.TabIndex = 13;
            // 
            // btnClosePage
            // 
            btnClosePage.BackColor = Color.DarkGray;
            btnClosePage.Font = new Font("Segoe UI", 10F);
            btnClosePage.ForeColor = Color.White;
            btnClosePage.Location = new Point(444, 33);
            btnClosePage.Name = "btnClosePage";
            btnClosePage.Size = new Size(42, 37);
            btnClosePage.TabIndex = 12;
            btnClosePage.Text = "X";
            btnClosePage.UseVisualStyleBackColor = false;
            btnClosePage.Click += btnClosePage_Click;
            // 
            // btnAddNewProduct
            // 
            btnAddNewProduct.BackColor = Color.PaleVioletRed;
            btnAddNewProduct.Font = new Font("Segoe UI", 10F);
            btnAddNewProduct.ForeColor = Color.White;
            btnAddNewProduct.Location = new Point(141, 730);
            btnAddNewProduct.Name = "btnAddNewProduct";
            btnAddNewProduct.Size = new Size(209, 49);
            btnAddNewProduct.TabIndex = 11;
            btnAddNewProduct.Text = "Add";
            btnAddNewProduct.UseVisualStyleBackColor = false;
            // 
            // txtNameProduct
            // 
            txtNameProduct.Location = new Point(39, 167);
            txtNameProduct.Multiline = true;
            txtNameProduct.Name = "txtNameProduct";
            txtNameProduct.Size = new Size(374, 34);
            txtNameProduct.TabIndex = 10;
            // 
            // label2
            // 
            label2.AccessibleRole = AccessibleRole.ScrollBar;
            label2.AutoSize = true;
            label2.ForeColor = Color.DimGray;
            label2.Location = new Point(39, 134);
            label2.Name = "label2";
            label2.Size = new Size(52, 20);
            label2.TabIndex = 9;
            label2.Text = "Name:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            label1.ForeColor = Color.PaleVioletRed;
            label1.Location = new Point(39, 33);
            label1.Name = "label1";
            label1.Size = new Size(275, 57);
            label1.TabIndex = 8;
            label1.Text = "Add Product";
            // 
            // cbbCategory
            // 
            cbbCategory.FormattingEnabled = true;
            cbbCategory.Items.AddRange(new object[] { "Makeup", "Skincare" });
            cbbCategory.Location = new Point(39, 359);
            cbbCategory.Name = "cbbCategory";
            cbbCategory.Size = new Size(374, 28);
            cbbCategory.TabIndex = 15;
            // 
            // label4
            // 
            label4.AccessibleRole = AccessibleRole.ScrollBar;
            label4.AutoSize = true;
            label4.ForeColor = Color.DimGray;
            label4.Location = new Point(39, 326);
            label4.Name = "label4";
            label4.Size = new Size(72, 20);
            label4.TabIndex = 16;
            label4.Text = "Category:";
            // 
            // label5
            // 
            label5.AccessibleRole = AccessibleRole.ScrollBar;
            label5.AutoSize = true;
            label5.ForeColor = Color.DimGray;
            label5.Location = new Point(39, 465);
            label5.Name = "label5";
            label5.Size = new Size(17, 20);
            label5.TabIndex = 17;
            label5.Text = "€";
            // 
            // label6
            // 
            label6.AccessibleRole = AccessibleRole.ScrollBar;
            label6.AutoSize = true;
            label6.ForeColor = Color.DimGray;
            label6.Location = new Point(39, 416);
            label6.Name = "label6";
            label6.Size = new Size(44, 20);
            label6.TabIndex = 18;
            label6.Text = "Price:";
            // 
            // label7
            // 
            label7.AccessibleRole = AccessibleRole.ScrollBar;
            label7.AutoSize = true;
            label7.ForeColor = Color.DimGray;
            label7.Location = new Point(39, 516);
            label7.Name = "label7";
            label7.Size = new Size(88, 20);
            label7.TabIndex = 19;
            label7.Text = "Description:";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(39, 548);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(407, 144);
            txtDescription.TabIndex = 20;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(62, 458);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(125, 27);
            txtPrice.TabIndex = 21;
            // 
            // AddProduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(512, 812);
            Controls.Add(txtPrice);
            Controls.Add(txtDescription);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(cbbCategory);
            Controls.Add(label3);
            Controls.Add(cbbType);
            Controls.Add(btnClosePage);
            Controls.Add(btnAddNewProduct);
            Controls.Add(txtNameProduct);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AddProduct";
            Text = "AddProduct";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private ComboBox cbbType;
        private Button btnClosePage;
        private Button btnAddNewProduct;
        private TextBox txtNameProduct;
        private Label label2;
        private Label label1;
        private ComboBox cbbCategory;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtDescription;
        private TextBox txtPrice;
    }
}