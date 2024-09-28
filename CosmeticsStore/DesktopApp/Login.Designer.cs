namespace DesktopApp
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            loginBtn = new Button();
            label1 = new Label();
            passwordThx = new TextBox();
            emailTxb = new TextBox();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            btnExit = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // loginBtn
            // 
            loginBtn.BackColor = Color.IndianRed;
            loginBtn.FlatStyle = FlatStyle.Flat;
            loginBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            loginBtn.ForeColor = Color.Snow;
            loginBtn.Location = new Point(779, 906);
            loginBtn.Margin = new Padding(2);
            loginBtn.Name = "loginBtn";
            loginBtn.Size = new Size(187, 43);
            loginBtn.TabIndex = 8;
            loginBtn.Text = "LOGIN";
            loginBtn.UseVisualStyleBackColor = false;
            loginBtn.Click += loginBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 18F, FontStyle.Bold);
            label1.ForeColor = Color.IndianRed;
            label1.Location = new Point(835, 278);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(95, 35);
            label1.TabIndex = 4;
            label1.Text = "Login";
            // 
            // passwordThx
            // 
            passwordThx.BackColor = Color.FromArgb(255, 192, 192);
            passwordThx.Font = new Font("Segoe UI", 12F);
            passwordThx.Location = new Point(686, 788);
            passwordThx.Margin = new Padding(2);
            passwordThx.Name = "passwordThx";
            passwordThx.PasswordChar = '*';
            passwordThx.PlaceholderText = "Password...";
            passwordThx.Size = new Size(381, 34);
            passwordThx.TabIndex = 7;
            // 
            // emailTxb
            // 
            emailTxb.BackColor = Color.FromArgb(255, 192, 192);
            emailTxb.Font = new Font("Segoe UI", 12F);
            emailTxb.Location = new Point(686, 703);
            emailTxb.Margin = new Padding(2);
            emailTxb.Name = "emailTxb";
            emailTxb.PlaceholderText = "Email...";
            emailTxb.Size = new Size(381, 34);
            emailTxb.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 25F, FontStyle.Bold);
            label2.ForeColor = Color.IndianRed;
            label2.Location = new Point(686, 130);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(470, 49);
            label2.TabIndex = 9;
            label2.Text = "Welcome to LuxeGlow";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(640, 278);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(460, 364);
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // btnExit
            // 
            btnExit.AccessibleDescription = "";
            btnExit.BackColor = Color.LightCoral;
            btnExit.Font = new Font("Segoe UI", 20F);
            btnExit.ForeColor = Color.Maroon;
            btnExit.Location = new Point(1769, 39);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(70, 63);
            btnExit.TabIndex = 11;
            btnExit.Text = "X";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(1875, 1033);
            Controls.Add(btnExit);
            Controls.Add(label2);
            Controls.Add(loginBtn);
            Controls.Add(label1);
            Controls.Add(passwordThx);
            Controls.Add(emailTxb);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Login";
            ShowIcon = false;
            Text = "Login";
            WindowState = FormWindowState.Maximized;
            Load += Login_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button loginBtn;
        private Label label1;
        private TextBox passwordThx;
        private TextBox emailTxb;
        private Label label2;
        private PictureBox pictureBox1;
        private Button btnExit;
    }
}
