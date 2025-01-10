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
            radioButtonMakeup = new RadioButton();
            radioButtonSkincare = new RadioButton();
            lblColor = new Label();
            lblFinishType = new Label();
            lblCoverage = new Label();
            txtColor = new TextBox();
            comboBoxFinishType = new ComboBox();
            comboBoxCoverage = new ComboBox();
            lblSkinType = new Label();
            comboBoxSkinType = new ComboBox();
            lblHowToUse = new Label();
            txtHowToUse = new TextBox();
            label8 = new Label();
            numericUpDownQuantity = new NumericUpDown();
            pictureBox1 = new PictureBox();
            btnUploadPic = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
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
            // btnClosePage
            // 
            btnClosePage.BackColor = Color.DarkGray;
            btnClosePage.Font = new Font("Segoe UI", 10F);
            btnClosePage.ForeColor = Color.White;
            btnClosePage.Location = new Point(846, 33);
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
            btnAddNewProduct.Location = new Point(349, 931);
            btnAddNewProduct.Name = "btnAddNewProduct";
            btnAddNewProduct.Size = new Size(209, 49);
            btnAddNewProduct.TabIndex = 11;
            btnAddNewProduct.Text = "Add";
            btnAddNewProduct.UseVisualStyleBackColor = false;
            btnAddNewProduct.Click += btnAddNewProduct_Click;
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
            txtDescription.Location = new Point(39, 566);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(374, 144);
            txtDescription.TabIndex = 20;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(62, 458);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(125, 27);
            txtPrice.TabIndex = 21;
            // 
            // radioButtonMakeup
            // 
            radioButtonMakeup.AutoSize = true;
            radioButtonMakeup.Location = new Point(39, 267);
            radioButtonMakeup.Name = "radioButtonMakeup";
            radioButtonMakeup.Size = new Size(83, 24);
            radioButtonMakeup.TabIndex = 22;
            radioButtonMakeup.TabStop = true;
            radioButtonMakeup.Text = "Makeup";
            radioButtonMakeup.UseVisualStyleBackColor = true;
            radioButtonMakeup.CheckedChanged += radioButtonMakeup_CheckedChanged;
            // 
            // radioButtonSkincare
            // 
            radioButtonSkincare.AutoSize = true;
            radioButtonSkincare.Location = new Point(206, 267);
            radioButtonSkincare.Name = "radioButtonSkincare";
            radioButtonSkincare.Size = new Size(85, 24);
            radioButtonSkincare.TabIndex = 23;
            radioButtonSkincare.TabStop = true;
            radioButtonSkincare.Text = "Skincare";
            radioButtonSkincare.UseVisualStyleBackColor = true;
            radioButtonSkincare.CheckedChanged += radioButtonSkincare_CheckedChanged;
            // 
            // lblColor
            // 
            lblColor.AccessibleRole = AccessibleRole.ScrollBar;
            lblColor.AutoSize = true;
            lblColor.ForeColor = Color.DimGray;
            lblColor.Location = new Point(47, 747);
            lblColor.Name = "lblColor";
            lblColor.Size = new Size(48, 20);
            lblColor.TabIndex = 24;
            lblColor.Text = "Color:";
            lblColor.Visible = false;
            // 
            // lblFinishType
            // 
            lblFinishType.AccessibleRole = AccessibleRole.ScrollBar;
            lblFinishType.AutoSize = true;
            lblFinishType.ForeColor = Color.DimGray;
            lblFinishType.Location = new Point(47, 800);
            lblFinishType.Name = "lblFinishType";
            lblFinishType.Size = new Size(82, 20);
            lblFinishType.TabIndex = 25;
            lblFinishType.Text = "Finish type:";
            lblFinishType.Visible = false;
            // 
            // lblCoverage
            // 
            lblCoverage.AccessibleRole = AccessibleRole.ScrollBar;
            lblCoverage.AutoSize = true;
            lblCoverage.ForeColor = Color.DimGray;
            lblCoverage.Location = new Point(47, 854);
            lblCoverage.Name = "lblCoverage";
            lblCoverage.Size = new Size(75, 20);
            lblCoverage.TabIndex = 26;
            lblCoverage.Text = "Coverage:";
            lblCoverage.Visible = false;
            // 
            // txtColor
            // 
            txtColor.Location = new Point(174, 740);
            txtColor.Name = "txtColor";
            txtColor.Size = new Size(239, 27);
            txtColor.TabIndex = 27;
            txtColor.Visible = false;
            // 
            // comboBoxFinishType
            // 
            comboBoxFinishType.FormattingEnabled = true;
            comboBoxFinishType.Location = new Point(174, 797);
            comboBoxFinishType.Name = "comboBoxFinishType";
            comboBoxFinishType.Size = new Size(239, 28);
            comboBoxFinishType.TabIndex = 28;
            comboBoxFinishType.Visible = false;
            // 
            // comboBoxCoverage
            // 
            comboBoxCoverage.FormattingEnabled = true;
            comboBoxCoverage.Location = new Point(174, 846);
            comboBoxCoverage.Name = "comboBoxCoverage";
            comboBoxCoverage.Size = new Size(239, 28);
            comboBoxCoverage.TabIndex = 29;
            comboBoxCoverage.Visible = false;
            // 
            // lblSkinType
            // 
            lblSkinType.AccessibleRole = AccessibleRole.ScrollBar;
            lblSkinType.AutoSize = true;
            lblSkinType.ForeColor = Color.DimGray;
            lblSkinType.Location = new Point(47, 747);
            lblSkinType.Name = "lblSkinType";
            lblSkinType.Size = new Size(72, 20);
            lblSkinType.TabIndex = 30;
            lblSkinType.Text = "Skin type:";
            lblSkinType.Visible = false;
            // 
            // comboBoxSkinType
            // 
            comboBoxSkinType.FormattingEnabled = true;
            comboBoxSkinType.Location = new Point(174, 739);
            comboBoxSkinType.Name = "comboBoxSkinType";
            comboBoxSkinType.Size = new Size(239, 28);
            comboBoxSkinType.TabIndex = 31;
            comboBoxSkinType.Visible = false;
            // 
            // lblHowToUse
            // 
            lblHowToUse.AccessibleRole = AccessibleRole.ScrollBar;
            lblHowToUse.AutoSize = true;
            lblHowToUse.ForeColor = Color.DimGray;
            lblHowToUse.Location = new Point(47, 805);
            lblHowToUse.Name = "lblHowToUse";
            lblHowToUse.Size = new Size(87, 20);
            lblHowToUse.TabIndex = 32;
            lblHowToUse.Text = "How to use:";
            lblHowToUse.Visible = false;
            // 
            // txtHowToUse
            // 
            txtHowToUse.Location = new Point(174, 797);
            txtHowToUse.Multiline = true;
            txtHowToUse.Name = "txtHowToUse";
            txtHowToUse.Size = new Size(239, 77);
            txtHowToUse.TabIndex = 33;
            txtHowToUse.Visible = false;
            // 
            // label8
            // 
            label8.AccessibleRole = AccessibleRole.ScrollBar;
            label8.AutoSize = true;
            label8.ForeColor = Color.DimGray;
            label8.Location = new Point(345, 416);
            label8.Name = "label8";
            label8.Size = new Size(68, 20);
            label8.TabIndex = 34;
            label8.Text = "Quantity:";
            // 
            // numericUpDownQuantity
            // 
            numericUpDownQuantity.Location = new Point(349, 458);
            numericUpDownQuantity.Name = "numericUpDownQuantity";
            numericUpDownQuantity.Size = new Size(64, 27);
            numericUpDownQuantity.TabIndex = 35;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(537, 167);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(307, 351);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 36;
            pictureBox1.TabStop = false;
            //pictureBox1.Click += pictureBox1_Click;
            // 
            // btnUploadPic
            // 
            btnUploadPic.BackColor = Color.LightPink;
            btnUploadPic.Font = new Font("Segoe UI", 10F);
            btnUploadPic.ForeColor = Color.White;
            btnUploadPic.Location = new Point(620, 566);
            btnUploadPic.Name = "btnUploadPic";
            btnUploadPic.Size = new Size(170, 44);
            btnUploadPic.TabIndex = 37;
            btnUploadPic.Text = "Upload";
            btnUploadPic.UseVisualStyleBackColor = false;
            btnUploadPic.Click += btnUploadPic_Click;
            // 
            // AddProduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(915, 1028);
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
            Controls.Add(radioButtonSkincare);
            Controls.Add(radioButtonMakeup);
            Controls.Add(txtPrice);
            Controls.Add(txtDescription);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(cbbCategory);
            Controls.Add(label3);
            Controls.Add(btnClosePage);
            Controls.Add(btnAddNewProduct);
            Controls.Add(txtNameProduct);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AddProduct";
            Text = "AddProduct";
            ((System.ComponentModel.ISupportInitialize)numericUpDownQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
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
        private RadioButton radioButtonMakeup;
        private RadioButton radioButtonSkincare;
        private Label lblColor;
        private Label lblFinishType;
        private Label lblCoverage;
        private TextBox txtColor;
        private ComboBox comboBoxFinishType;
        private ComboBox comboBoxCoverage;
        private Label lblSkinType;
        private ComboBox comboBoxSkinType;
        private Label lblHowToUse;
        private TextBox txtHowToUse;
        private Label label8;
        private NumericUpDown numericUpDownQuantity;
        private PictureBox pictureBox1;
        private Button btnUploadPic;
    }
}