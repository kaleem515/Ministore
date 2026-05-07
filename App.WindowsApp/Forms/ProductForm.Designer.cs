namespace App.WindowsApp.Forms
{
    partial class ProductForm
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
            tblproductform = new TableLayoutPanel();
            lblname = new Label();
            lblcategory = new Label();
            lblprice = new Label();
            lblstock = new Label();
            lblstatus = new Label();
            lblid = new Label();
            tbname = new TextBox();
            cbcategory = new ComboBox();
            nudprice = new NumericUpDown();
            nudstock = new NumericUpDown();
            cbstatus = new ComboBox();
            tbid = new TextBox();
            pnlbottomproduct = new Panel();
            btnsave = new Button();
            btncancel = new Button();
            panel1.SuspendLayout();
            tblproductform.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudprice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudstock).BeginInit();
            pnlbottomproduct.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(pnlbottomproduct);
            panel1.Controls.Add(tblproductform);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 450);
            panel1.TabIndex = 0;
            // 
            // tblproductform
            // 
            tblproductform.ColumnCount = 2;
            tblproductform.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tblproductform.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tblproductform.Controls.Add(lblname, 0, 0);
            tblproductform.Controls.Add(lblcategory, 0, 1);
            tblproductform.Controls.Add(lblprice, 0, 2);
            tblproductform.Controls.Add(lblstock, 0, 3);
            tblproductform.Controls.Add(lblstatus, 0, 4);
            tblproductform.Controls.Add(lblid, 0, 5);
            tblproductform.Controls.Add(nudprice, 1, 2);
            tblproductform.Controls.Add(cbstatus, 1, 4);
            tblproductform.Controls.Add(tbid, 1, 5);
            tblproductform.Controls.Add(cbcategory, 1, 1);
            tblproductform.Controls.Add(tbname, 1, 0);
            tblproductform.Controls.Add(nudstock, 1, 3);
            tblproductform.Dock = DockStyle.Top;
            tblproductform.Location = new Point(0, 0);
            tblproductform.Name = "tblproductform";
            tblproductform.RowCount = 6;
            tblproductform.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tblproductform.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tblproductform.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tblproductform.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tblproductform.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tblproductform.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tblproductform.Size = new Size(800, 215);
            tblproductform.TabIndex = 0;
            // 
            // lblname
            // 
            lblname.AutoSize = true;
            lblname.Location = new Point(3, 0);
            lblname.Name = "lblname";
            lblname.Size = new Size(39, 15);
            lblname.TabIndex = 0;
            lblname.Text = "Name";
            // 
            // lblcategory
            // 
            lblcategory.AutoSize = true;
            lblcategory.Location = new Point(3, 35);
            lblcategory.Name = "lblcategory";
            lblcategory.Size = new Size(55, 15);
            lblcategory.TabIndex = 1;
            lblcategory.Text = "Category";
            // 
            // lblprice
            // 
            lblprice.AutoSize = true;
            lblprice.Location = new Point(3, 70);
            lblprice.Name = "lblprice";
            lblprice.Size = new Size(33, 15);
            lblprice.TabIndex = 2;
            lblprice.Text = "Price";
            // 
            // lblstock
            // 
            lblstock.AutoSize = true;
            lblstock.Location = new Point(3, 105);
            lblstock.Name = "lblstock";
            lblstock.Size = new Size(36, 15);
            lblstock.TabIndex = 3;
            lblstock.Text = "Stock";
            // 
            // lblstatus
            // 
            lblstatus.AutoSize = true;
            lblstatus.Location = new Point(3, 140);
            lblstatus.Name = "lblstatus";
            lblstatus.Size = new Size(39, 15);
            lblstatus.TabIndex = 4;
            lblstatus.Text = "Status";
            // 
            // lblid
            // 
            lblid.AutoSize = true;
            lblid.Location = new Point(3, 175);
            lblid.Name = "lblid";
            lblid.Size = new Size(18, 15);
            lblid.TabIndex = 5;
            lblid.Text = "ID";
            // 
            // tbname
            // 
            tbname.Location = new Point(163, 3);
            tbname.Name = "tbname";
            tbname.Size = new Size(594, 23);
            tbname.TabIndex = 6;
            // 
            // cbcategory
            // 
            cbcategory.FormattingEnabled = true;
            cbcategory.Location = new Point(163, 38);
            cbcategory.Name = "cbcategory";
            cbcategory.Size = new Size(594, 23);
            cbcategory.TabIndex = 7;
            // 
            // nudprice
            // 
            nudprice.Location = new Point(163, 73);
            nudprice.Name = "nudprice";
            nudprice.Size = new Size(594, 23);
            nudprice.TabIndex = 8;
            // 
            // nudstock
            // 
            nudstock.Location = new Point(163, 108);
            nudstock.Name = "nudstock";
            nudstock.Size = new Size(594, 23);
            nudstock.TabIndex = 9;
            // 
            // cbstatus
            // 
            cbstatus.FormattingEnabled = true;
            cbstatus.Location = new Point(163, 143);
            cbstatus.Name = "cbstatus";
            cbstatus.Size = new Size(594, 23);
            cbstatus.TabIndex = 10;
            // 
            // tbid
            // 
            tbid.Location = new Point(163, 178);
            tbid.Name = "tbid";
            tbid.Size = new Size(594, 23);
            tbid.TabIndex = 11;
            // 
            // pnlbottomproduct
            // 
            pnlbottomproduct.Controls.Add(btncancel);
            pnlbottomproduct.Controls.Add(btnsave);
            pnlbottomproduct.Dock = DockStyle.Bottom;
            pnlbottomproduct.Location = new Point(0, 350);
            pnlbottomproduct.Name = "pnlbottomproduct";
            pnlbottomproduct.Size = new Size(800, 100);
            pnlbottomproduct.TabIndex = 1;
            // 
            // btnsave
            // 
            btnsave.BackColor = SystemColors.Control;
            btnsave.Image = Properties.Resources.icons8_save_24;
            btnsave.Location = new Point(648, 52);
            btnsave.Name = "btnsave";
            btnsave.Size = new Size(75, 31);
            btnsave.TabIndex = 0;
            btnsave.Text = "Save";
            btnsave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnsave.UseVisualStyleBackColor = false;
            // 
            // btncancel
            // 
            btncancel.BackColor = SystemColors.Control;
            btncancel.Image = Properties.Resources.icons8_cancel_24;
            btncancel.Location = new Point(419, 55);
            btncancel.Name = "btncancel";
            btncancel.Size = new Size(75, 28);
            btncancel.TabIndex = 1;
            btncancel.Text = "Cancel";
            btncancel.TextImageRelation = TextImageRelation.ImageBeforeText;
            btncancel.UseVisualStyleBackColor = false;
            // 
            // ProductForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "ProductForm";
            Text = "ProductForm";
            panel1.ResumeLayout(false);
            tblproductform.ResumeLayout(false);
            tblproductform.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudprice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudstock).EndInit();
            pnlbottomproduct.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TableLayoutPanel tblproductform;
        private Label lblname;
        private Label lblcategory;
        private Label lblprice;
        private Label lblstock;
        private Label lblstatus;
        private Label lblid;
        private TextBox tbname;
        private NumericUpDown nudprice;
        private NumericUpDown nudstock;
        private ComboBox cbstatus;
        private TextBox tbid;
        private ComboBox cbcategory;
        private Panel pnlbottomproduct;
        private Button btncancel;
        private Button btnsave;
    }
}