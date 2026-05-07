namespace App.WindowsApp.Views
{
    partial class ProductsView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductsView));
            toolStrip1 = new ToolStrip();
            tblpproductview = new TableLayoutPanel();
            cmbCategory = new ComboBox();
            textBox2 = new TextBox();
            lblsearch = new Label();
            lblCategory = new Label();
            lblstockstatus = new Label();
            cmbStockStatus = new ComboBox();
            dgvproductview = new DataGridView();
            ColId = new DataGridViewTextBoxColumn();
            Colname = new DataGridViewTextBoxColumn();
            Colcategory = new DataGridViewTextBoxColumn();
            Colprice = new DataGridViewTextBoxColumn();
            Colstock = new DataGridViewTextBoxColumn();
            Colstatus = new DataGridViewTextBoxColumn();
            toolStripButton1 = new ToolStripButton();
            tsleadd = new ToolStripLabel();
            toolStripButton2 = new ToolStripButton();
            tslpedit = new ToolStripLabel();
            toolStripButton3 = new ToolStripButton();
            tslview = new ToolStripLabel();
            toolStripButton5 = new ToolStripButton();
            tsldelete = new ToolStripLabel();
            toolStripSeparator1 = new ToolStripSeparator();
            toolStripButton4 = new ToolStripButton();
            tslrefresh = new ToolStripLabel();
            toolStrip2 = new ToolStrip();
            tblpproductview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvproductview).BeginInit();
            toolStrip2.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(798, 25);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // tblpproductview
            // 
            tblpproductview.ColumnCount = 3;
            tblpproductview.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tblpproductview.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tblpproductview.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tblpproductview.Controls.Add(cmbCategory, 1, 1);
            tblpproductview.Controls.Add(textBox2, 0, 1);
            tblpproductview.Controls.Add(lblsearch, 0, 0);
            tblpproductview.Controls.Add(lblCategory, 1, 0);
            tblpproductview.Controls.Add(lblstockstatus, 2, 0);
            tblpproductview.Controls.Add(cmbStockStatus, 2, 1);
            tblpproductview.Dock = DockStyle.Top;
            tblpproductview.Location = new Point(0, 50);
            tblpproductview.Name = "tblpproductview";
            tblpproductview.RowCount = 2;
            tblpproductview.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblpproductview.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblpproductview.Size = new Size(798, 100);
            tblpproductview.TabIndex = 2;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(268, 53);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(259, 23);
            cmbCategory.TabIndex = 6;
            // 
            // textBox2
            // 
            textBox2.Dock = DockStyle.Fill;
            textBox2.Location = new Point(3, 53);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(259, 23);
            textBox2.TabIndex = 4;
            // 
            // lblsearch
            // 
            lblsearch.AutoSize = true;
            lblsearch.Location = new Point(3, 0);
            lblsearch.Name = "lblsearch";
            lblsearch.Size = new Size(42, 15);
            lblsearch.TabIndex = 2;
            lblsearch.Text = "Search";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(268, 0);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(55, 15);
            lblCategory.TabIndex = 0;
            lblCategory.Text = "Category";
            // 
            // lblstockstatus
            // 
            lblstockstatus.AutoSize = true;
            lblstockstatus.Location = new Point(533, 0);
            lblstockstatus.Name = "lblstockstatus";
            lblstockstatus.Size = new Size(71, 15);
            lblstockstatus.TabIndex = 1;
            lblstockstatus.Text = "Stock Status";
            // 
            // cmbStockStatus
            // 
            cmbStockStatus.FormattingEnabled = true;
            cmbStockStatus.Location = new Point(533, 53);
            cmbStockStatus.Name = "cmbStockStatus";
            cmbStockStatus.Size = new Size(262, 23);
            cmbStockStatus.TabIndex = 5;
            // 
            // dgvproductview
            // 
            dgvproductview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvproductview.BackgroundColor = Color.White;
            dgvproductview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvproductview.Columns.AddRange(new DataGridViewColumn[] { ColId, Colname, Colcategory, Colprice, Colstock, Colstatus });
            dgvproductview.Dock = DockStyle.Fill;
            dgvproductview.Location = new Point(0, 150);
            dgvproductview.MultiSelect = false;
            dgvproductview.Name = "dgvproductview";
            dgvproductview.ReadOnly = true;
            dgvproductview.RowHeadersVisible = false;
            dgvproductview.Size = new Size(798, 244);
            dgvproductview.TabIndex = 3;
            // 
            // ColId
            // 
            ColId.HeaderText = "ID";
            ColId.Name = "ColId";
            ColId.ReadOnly = true;
            // 
            // Colname
            // 
            Colname.HeaderText = "Name";
            Colname.Name = "Colname";
            Colname.ReadOnly = true;
            // 
            // Colcategory
            // 
            Colcategory.HeaderText = "Category";
            Colcategory.Name = "Colcategory";
            Colcategory.ReadOnly = true;
            // 
            // Colprice
            // 
            Colprice.HeaderText = "Price";
            Colprice.Name = "Colprice";
            Colprice.ReadOnly = true;
            // 
            // Colstock
            // 
            Colstock.HeaderText = "Stock";
            Colstock.Name = "Colstock";
            Colstock.ReadOnly = true;
            // 
            // Colstatus
            // 
            Colstatus.HeaderText = "Status";
            Colstatus.Name = "Colstatus";
            Colstatus.ReadOnly = true;
            // 
            // toolStripButton1
            // 
            toolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton1.Image = (Image)resources.GetObject("toolStripButton1.Image");
            toolStripButton1.ImageTransparentColor = Color.Magenta;
            toolStripButton1.Name = "toolStripButton1";
            toolStripButton1.Size = new Size(23, 22);
            toolStripButton1.Text = "toolStripButton1";
            // 
            // tsleadd
            // 
            tsleadd.Name = "tsleadd";
            tsleadd.Size = new Size(29, 22);
            tsleadd.Text = "Add";
            // 
            // toolStripButton2
            // 
            toolStripButton2.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton2.Image = (Image)resources.GetObject("toolStripButton2.Image");
            toolStripButton2.ImageTransparentColor = Color.Magenta;
            toolStripButton2.Name = "toolStripButton2";
            toolStripButton2.Size = new Size(23, 22);
            toolStripButton2.Text = "toolStripButton2";
            toolStripButton2.Click += toolStripButton2_Click;
            // 
            // tslpedit
            // 
            tslpedit.Name = "tslpedit";
            tslpedit.Size = new Size(27, 22);
            tslpedit.Text = "Edit";
            // 
            // toolStripButton3
            // 
            toolStripButton3.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton3.Image = (Image)resources.GetObject("toolStripButton3.Image");
            toolStripButton3.ImageTransparentColor = Color.Magenta;
            toolStripButton3.Name = "toolStripButton3";
            toolStripButton3.Size = new Size(23, 22);
            toolStripButton3.Text = "toolStripButton3";
            // 
            // tslview
            // 
            tslview.Name = "tslview";
            tslview.Size = new Size(32, 22);
            tslview.Text = "View";
            // 
            // toolStripButton5
            // 
            toolStripButton5.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton5.Image = (Image)resources.GetObject("toolStripButton5.Image");
            toolStripButton5.ImageTransparentColor = Color.Magenta;
            toolStripButton5.Name = "toolStripButton5";
            toolStripButton5.Size = new Size(23, 22);
            toolStripButton5.Text = "toolStripButton5";
            // 
            // tsldelete
            // 
            tsldelete.Name = "tsldelete";
            tsldelete.Size = new Size(40, 22);
            tsldelete.Text = "Delete";
            tsldelete.Click += toolStripLabel4_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 25);
            // 
            // toolStripButton4
            // 
            toolStripButton4.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton4.Image = (Image)resources.GetObject("toolStripButton4.Image");
            toolStripButton4.ImageTransparentColor = Color.Magenta;
            toolStripButton4.Name = "toolStripButton4";
            toolStripButton4.Size = new Size(23, 22);
            toolStripButton4.Text = "toolStripButton4";
            // 
            // tslrefresh
            // 
            tslrefresh.Name = "tslrefresh";
            tslrefresh.Size = new Size(46, 22);
            tslrefresh.Text = "Refresh";
            // 
            // toolStrip2
            // 
            toolStrip2.BackColor = Color.White;
            toolStrip2.Items.AddRange(new ToolStripItem[] { toolStripButton1, tsleadd, toolStripButton2, tslpedit, toolStripButton3, tslview, toolStripButton5, tsldelete, toolStripSeparator1, toolStripButton4, tslrefresh });
            toolStrip2.Location = new Point(0, 25);
            toolStrip2.Name = "toolStrip2";
            toolStrip2.Size = new Size(798, 25);
            toolStrip2.TabIndex = 1;
            toolStrip2.Text = "toolStrip2";
            // 
            // ProductsView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvproductview);
            Controls.Add(tblpproductview);
            Controls.Add(toolStrip2);
            Controls.Add(toolStrip1);
            Name = "ProductsView";
            Size = new Size(798, 394);
            tblpproductview.ResumeLayout(false);
            tblpproductview.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvproductview).EndInit();
            toolStrip2.ResumeLayout(false);
            toolStrip2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private TableLayoutPanel tblpproductview;
        private DataGridView dgvproductview;
        private Label lblsearch;
        private Label lblCategory;
        private Label lblstockstatus;
        private TextBox textBox2;
        private ComboBox cmbStockStatus;
        private ComboBox cmbCategory;
        private DataGridViewTextBoxColumn ColId;
        private DataGridViewTextBoxColumn Colname;
        private DataGridViewTextBoxColumn Colcategory;
        private DataGridViewTextBoxColumn Colprice;
        private DataGridViewTextBoxColumn Colstock;
        private DataGridViewTextBoxColumn Colstatus;
        private ToolStripButton toolStripButton1;
        private ToolStripLabel tsleadd;
        private ToolStripButton toolStripButton2;
        private ToolStripLabel tslpedit;
        private ToolStripButton toolStripButton3;
        private ToolStripLabel tslview;
        private ToolStripButton toolStripButton5;
        private ToolStripLabel tsldelete;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton toolStripButton4;
        private ToolStripLabel tslrefresh;
        private ToolStrip toolStrip2;
    }
}
