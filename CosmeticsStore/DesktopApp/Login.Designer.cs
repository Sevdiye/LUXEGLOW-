namespace DesktopApp
{
    partial class Form1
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
            loginBtn = new Button();
            label1 = new Label();
            passwordThx = new TextBox();
            emailTxb = new TextBox();
            SuspendLayout();
            // 
            // loginBtn
            // 
            loginBtn.BackColor = Color.IndianRed;
            loginBtn.FlatStyle = FlatStyle.Flat;
            loginBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            loginBtn.ForeColor = Color.Snow;
            loginBtn.Location = new Point(769, 670);
            loginBtn.Margin = new Padding(2);
            loginBtn.Name = "loginBtn";
            loginBtn.Size = new Size(187, 43);
            loginBtn.TabIndex = 8;
            loginBtn.Text = "LOGIN";
            loginBtn.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 18F, FontStyle.Bold);
            label1.ForeColor = Color.IndianRed;
            label1.Location = new Point(821, 281);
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
            passwordThx.Location = new Point(749, 510);
            passwordThx.Margin = new Padding(2);
            passwordThx.Name = "passwordThx";
            passwordThx.PasswordChar = '*';
            passwordThx.PlaceholderText = "Password...";
            passwordThx.Size = new Size(244, 34);
            passwordThx.TabIndex = 7;
            // 
            // emailTxb
            // 
            emailTxb.BackColor = Color.FromArgb(255, 192, 192);
            emailTxb.Font = new Font("Segoe UI", 12F);
            emailTxb.Location = new Point(749, 415);
            emailTxb.Margin = new Padding(2);
            emailTxb.Name = "emailTxb";
            emailTxb.PlaceholderText = "Email...";
            emailTxb.Size = new Size(244, 34);
            emailTxb.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(1902, 1033);
            Controls.Add(loginBtn);
            Controls.Add(label1);
            Controls.Add(passwordThx);
            Controls.Add(emailTxb);
            Name = "Form1";
            ShowIcon = false;
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button loginBtn;
        private Label label1;
        private TextBox passwordThx;
        private TextBox emailTxb;
    }
}
