namespace DesktopApp.CRUDPages
{
    partial class EditCategory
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
            btnUpdateProduct = new Button();
            cbbUpdate = new ComboBox();
            txtNameCategory = new TextBox();
            label2 = new Label();
            btnClosePage = new Button();
            label1 = new Label();
            label3 = new Label();
            cbbType = new ComboBox();
            label4 = new Label();
            SuspendLayout();
            // 
            // btnUpdateProduct
            // 
            btnUpdateProduct.BackColor = Color.PaleVioletRed;
            btnUpdateProduct.Font = new Font("Segoe UI", 10F);
            btnUpdateProduct.ForeColor = Color.White;
            btnUpdateProduct.Location = new Point(140, 422);
            btnUpdateProduct.Name = "btnUpdateProduct";
            btnUpdateProduct.Size = new Size(209, 49);
            btnUpdateProduct.TabIndex = 16;
            btnUpdateProduct.Text = "Update";
            btnUpdateProduct.UseVisualStyleBackColor = false;
            btnUpdateProduct.Click += btnUpdateProduct_Click;
            // 
            // cbbUpdate
            // 
            cbbUpdate.FormattingEnabled = true;
            cbbUpdate.Location = new Point(25, 154);
            cbbUpdate.Name = "cbbUpdate";
            cbbUpdate.Size = new Size(374, 28);
            cbbUpdate.TabIndex = 15;
            cbbUpdate.SelectedIndexChanged += cbbUpdate_SelectedIndexChanged;
            // 
            // txtNameCategory
            // 
            txtNameCategory.Location = new Point(24, 248);
            txtNameCategory.Multiline = true;
            txtNameCategory.Name = "txtNameCategory";
            txtNameCategory.Size = new Size(374, 34);
            txtNameCategory.TabIndex = 14;
            // 
            // label2
            // 
            label2.AccessibleRole = AccessibleRole.ScrollBar;
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.GrayText;
            label2.Location = new Point(25, 213);
            label2.Name = "label2";
            label2.Size = new Size(134, 20);
            label2.TabIndex = 13;
            label2.Text = "Enter a new name :";
            // 
            // btnClosePage
            // 
            btnClosePage.BackColor = Color.DarkGray;
            btnClosePage.Font = new Font("Segoe UI", 10F);
            btnClosePage.ForeColor = Color.White;
            btnClosePage.Location = new Point(449, 23);
            btnClosePage.Name = "btnClosePage";
            btnClosePage.Size = new Size(42, 37);
            btnClosePage.TabIndex = 12;
            btnClosePage.Text = "X";
            btnClosePage.UseVisualStyleBackColor = false;
            btnClosePage.Click += btnClosePage_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            label1.ForeColor = Color.PaleVioletRed;
            label1.Location = new Point(24, 23);
            label1.Name = "label1";
            label1.Size = new Size(295, 57);
            label1.TabIndex = 11;
            label1.Text = "Edit Category";
            // 
            // label3
            // 
            label3.AccessibleRole = AccessibleRole.ScrollBar;
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.GrayText;
            label3.Location = new Point(24, 121);
            label3.Name = "label3";
            label3.Size = new Size(114, 20);
            label3.TabIndex = 17;
            label3.Text = "Select category:";
            // 
            // cbbType
            // 
            cbbType.FormattingEnabled = true;
            cbbType.Items.AddRange(new object[] { "Makeup", "Skincare" });
            cbbType.Location = new Point(24, 342);
            cbbType.Name = "cbbType";
            cbbType.Size = new Size(374, 28);
            cbbType.TabIndex = 18;
            cbbType.SelectedIndexChanged += cbbType_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AccessibleRole = AccessibleRole.ScrollBar;
            label4.AutoSize = true;
            label4.ForeColor = SystemColors.GrayText;
            label4.Location = new Point(24, 309);
            label4.Name = "label4";
            label4.Size = new Size(99, 20);
            label4.TabIndex = 19;
            label4.Text = "Change type :";
            // 
            // EditCategory
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(503, 508);
            Controls.Add(label4);
            Controls.Add(cbbType);
            Controls.Add(label3);
            Controls.Add(btnUpdateProduct);
            Controls.Add(cbbUpdate);
            Controls.Add(txtNameCategory);
            Controls.Add(label2);
            Controls.Add(btnClosePage);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "EditCategory";
            Text = "EditCategory";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnUpdateProduct;
        private ComboBox cbbUpdate;
        private TextBox txtNameCategory;
        private Label label2;
        private Button btnClosePage;
        private Label label1;
        private Label label3;
        private ComboBox cbbType;
        private Label label4;
    }
}