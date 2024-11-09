namespace DesktopApp.CRUDPages
{
    partial class UpdateProduct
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
            btnUpdateProduct = new Button();
            cbbUpdate = new ComboBox();
            btnClosePage = new Button();
            label1 = new Label();
            numericUpDownQuantity = new NumericUpDown();
            label8 = new Label();
            txtHowToUse = new TextBox();
            lblHowToUse = new Label();
            comboBoxSkinType = new ComboBox();
            lblSkinType = new Label();
            comboBoxCoverage = new ComboBox();
            comboBoxFinishType = new ComboBox();
            txtColor = new TextBox();
            lblCoverage = new Label();
            lblFinishType = new Label();
            lblColor = new Label();
            txtDescription = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            cbbCategory = new ComboBox();
            btnUploadPic = new Button();
            pictureBox1 = new PictureBox();
            txtPrice = new TextBox();
            txtProductName = new TextBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDownQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AccessibleRole = AccessibleRole.ScrollBar;
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.GrayText;
            label3.Location = new Point(33, 125);
            label3.Name = "label3";
            label3.Size = new Size(108, 20);
            label3.TabIndex = 26;
            label3.Text = "Select product:";
            // 
            // btnUpdateProduct
            // 
            btnUpdateProduct.BackColor = Color.PaleVioletRed;
            btnUpdateProduct.Font = new Font("Segoe UI", 10F);
            btnUpdateProduct.ForeColor = Color.White;
            btnUpdateProduct.Location = new Point(393, 873);
            btnUpdateProduct.Name = "btnUpdateProduct";
            btnUpdateProduct.Size = new Size(209, 49);
            btnUpdateProduct.TabIndex = 25;
            btnUpdateProduct.Text = "Update";
            btnUpdateProduct.UseVisualStyleBackColor = false;
            btnUpdateProduct.Click += btnUpdateProduct_Click;
            // 
            // cbbUpdate
            // 
            cbbUpdate.FormattingEnabled = true;
            cbbUpdate.Location = new Point(34, 164);
            cbbUpdate.Name = "cbbUpdate";
            cbbUpdate.Size = new Size(374, 28);
            cbbUpdate.TabIndex = 24;
            //cbbUpdate.SelectedIndexChanged += cbbUpdate_SelectedIndexChanged;
            // 
            // btnClosePage
            // 
            btnClosePage.BackColor = Color.DarkGray;
            btnClosePage.Font = new Font("Segoe UI", 10F);
            btnClosePage.ForeColor = Color.White;
            btnClosePage.Location = new Point(929, 33);
            btnClosePage.Name = "btnClosePage";
            btnClosePage.Size = new Size(42, 37);
            btnClosePage.TabIndex = 21;
            btnClosePage.Text = "X";
            btnClosePage.UseVisualStyleBackColor = false;
            btnClosePage.Click += btnClosePage_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            label1.ForeColor = Color.PaleVioletRed;
            label1.Location = new Point(33, 33);
            label1.Name = "label1";
            label1.Size = new Size(269, 57);
            label1.TabIndex = 20;
            label1.Text = "Edit Product";
            // 
            // numericUpDownQuantity
            // 
            numericUpDownQuantity.Location = new Point(343, 413);
            numericUpDownQuantity.Name = "numericUpDownQuantity";
            numericUpDownQuantity.Size = new Size(64, 27);
            numericUpDownQuantity.TabIndex = 55;
            numericUpDownQuantity.ValueChanged += numericUpDownQuantity_ValueChanged;
            // 
            // label8
            // 
            label8.AccessibleRole = AccessibleRole.ScrollBar;
            label8.AutoSize = true;
            label8.ForeColor = Color.DimGray;
            label8.Location = new Point(339, 371);
            label8.Name = "label8";
            label8.Size = new Size(68, 20);
            label8.TabIndex = 54;
            label8.Text = "Quantity:";
            // 
            // txtHowToUse
            // 
            txtHowToUse.Location = new Point(168, 752);
            txtHowToUse.Multiline = true;
            txtHowToUse.Name = "txtHowToUse";
            txtHowToUse.Size = new Size(239, 77);
            txtHowToUse.TabIndex = 53;
            txtHowToUse.Visible = false;
            // 
            // lblHowToUse
            // 
            lblHowToUse.AccessibleRole = AccessibleRole.ScrollBar;
            lblHowToUse.AutoSize = true;
            lblHowToUse.ForeColor = Color.DimGray;
            lblHowToUse.Location = new Point(32, 760);
            lblHowToUse.Name = "lblHowToUse";
            lblHowToUse.Size = new Size(87, 20);
            lblHowToUse.TabIndex = 52;
            lblHowToUse.Text = "How to use:";
            lblHowToUse.Visible = false;
            // 
            // comboBoxSkinType
            // 
            comboBoxSkinType.FormattingEnabled = true;
            comboBoxSkinType.Location = new Point(168, 694);
            comboBoxSkinType.Name = "comboBoxSkinType";
            comboBoxSkinType.Size = new Size(239, 28);
            comboBoxSkinType.TabIndex = 51;
            comboBoxSkinType.Visible = false;
            // 
            // lblSkinType
            // 
            lblSkinType.AccessibleRole = AccessibleRole.ScrollBar;
            lblSkinType.AutoSize = true;
            lblSkinType.ForeColor = Color.DimGray;
            lblSkinType.Location = new Point(32, 702);
            lblSkinType.Name = "lblSkinType";
            lblSkinType.Size = new Size(72, 20);
            lblSkinType.TabIndex = 50;
            lblSkinType.Text = "Skin type:";
            lblSkinType.Visible = false;
            // 
            // comboBoxCoverage
            // 
            comboBoxCoverage.FormattingEnabled = true;
            comboBoxCoverage.Location = new Point(168, 801);
            comboBoxCoverage.Name = "comboBoxCoverage";
            comboBoxCoverage.Size = new Size(239, 28);
            comboBoxCoverage.TabIndex = 49;
            comboBoxCoverage.Visible = false;
            // 
            // comboBoxFinishType
            // 
            comboBoxFinishType.FormattingEnabled = true;
            comboBoxFinishType.Location = new Point(168, 752);
            comboBoxFinishType.Name = "comboBoxFinishType";
            comboBoxFinishType.Size = new Size(239, 28);
            comboBoxFinishType.TabIndex = 48;
            comboBoxFinishType.Visible = false;
            // 
            // txtColor
            // 
            txtColor.Location = new Point(168, 695);
            txtColor.Name = "txtColor";
            txtColor.Size = new Size(239, 27);
            txtColor.TabIndex = 47;
            txtColor.Visible = false;
            // 
            // lblCoverage
            // 
            lblCoverage.AccessibleRole = AccessibleRole.ScrollBar;
            lblCoverage.AutoSize = true;
            lblCoverage.ForeColor = Color.DimGray;
            lblCoverage.Location = new Point(32, 809);
            lblCoverage.Name = "lblCoverage";
            lblCoverage.Size = new Size(75, 20);
            lblCoverage.TabIndex = 46;
            lblCoverage.Text = "Coverage:";
            lblCoverage.Visible = false;
            // 
            // lblFinishType
            // 
            lblFinishType.AccessibleRole = AccessibleRole.ScrollBar;
            lblFinishType.AutoSize = true;
            lblFinishType.ForeColor = Color.DimGray;
            lblFinishType.Location = new Point(32, 755);
            lblFinishType.Name = "lblFinishType";
            lblFinishType.Size = new Size(82, 20);
            lblFinishType.TabIndex = 45;
            lblFinishType.Text = "Finish type:";
            lblFinishType.Visible = false;
            // 
            // lblColor
            // 
            lblColor.AccessibleRole = AccessibleRole.ScrollBar;
            lblColor.AutoSize = true;
            lblColor.ForeColor = Color.DimGray;
            lblColor.Location = new Point(32, 702);
            lblColor.Name = "lblColor";
            lblColor.Size = new Size(48, 20);
            lblColor.TabIndex = 44;
            lblColor.Text = "Color:";
            lblColor.Visible = false;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(33, 521);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(374, 144);
            txtDescription.TabIndex = 42;
            // 
            // label7
            // 
            label7.AccessibleRole = AccessibleRole.ScrollBar;
            label7.AutoSize = true;
            label7.ForeColor = Color.DimGray;
            label7.Location = new Point(33, 471);
            label7.Name = "label7";
            label7.Size = new Size(88, 20);
            label7.TabIndex = 41;
            label7.Text = "Description:";
            // 
            // label6
            // 
            label6.AccessibleRole = AccessibleRole.ScrollBar;
            label6.AutoSize = true;
            label6.ForeColor = Color.DimGray;
            label6.Location = new Point(33, 371);
            label6.Name = "label6";
            label6.Size = new Size(44, 20);
            label6.TabIndex = 40;
            label6.Text = "Price:";
            // 
            // label5
            // 
            label5.AccessibleRole = AccessibleRole.ScrollBar;
            label5.AutoSize = true;
            label5.ForeColor = Color.DimGray;
            label5.Location = new Point(33, 420);
            label5.Name = "label5";
            label5.Size = new Size(17, 20);
            label5.TabIndex = 39;
            label5.Text = "€";
            // 
            // label4
            // 
            label4.AccessibleRole = AccessibleRole.ScrollBar;
            label4.AutoSize = true;
            label4.ForeColor = Color.DimGray;
            label4.Location = new Point(33, 281);
            label4.Name = "label4";
            label4.Size = new Size(72, 20);
            label4.TabIndex = 38;
            label4.Text = "Category:";
            // 
            // cbbCategory
            // 
            cbbCategory.FormattingEnabled = true;
            cbbCategory.Location = new Point(33, 314);
            cbbCategory.Name = "cbbCategory";
            cbbCategory.Size = new Size(374, 28);
            cbbCategory.TabIndex = 37;
            // 
            // btnUploadPic
            // 
            btnUploadPic.BackColor = Color.LightPink;
            btnUploadPic.Font = new Font("Segoe UI", 10F);
            btnUploadPic.ForeColor = Color.White;
            btnUploadPic.Location = new Point(645, 551);
            btnUploadPic.Name = "btnUploadPic";
            btnUploadPic.Size = new Size(170, 44);
            btnUploadPic.TabIndex = 57;
            btnUploadPic.Text = "Update";
            btnUploadPic.UseVisualStyleBackColor = false;
            btnUploadPic.Click += btnUploadPic_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(562, 152);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(307, 351);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 56;
            pictureBox1.TabStop = false;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(56, 413);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(125, 27);
            txtPrice.TabIndex = 43;
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(32, 241);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(375, 27);
            txtProductName.TabIndex = 58;
            // 
            // label2
            // 
            label2.AccessibleRole = AccessibleRole.ScrollBar;
            label2.AutoSize = true;
            label2.ForeColor = Color.DimGray;
            label2.Location = new Point(32, 209);
            label2.Name = "label2";
            label2.Size = new Size(52, 20);
            label2.TabIndex = 59;
            label2.Text = "Name:";
            // 
            // UpdateProduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(1022, 944);
            Controls.Add(label2);
            Controls.Add(txtProductName);
            Controls.Add(btnUploadPic);
            Controls.Add(pictureBox1);
            Controls.Add(numericUpDownQuantity);
            Controls.Add(label8);
            Controls.Add(txtHowToUse);
            Controls.Add(lblHowToUse);
            Controls.Add(comboBoxSkinType);
            Controls.Add(lblSkinType);
            Controls.Add(comboBoxCoverage);
            Controls.Add(comboBoxFinishType);
            Controls.Add(txtColor);
            Controls.Add(lblCoverage);
            Controls.Add(lblFinishType);
            Controls.Add(lblColor);
            Controls.Add(txtPrice);
            Controls.Add(txtDescription);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(cbbCategory);
            Controls.Add(label3);
            Controls.Add(btnUpdateProduct);
            Controls.Add(cbbUpdate);
            Controls.Add(btnClosePage);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "UpdateProduct";
            Text = "UpdateProduct";
            ((System.ComponentModel.ISupportInitialize)numericUpDownQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label3;
        private Button btnUpdateProduct;
        private ComboBox cbbUpdate;
        private Button btnClosePage;
        private Label label1;
        private NumericUpDown numericUpDownQuantity;
        private Label label8;
        private TextBox txtHowToUse;
        private Label lblHowToUse;
        private ComboBox comboBoxSkinType;
        private Label lblSkinType;
        private ComboBox comboBoxCoverage;
        private ComboBox comboBoxFinishType;
        private TextBox txtColor;
        private Label lblCoverage;
        private Label lblFinishType;
        private Label lblColor;
        private TextBox txtDescription;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private ComboBox cbbCategory;
        private Button btnUploadPic;
        private PictureBox pictureBox1;
        private TextBox txtPrice;
        private TextBox txtProductName;
        private Label label2;
    }
}