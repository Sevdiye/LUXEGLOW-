namespace DesktopApp
{
    partial class OrderPage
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
            label2 = new Label();
            dataGridViewOrders = new DataGridView();
            btnUpdateStatus = new Button();
            checkedListBoxOrderStatus = new CheckedListBox();
            label4 = new Label();
            label8 = new Label();
            panel2 = new Panel();
            cbSort = new ComboBox();
            label7 = new Label();
            btnSearch = new Button();
            txtSearch = new TextBox();
            label3 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOrders).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkGray;
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1733, 128);
            panel1.TabIndex = 5;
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
            label1.Size = new Size(140, 57);
            label1.TabIndex = 0;
            label1.Text = "Order";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(68, 296);
            label2.Name = "label2";
            label2.Size = new Size(115, 32);
            label2.TabIndex = 7;
            label2.Text = "All orders";
            // 
            // dataGridViewOrders
            // 
            dataGridViewOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOrders.Location = new Point(68, 342);
            dataGridViewOrders.Name = "dataGridViewOrders";
            dataGridViewOrders.RowHeadersWidth = 51;
            dataGridViewOrders.Size = new Size(962, 613);
            dataGridViewOrders.TabIndex = 6;
            // 
            // btnUpdateStatus
            // 
            btnUpdateStatus.BackColor = Color.PaleVioletRed;
            btnUpdateStatus.Font = new Font("Segoe UI", 14F);
            btnUpdateStatus.ForeColor = Color.White;
            btnUpdateStatus.Location = new Point(68, 177);
            btnUpdateStatus.Name = "btnUpdateStatus";
            btnUpdateStatus.Size = new Size(257, 58);
            btnUpdateStatus.TabIndex = 8;
            btnUpdateStatus.Text = "Update order status";
            btnUpdateStatus.UseVisualStyleBackColor = false;
            btnUpdateStatus.Click += btnUpdateStatus_Click;
            // 
            // checkedListBoxOrderStatus
            // 
            checkedListBoxOrderStatus.FormattingEnabled = true;
            checkedListBoxOrderStatus.Location = new Point(17, 124);
            checkedListBoxOrderStatus.Name = "checkedListBoxOrderStatus";
            checkedListBoxOrderStatus.Size = new Size(296, 180);
            checkedListBoxOrderStatus.TabIndex = 21;
            checkedListBoxOrderStatus.SelectedIndexChanged += checkedListBoxOrderStatus_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(17, 93);
            label4.Name = "label4";
            label4.Size = new Size(125, 28);
            label4.TabIndex = 20;
            label4.Text = "Order Status:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 8F);
            label8.Location = new Point(85, 248);
            label8.Name = "label8";
            label8.Size = new Size(225, 19);
            label8.TabIndex = 25;
            label8.Text = "Select an order an update its status";
            // 
            // panel2
            // 
            panel2.BackColor = Color.WhiteSmoke;
            panel2.Controls.Add(cbSort);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(checkedListBoxOrderStatus);
            panel2.Location = new Point(1096, 342);
            panel2.Name = "panel2";
            panel2.Size = new Size(351, 337);
            panel2.TabIndex = 29;
            // 
            // cbSort
            // 
            cbSort.FormattingEnabled = true;
            cbSort.Items.AddRange(new object[] { "ID asc", "ID desc", "User ID asc", "User ID desc", "Order Date asc", "Order Date desc", "Total Price asc ", "Total Price desc", "Address asc", "Address desc " });
            cbSort.Location = new Point(129, 24);
            cbSort.Name = "cbSort";
            cbSort.Size = new Size(169, 28);
            cbSort.TabIndex = 22;
            cbSort.SelectedIndexChanged += cbSort_SelectedIndexChanged;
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
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.ControlDarkDark;
            btnSearch.Font = new Font("Segoe UI", 10F);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(1489, 201);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(105, 43);
            btnSearch.TabIndex = 32;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(1096, 217);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(351, 27);
            txtSearch.TabIndex = 31;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(1096, 177);
            label3.Name = "label3";
            label3.Size = new Size(70, 28);
            label3.TabIndex = 30;
            label3.Text = "Search";
            // 
            // OrderPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(1715, 1049);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(label3);
            Controls.Add(panel2);
            Controls.Add(label8);
            Controls.Add(btnUpdateStatus);
            Controls.Add(label2);
            Controls.Add(dataGridViewOrders);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "OrderPage";
            Text = "OrderPage";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOrders).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox2;
        private Label label1;
        private Label label2;
        private DataGridView dataGridViewOrders;
        private Button btnUpdateStatus;
        private CheckedListBox checkedListBoxOrderStatus;
        private Label label4;
        private Label label8;
        private Panel panel2;
        private ComboBox cbSort;
        private Label label7;
        private Button btnSearch;
        private TextBox txtSearch;
        private Label label3;
    }
}