namespace App.WindowsApp.Views
{
    partial class DasboardView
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ListViewItem listViewItem1 = new ListViewItem(new string[] { "Notebook", "5", "50", "" }, -1);
            ListViewItem listViewItem2 = new ListViewItem(new string[] { "HeadPhone", "10" }, -1);
            ListViewItem listViewItem3 = new ListViewItem("MS-2010");
            ListViewItem listViewItem4 = new ListViewItem(new string[] { "Ms-2021", "MS-2010", "Aslam", "20000", "pending" }, -1);
            ListViewItem listViewItem5 = new ListViewItem("MS-2011");
            pnldashboard = new Panel();
            tableLayoutPanel2 = new TableLayoutPanel();
            panel4 = new Panel();
            lststock = new ListView();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            label1 = new Label();
            panel5 = new Panel();
            lstrecentorder = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            lblorder = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel3 = new Panel();
            lblsalesv = new Label();
            lblsalesT = new Label();
            panel1 = new Panel();
            lblordersV = new Label();
            lblordersT = new Label();
            panel2 = new Panel();
            lblRevenueV = new Label();
            lblRevenueT = new Label();
            pnldashboard.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel3.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // pnldashboard
            // 
            pnldashboard.Controls.Add(tableLayoutPanel2);
            pnldashboard.Controls.Add(tableLayoutPanel1);
            pnldashboard.Dock = DockStyle.Fill;
            pnldashboard.Location = new Point(0, 0);
            pnldashboard.Name = "pnldashboard";
            pnldashboard.Size = new Size(785, 357);
            pnldashboard.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(panel4, 0, 0);
            tableLayoutPanel2.Controls.Add(panel5, 0, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(0, 100);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(785, 257);
            tableLayoutPanel2.TabIndex = 2;
            // 
            // panel4
            // 
            panel4.Controls.Add(lststock);
            panel4.Controls.Add(label1);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(3, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(779, 122);
            panel4.TabIndex = 0;
            // 
            // lststock
            // 
            lststock.Columns.AddRange(new ColumnHeader[] { columnHeader5, columnHeader6 });
            lststock.Dock = DockStyle.Fill;
            lststock.FullRowSelect = true;
            lststock.GridLines = true;
            lststock.Items.AddRange(new ListViewItem[] { listViewItem1, listViewItem2 });
            lststock.Location = new Point(0, 15);
            lststock.Name = "lststock";
            lststock.Size = new Size(779, 107);
            lststock.TabIndex = 1;
            lststock.UseCompatibleStateImageBehavior = false;
            lststock.View = View.Details;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Product";
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "Stock";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Top;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(61, 15);
            label1.TabIndex = 0;
            label1.Text = "Low Stock";
            // 
            // panel5
            // 
            panel5.Controls.Add(lstrecentorder);
            panel5.Controls.Add(lblorder);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(3, 131);
            panel5.Name = "panel5";
            panel5.Size = new Size(779, 123);
            panel5.TabIndex = 1;
            // 
            // lstrecentorder
            // 
            lstrecentorder.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4 });
            lstrecentorder.Dock = DockStyle.Fill;
            lstrecentorder.FullRowSelect = true;
            lstrecentorder.GridLines = true;
            lstrecentorder.Items.AddRange(new ListViewItem[] { listViewItem3, listViewItem4, listViewItem5 });
            lstrecentorder.Location = new Point(0, 15);
            lstrecentorder.Name = "lstrecentorder";
            lstrecentorder.Size = new Size(779, 108);
            lstrecentorder.TabIndex = 1;
            lstrecentorder.UseCompatibleStateImageBehavior = false;
            lstrecentorder.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "OrderId";
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Customer";
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Total";
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Status";
            // 
            // lblorder
            // 
            lblorder.AutoSize = true;
            lblorder.Dock = DockStyle.Top;
            lblorder.Location = new Point(0, 0);
            lblorder.Name = "lblorder";
            lblorder.Size = new Size(81, 15);
            lblorder.TabIndex = 0;
            lblorder.Text = "Recent Orders";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tableLayoutPanel1.Controls.Add(panel3, 0, 0);
            tableLayoutPanel1.Controls.Add(panel1, 1, 0);
            tableLayoutPanel1.Controls.Add(panel2, 2, 0);
            tableLayoutPanel1.Dock = DockStyle.Top;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(785, 100);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(lblsalesv);
            panel3.Controls.Add(lblsalesT);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(3, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(253, 94);
            panel3.TabIndex = 2;
            // 
            // lblsalesv
            // 
            lblsalesv.AutoSize = true;
            lblsalesv.Location = new Point(150, 39);
            lblsalesv.Name = "lblsalesv";
            lblsalesv.Size = new Size(25, 15);
            lblsalesv.TabIndex = 2;
            lblsalesv.Text = "168";
            // 
            // lblsalesT
            // 
            lblsalesT.AutoSize = true;
            lblsalesT.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblsalesT.Location = new Point(58, 39);
            lblsalesT.Name = "lblsalesT";
            lblsalesT.Size = new Size(35, 15);
            lblsalesT.TabIndex = 1;
            lblsalesT.Text = "Sales";
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblordersV);
            panel1.Controls.Add(lblordersT);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(262, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(253, 94);
            panel1.TabIndex = 0;
            // 
            // lblordersV
            // 
            lblordersV.AutoSize = true;
            lblordersV.Location = new Point(153, 36);
            lblordersV.Name = "lblordersV";
            lblordersV.Size = new Size(19, 15);
            lblordersV.TabIndex = 1;
            lblordersV.Text = "32";
            // 
            // lblordersT
            // 
            lblordersT.AutoSize = true;
            lblordersT.Location = new Point(65, 36);
            lblordersT.Name = "lblordersT";
            lblordersT.Size = new Size(42, 15);
            lblordersT.TabIndex = 0;
            lblordersT.Text = "Orders";
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(lblRevenueV);
            panel2.Controls.Add(lblRevenueT);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(521, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(261, 94);
            panel2.TabIndex = 1;
            // 
            // lblRevenueV
            // 
            lblRevenueV.AutoSize = true;
            lblRevenueV.Location = new Point(134, 36);
            lblRevenueV.Name = "lblRevenueV";
            lblRevenueV.Size = new Size(61, 15);
            lblRevenueV.TabIndex = 1;
            lblRevenueV.Text = "37,000PKR";
            // 
            // lblRevenueT
            // 
            lblRevenueT.AutoSize = true;
            lblRevenueT.Location = new Point(17, 32);
            lblRevenueT.Name = "lblRevenueT";
            lblRevenueT.Size = new Size(52, 15);
            lblRevenueT.TabIndex = 0;
            lblRevenueT.Text = "Revenue";
            // 
            // DasboardView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnldashboard);
            Name = "DasboardView";
            Size = new Size(785, 357);
            pnldashboard.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnldashboard;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel3;
        private Panel panel1;
        private Panel panel2;
        private Label lblsalesv;
        private Label lblsalesT;
        private Label lblordersV;
        private Label lblordersT;
        private Label lblRevenueV;
        private Label lblRevenueT;
        private TableLayoutPanel tableLayoutPanel2;
        private Panel panel4;
        private Label label1;
        private Panel panel5;
        private Label lblorder;
        private ListView lststock;
        private ListView lstrecentorder;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
    }
}
