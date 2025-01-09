namespace DesktopApp
{
    partial class UsersPage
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
            pictureBox2 = new PictureBox();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            label2 = new Label();
            label3 = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            checkedListBoxUserRole = new CheckedListBox();
            label4 = new Label();
            cbSort = new ComboBox();
            panel2 = new Panel();
            label7 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkGray;
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(1, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1733, 128);
            panel1.TabIndex = 4;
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
            label1.Size = new Size(113, 57);
            label1.TabIndex = 0;
            label1.Text = "User";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(26, 226);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1043, 675);
            dataGridView1.TabIndex = 8;
           // dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(26, 176);
            label2.Name = "label2";
            label2.Size = new Size(103, 32);
            label2.TabIndex = 9;
            label2.Text = "All users";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(1130, 179);
            label3.Name = "label3";
            label3.Size = new Size(70, 28);
            label3.TabIndex = 10;
            label3.Text = "Search";
          //  label3.Click += label3_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(1130, 225);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(351, 27);
            txtSearch.TabIndex = 11;
            //txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.ControlDarkDark;
            btnSearch.Font = new Font("Segoe UI", 10F);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(1515, 216);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(105, 43);
            btnSearch.TabIndex = 12;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // checkedListBoxUserRole
            // 
            checkedListBoxUserRole.FormattingEnabled = true;
            checkedListBoxUserRole.Items.AddRange(new object[] { "Customer", "Admin" });
            checkedListBoxUserRole.Location = new Point(17, 133);
            checkedListBoxUserRole.Name = "checkedListBoxUserRole";
            checkedListBoxUserRole.Size = new Size(296, 70);
            checkedListBoxUserRole.TabIndex = 17;
            checkedListBoxUserRole.SelectedIndexChanged += checkedListBoxUserRole_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(17, 86);
            label4.Name = "label4";
            label4.Size = new Size(98, 28);
            label4.TabIndex = 16;
            label4.Text = "User Role:";
            // 
            // cbSort
            // 
            cbSort.FormattingEnabled = true;
            cbSort.Items.AddRange(new object[] { "ID asc", "ID desc", "First Name asc", "First Name desc", "Last Name asc", "Last Name desc", "Phone number asc", "Phone number desc", "Email asc", "Email desc", "Address asc", "Address desc" });
            cbSort.Location = new Point(127, 24);
            cbSort.Name = "cbSort";
            cbSort.Size = new Size(186, 28);
            cbSort.TabIndex = 14;
            cbSort.SelectedIndexChanged += cbSort_SelectedIndexChanged;
            // 
            // panel2
            // 
            panel2.BackColor = Color.WhiteSmoke;
            panel2.Controls.Add(label7);
            panel2.Controls.Add(checkedListBoxUserRole);
            panel2.Controls.Add(cbSort);
            panel2.Controls.Add(label4);
            panel2.Location = new Point(1130, 315);
            panel2.Name = "panel2";
            panel2.Size = new Size(351, 228);
            panel2.TabIndex = 24;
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
            // UsersPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(1715, 1049);
            Controls.Add(panel2);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "UsersPage";
            Text = "UsersPage";
            //Load += UsersPage_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox2;
        private Label label1;
        private DataGridView dataGridView1;
        private Label label2;
        private Label label3;
        private TextBox txtSearch;
        private Button btnSearch;
        private CheckedListBox checkedListBoxUserRole;
        private Label label4;
        private ComboBox cbSort;
        private Panel panel2;
        private Label label7;
    }
}