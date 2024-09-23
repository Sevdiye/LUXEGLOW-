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
            btnExit = new Button();
            pictureBox1 = new PictureBox();
            btnOrderPage = new Button();
            btnProductPage = new Button();
            btnUserPage = new Button();
            btnCloseApp = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnExit
            // 
            btnExit.AccessibleDescription = "";
            btnExit.BackColor = Color.LightCoral;
            btnExit.Font = new Font("Segoe UI", 20F);
            btnExit.ForeColor = Color.Maroon;
            btnExit.Location = new Point(1793, 21);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(70, 63);
            btnExit.TabIndex = 12;
            btnExit.Text = "X";
            btnExit.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(1, -21);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(195, 187);
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // btnOrderPage
            // 
            btnOrderPage.BackColor = Color.Salmon;
            btnOrderPage.Font = new Font("Segoe UI", 14F);
            btnOrderPage.ForeColor = Color.Maroon;
            btnOrderPage.Location = new Point(1, 172);
            btnOrderPage.Name = "btnOrderPage";
            btnOrderPage.Size = new Size(195, 144);
            btnOrderPage.TabIndex = 14;
            btnOrderPage.Text = "Orders";
            btnOrderPage.UseVisualStyleBackColor = false;
            // 
            // btnProductPage
            // 
            btnProductPage.BackColor = Color.Salmon;
            btnProductPage.Font = new Font("Segoe UI", 14F);
            btnProductPage.ForeColor = Color.Maroon;
            btnProductPage.Location = new Point(1, 322);
            btnProductPage.Name = "btnProductPage";
            btnProductPage.Size = new Size(195, 144);
            btnProductPage.TabIndex = 15;
            btnProductPage.Text = "Products";
            btnProductPage.UseVisualStyleBackColor = false;
            // 
            // btnUserPage
            // 
            btnUserPage.BackColor = Color.Salmon;
            btnUserPage.Font = new Font("Segoe UI", 14F);
            btnUserPage.ForeColor = Color.Maroon;
            btnUserPage.Location = new Point(1, 472);
            btnUserPage.Name = "btnUserPage";
            btnUserPage.Size = new Size(195, 144);
            btnUserPage.TabIndex = 16;
            btnUserPage.Text = "Users";
            btnUserPage.UseVisualStyleBackColor = false;
            // 
            // btnCloseApp
            // 
            btnCloseApp.AccessibleDescription = "";
            btnCloseApp.BackColor = Color.Salmon;
            btnCloseApp.Font = new Font("Segoe UI", 10F);
            btnCloseApp.ForeColor = Color.Maroon;
            btnCloseApp.Location = new Point(12, 837);
            btnCloseApp.Name = "btnCloseApp";
            btnCloseApp.Size = new Size(156, 51);
            btnCloseApp.TabIndex = 14;
            btnCloseApp.Text = "Logout";
            btnCloseApp.UseVisualStyleBackColor = false;
            btnCloseApp.Click += btnCloseApp_Click;
            // 
            // HomePage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(1600, 900);
            Controls.Add(btnCloseApp);
            Controls.Add(btnUserPage);
            Controls.Add(btnProductPage);
            Controls.Add(btnOrderPage);
            Controls.Add(pictureBox1);
            Controls.Add(btnExit);
            FormBorderStyle = FormBorderStyle.None;
            Name = "HomePage";
            Text = "HomePage";
            Load += HomePage_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnExit;
        private PictureBox pictureBox1;
        private Button btnOrderPage;
        private Button btnProductPage;
        private Button btnUserPage;
        private Button btnCloseApp;
    }
}