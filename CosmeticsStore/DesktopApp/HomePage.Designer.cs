namespace DesktopApp
{
    partial class HomePage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HomePage));
            pictureBox1 = new PictureBox();
            btnOrderPage = new Button();
            btnProductPage = new Button();
            btnUserPage = new Button();
            btnCloseApp = new Button();
            btnReviewPage = new Button();
            btnCategoryPage = new Button();
            panelLeft = new Panel();
            btnHomePage = new Button();
            panelCentral = new Panel();
            label2 = new Label();
            panel1 = new Panel();
            pictureBox2 = new PictureBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelLeft.SuspendLayout();
            panelCentral.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.PaleVioletRed;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(1, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(195, 187);
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // btnOrderPage
            // 
            btnOrderPage.BackColor = Color.MistyRose;
            btnOrderPage.Font = new Font("Segoe UI", 14F);
            btnOrderPage.ForeColor = Color.Maroon;
            btnOrderPage.Location = new Point(13, 587);
            btnOrderPage.Name = "btnOrderPage";
            btnOrderPage.Size = new Size(178, 80);
            btnOrderPage.TabIndex = 14;
            btnOrderPage.Text = "Order";
            btnOrderPage.UseVisualStyleBackColor = false;
            btnOrderPage.Click += btnOrderPage_Click;
            // 
            // btnProductPage
            // 
            btnProductPage.BackColor = Color.MistyRose;
            btnProductPage.Font = new Font("Segoe UI", 14F);
            btnProductPage.ForeColor = Color.DarkRed;
            btnProductPage.Location = new Point(12, 346);
            btnProductPage.Name = "btnProductPage";
            btnProductPage.Size = new Size(178, 80);
            btnProductPage.TabIndex = 15;
            btnProductPage.Text = "Product";
            btnProductPage.UseVisualStyleBackColor = false;
            btnProductPage.Click += btnProductPage_Click;
            // 
            // btnUserPage
            // 
            btnUserPage.BackColor = Color.MistyRose;
            btnUserPage.Font = new Font("Segoe UI", 14F);
            btnUserPage.ForeColor = Color.Maroon;
            btnUserPage.Location = new Point(13, 464);
            btnUserPage.Name = "btnUserPage";
            btnUserPage.Size = new Size(178, 80);
            btnUserPage.TabIndex = 16;
            btnUserPage.Text = "User";
            btnUserPage.UseVisualStyleBackColor = false;
            btnUserPage.Click += btnUserPage_Click;
            // 
            // btnCloseApp
            // 
            btnCloseApp.AccessibleDescription = "";
            btnCloseApp.BackColor = Color.LightPink;
            btnCloseApp.Font = new Font("Segoe UI", 10F);
            btnCloseApp.ForeColor = Color.White;
            btnCloseApp.Location = new Point(23, 1003);
            btnCloseApp.Name = "btnCloseApp";
            btnCloseApp.Size = new Size(156, 51);
            btnCloseApp.TabIndex = 14;
            btnCloseApp.Text = "Logout";
            btnCloseApp.UseVisualStyleBackColor = false;
            btnCloseApp.Click += btnCloseApp_Click;
            // 
            // btnReviewPage
            // 
            btnReviewPage.BackColor = Color.MistyRose;
            btnReviewPage.Font = new Font("Segoe UI", 14F);
            btnReviewPage.ForeColor = Color.Maroon;
            btnReviewPage.Location = new Point(12, 839);
            btnReviewPage.Name = "btnReviewPage";
            btnReviewPage.Size = new Size(177, 80);
            btnReviewPage.TabIndex = 17;
            btnReviewPage.Text = "Review";
            btnReviewPage.UseVisualStyleBackColor = false;
            // 
            // btnCategoryPage
            // 
            btnCategoryPage.BackColor = Color.MistyRose;
            btnCategoryPage.Font = new Font("Segoe UI", 14F);
            btnCategoryPage.ForeColor = Color.Maroon;
            btnCategoryPage.Location = new Point(12, 706);
            btnCategoryPage.Name = "btnCategoryPage";
            btnCategoryPage.Size = new Size(178, 80);
            btnCategoryPage.TabIndex = 18;
            btnCategoryPage.Text = "Category";
            btnCategoryPage.UseVisualStyleBackColor = false;
            btnCategoryPage.Click += btnCategoryPage_Click;
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.PaleVioletRed;
            panelLeft.Controls.Add(btnHomePage);
            panelLeft.Controls.Add(btnCategoryPage);
            panelLeft.Controls.Add(btnCloseApp);
            panelLeft.Controls.Add(btnReviewPage);
            panelLeft.Controls.Add(btnOrderPage);
            panelLeft.Controls.Add(btnProductPage);
            panelLeft.Controls.Add(btnUserPage);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 0);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(205, 1077);
            panelLeft.TabIndex = 19;
            // 
            // btnHomePage
            // 
            btnHomePage.BackColor = Color.MistyRose;
            btnHomePage.Font = new Font("Segoe UI", 14F);
            btnHomePage.ForeColor = Color.Maroon;
            btnHomePage.Location = new Point(13, 228);
            btnHomePage.Name = "btnHomePage";
            btnHomePage.Size = new Size(178, 80);
            btnHomePage.TabIndex = 19;
            btnHomePage.Text = "Home";
            btnHomePage.UseVisualStyleBackColor = false;
            btnHomePage.Click += btnHomePage_Click;
            // 
            // panelCentral
            // 
            panelCentral.Controls.Add(label2);
            panelCentral.Controls.Add(panel1);
            panelCentral.Dock = DockStyle.Fill;
            panelCentral.Location = new Point(205, 0);
            panelCentral.Name = "panelCentral";
            panelCentral.Size = new Size(1672, 1077);
            panelCentral.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(75, 179);
            label2.Name = "label2";
            label2.Size = new Size(47, 20);
            label2.TabIndex = 3;
            label2.Text = "home";
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkGray;
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1733, 128);
            panel1.TabIndex = 2;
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
            label1.Size = new Size(144, 57);
            label1.TabIndex = 0;
            label1.Text = "Home";
            // 
            // HomePage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(1877, 1077);
            Controls.Add(panelCentral);
            Controls.Add(pictureBox1);
            Controls.Add(panelLeft);
            FormBorderStyle = FormBorderStyle.None;
            Name = "HomePage";
            Text = "5";
            WindowState = FormWindowState.Maximized;
            Load += HomePage_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelLeft.ResumeLayout(false);
            panelCentral.ResumeLayout(false);
            panelCentral.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private PictureBox pictureBox1;
        private Button btnOrderPage;
        private Button btnProductPage;
        private Button btnUserPage;
        private Button btnCloseApp;
        private Button btnReviewPage;
        private Button btnCategoryPage;
        private Panel panelLeft;
        private Panel panelCentral;
        private Button btnHomePage;
        private Panel panel1;
        private PictureBox pictureBox2;
        private Label label1;
        private Label label2;
    }
}