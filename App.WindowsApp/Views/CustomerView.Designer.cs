namespace App.WindowsApp.Views
{
    partial class CustomerView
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
            tableLayoutPanel1 = new TableLayoutPanel();
            tspcommands = new ToolStrip();
            tsbadd = new ToolStripButton();
            tsladd = new ToolStripLabel();
            tsbediit = new ToolStripButton();
            tsledit = new ToolStripLabel();
            tsbvieww = new ToolStripButton();
            tslview = new ToolStripLabel();
            tsbdelete = new ToolStripButton();
            tsldelete = new ToolStripLabel();
            toolStripSeparator1 = new ToolStripSeparator();
            tsbrefressh = new ToolStripButton();
            tslrefresh = new ToolStripLabel();
            flpsearch = new FlowLayoutPanel();
            lblsearch = new Label();
            txbsearch = new TextBox();
            lblcount = new Label();
            pnlcustomerdata = new Panel();
            dgvCustomers = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            ColName = new DataGridViewTextBoxColumn();
            ColPhone = new DataGridViewTextBoxColumn();
            ColEmail = new DataGridViewTextBoxColumn();
            ColAddress = new DataGridViewTextBoxColumn();
            tableLayoutPanel1.SuspendLayout();
            tspcommands.SuspendLayout();
            flpsearch.SuspendLayout();
            pnlcustomerdata.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.White;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(tspcommands, 0, 0);
            tableLayoutPanel1.Controls.Add(flpsearch, 0, 1);
            tableLayoutPanel1.Controls.Add(pnlcustomerdata, 0, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.91022F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 8.550663F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 76.5391159F));
            tableLayoutPanel1.Size = new Size(706, 407);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // tspcommands
            // 
            tspcommands.BackColor = Color.White;
            tspcommands.Items.AddRange(new ToolStripItem[] { tsbadd, tsladd, tsbediit, tsledit, tsbvieww, tslview, tsbdelete, tsldelete, toolStripSeparator1, tsbrefressh, tslrefresh });
            tspcommands.Location = new Point(0, 0);
            tspcommands.Name = "tspcommands";
            tspcommands.Size = new Size(706, 25);
            tspcommands.TabIndex = 0;
            tspcommands.Text = "toolStrip1";
            // 
            // tsbadd
            // 
            tsbadd.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbadd.Image = Properties.Resources.more__1_;
            tsbadd.ImageTransparentColor = Color.Magenta;
            tsbadd.Name = "tsbadd";
            tsbadd.Size = new Size(23, 22);
            tsbadd.Text = "Add";
            tsbadd.Click += tsbadd_Click;
            // 
            // tsladd
            // 
            tsladd.Name = "tsladd";
            tsladd.Size = new Size(29, 22);
            tsladd.Text = "Add";
            // 
            // tsbediit
            // 
            tsbediit.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbediit.Image = Properties.Resources.edit;
            tsbediit.ImageTransparentColor = Color.Magenta;
            tsbediit.Name = "tsbediit";
            tsbediit.Size = new Size(23, 22);
            tsbediit.Text = "toolStripButton3";
            // 
            // tsledit
            // 
            tsledit.Name = "tsledit";
            tsledit.Size = new Size(27, 22);
            tsledit.Text = "Edit";
            // 
            // tsbvieww
            // 
            tsbvieww.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbvieww.Image = Properties.Resources.visibility;
            tsbvieww.ImageTransparentColor = Color.Magenta;
            tsbvieww.Name = "tsbvieww";
            tsbvieww.Size = new Size(23, 22);
            tsbvieww.Text = "toolStripButton5";
            tsbvieww.Click += tsbvieww_Click;
            // 
            // tslview
            // 
            tslview.Name = "tslview";
            tslview.Size = new Size(0, 22);
            // 
            // tsbdelete
            // 
            tsbdelete.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbdelete.Image = Properties.Resources.bin;
            tsbdelete.ImageTransparentColor = Color.Magenta;
            tsbdelete.Name = "tsbdelete";
            tsbdelete.Size = new Size(23, 22);
            tsbdelete.Text = "toolStripButton4";
            tsbdelete.Click += tsbdelete_Click;
            // 
            // tsldelete
            // 
            tsldelete.Name = "tsldelete";
            tsldelete.Size = new Size(40, 22);
            tsldelete.Text = "Delete";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 25);
            // 
            // tsbrefressh
            // 
            tsbrefressh.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbrefressh.Image = Properties.Resources.icons8_sync_24;
            tsbrefressh.ImageTransparentColor = Color.Magenta;
            tsbrefressh.Name = "tsbrefressh";
            tsbrefressh.Size = new Size(23, 22);
            tsbrefressh.Text = "toolStripButton2";
            tsbrefressh.Click += tsbrefressh_Click;
            // 
            // tslrefresh
            // 
            tslrefresh.Name = "tslrefresh";
            tslrefresh.Size = new Size(50, 22);
            tslrefresh.Text = "Rrefresh";
            // 
            // flpsearch
            // 
            flpsearch.BackColor = Color.White;
            flpsearch.Controls.Add(lblsearch);
            flpsearch.Controls.Add(txbsearch);
            flpsearch.Controls.Add(lblcount);
            flpsearch.Dock = DockStyle.Fill;
            flpsearch.Location = new Point(3, 63);
            flpsearch.Name = "flpsearch";
            flpsearch.Size = new Size(700, 28);
            flpsearch.TabIndex = 1;
            // 
            // lblsearch
            // 
            lblsearch.AutoSize = true;
            lblsearch.Location = new Point(3, 0);
            lblsearch.Name = "lblsearch";
            lblsearch.Size = new Size(42, 15);
            lblsearch.TabIndex = 0;
            lblsearch.Text = "Search";
            // 
            // txbsearch
            // 
            txbsearch.Font = new Font("Segoe UI", 10.2F);
            txbsearch.Location = new Point(51, 3);
            txbsearch.Name = "txbsearch";
            txbsearch.Size = new Size(433, 26);
            txbsearch.TabIndex = 2;
            txbsearch.TextChanged += txbsearch_TextChanged;
            // 
            // lblcount
            // 
            lblcount.AutoSize = true;
            lblcount.Location = new Point(490, 0);
            lblcount.Name = "lblcount";
            lblcount.Size = new Size(49, 15);
            lblcount.TabIndex = 1;
            lblcount.Text = "Count:0";
            // 
            // pnlcustomerdata
            // 
            pnlcustomerdata.Controls.Add(dgvCustomers);
            pnlcustomerdata.Dock = DockStyle.Fill;
            pnlcustomerdata.Location = new Point(3, 97);
            pnlcustomerdata.Name = "pnlcustomerdata";
            pnlcustomerdata.Size = new Size(700, 307);
            pnlcustomerdata.TabIndex = 2;
            // 
            // dgvCustomers
            // 
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.BackgroundColor = Color.White;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Columns.AddRange(new DataGridViewColumn[] { colId, ColName, ColPhone, ColEmail, ColAddress });
            dgvCustomers.Dock = DockStyle.Fill;
            dgvCustomers.Location = new Point(0, 0);
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(700, 307);
            dgvCustomers.TabIndex = 0;
            // 
            // colId
            // 
            colId.DataPropertyName = "Id";
            colId.HeaderText = "Id";
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // ColName
            // 
            ColName.DataPropertyName = "Name";
            ColName.HeaderText = "Name";
            ColName.Name = "ColName";
            ColName.ReadOnly = true;
            // 
            // ColPhone
            // 
            ColPhone.DataPropertyName = "Phone";
            ColPhone.HeaderText = "Phone";
            ColPhone.Name = "ColPhone";
            ColPhone.ReadOnly = true;
            // 
            // ColEmail
            // 
            ColEmail.DataPropertyName = "Email";
            ColEmail.HeaderText = "Email";
            ColEmail.Name = "ColEmail";
            ColEmail.ReadOnly = true;
            // 
            // ColAddress
            // 
            ColAddress.DataPropertyName = "Address";
            ColAddress.HeaderText = "Address";
            ColAddress.Name = "ColAddress";
            ColAddress.ReadOnly = true;
            // 
            // CustomerView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "CustomerView";
            Size = new Size(706, 407);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tspcommands.ResumeLayout(false);
            tspcommands.PerformLayout();
            flpsearch.ResumeLayout(false);
            flpsearch.PerformLayout();
            pnlcustomerdata.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private ToolStrip tspcommands;
        private ToolStripButton tsbadd;
        private ToolStripButton tsbrefressh;
        private ToolStripButton tsbediit;
        private ToolStripButton tsbdelete;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton tsbvieww;
        private ToolStripLabel tsladd;
        private ToolStripLabel tsledit;
        private ToolStripLabel tslview;
        private ToolStripLabel tsldelete;
        private ToolStripLabel tslrefresh;
        private FlowLayoutPanel flpsearch;
        private Label lblsearch;
        private TextBox txbsearch;
        private Label lblcount;
        private Panel pnlcustomerdata;
        private DataGridView dgvCustomers;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn ColName;
        private DataGridViewTextBoxColumn ColPhone;
        private DataGridViewTextBoxColumn ColEmail;
        private DataGridViewTextBoxColumn ColAddress;
    }
}
