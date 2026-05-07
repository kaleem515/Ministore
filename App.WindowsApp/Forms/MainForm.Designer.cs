namespace App.WindowsApp.Forms
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            pnlboady = new Panel();
            pnlcountainer = new Panel();
            flpbody = new FlowLayoutPanel();
            btndashboard = new Button();
            btnproducts = new Button();
            btnorders = new Button();
            btnreports = new Button();
            btnsync = new Button();
            btnlogs = new Button();
            btnsettings = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            pictureministore = new PictureBox();
            lblministore = new Label();
            statusStrip1 = new StatusStrip();
            tspready = new ToolStripStatusLabel();
            pnlheader = new Panel();
            pictureadmin = new PictureBox();
            lbladmin = new Label();
            btncustomer = new Button();
            pnlboady.SuspendLayout();
            flpbody.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureministore).BeginInit();
            statusStrip1.SuspendLayout();
            pnlheader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureadmin).BeginInit();
            SuspendLayout();
            // 
            // pnlboady
            // 
            pnlboady.Controls.Add(pnlcountainer);
            pnlboady.Controls.Add(flpbody);
            pnlboady.Controls.Add(flowLayoutPanel1);
            pnlboady.Controls.Add(statusStrip1);
            pnlboady.Controls.Add(pnlheader);
            pnlboady.Dock = DockStyle.Fill;
            pnlboady.Location = new Point(0, 0);
            pnlboady.Name = "pnlboady";
            pnlboady.Size = new Size(800, 450);
            pnlboady.TabIndex = 0;
            // 
            // pnlcountainer
            // 
            pnlcountainer.Dock = DockStyle.Fill;
            pnlcountainer.Location = new Point(200, 100);
            pnlcountainer.Name = "pnlcountainer";
            pnlcountainer.Size = new Size(600, 328);
            pnlcountainer.TabIndex = 4;
            pnlcountainer.Paint += pnlcountainer_Paint;
            // 
            // flpbody
            // 
            flpbody.Controls.Add(btndashboard);
            flpbody.Controls.Add(btnproducts);
            flpbody.Controls.Add(btncustomer);
            flpbody.Controls.Add(btnorders);
            flpbody.Controls.Add(btnreports);
            flpbody.Controls.Add(btnsync);
            flpbody.Controls.Add(btnlogs);
            flpbody.Controls.Add(btnsettings);
            flpbody.Dock = DockStyle.Left;
            flpbody.Location = new Point(0, 100);
            flpbody.Name = "flpbody";
            flpbody.Size = new Size(200, 328);
            flpbody.TabIndex = 3;
            // 
            // btndashboard
            // 
            btndashboard.Location = new Point(5, 5);
            btndashboard.Margin = new Padding(5);
            btndashboard.Name = "btndashboard";
            btndashboard.Size = new Size(184, 30);
            btndashboard.TabIndex = 4;
            btndashboard.Text = "  Dashboard";
            btndashboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            btndashboard.UseVisualStyleBackColor = true;
            btndashboard.Click += btndashboard_Click;
            // 
            // btnproducts
            // 
            btnproducts.Location = new Point(5, 45);
            btnproducts.Margin = new Padding(5);
            btnproducts.Name = "btnproducts";
            btnproducts.Size = new Size(184, 35);
            btnproducts.TabIndex = 5;
            btnproducts.Text = "  Products";
            btnproducts.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnproducts.UseVisualStyleBackColor = true;
            btnproducts.Click += btnproducts_Click;
            // 
            // btnorders
            // 
            btnorders.Location = new Point(5, 133);
            btnorders.Margin = new Padding(5);
            btnorders.Name = "btnorders";
            btnorders.Size = new Size(184, 33);
            btnorders.TabIndex = 6;
            btnorders.Text = "  Orders";
            btnorders.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnorders.UseVisualStyleBackColor = true;
            // 
            // btnreports
            // 
            btnreports.Location = new Point(5, 176);
            btnreports.Margin = new Padding(5);
            btnreports.Name = "btnreports";
            btnreports.Size = new Size(184, 33);
            btnreports.TabIndex = 7;
            btnreports.Text = "  Reports";
            btnreports.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnreports.UseVisualStyleBackColor = true;
            // 
            // btnsync
            // 
            btnsync.Location = new Point(5, 219);
            btnsync.Margin = new Padding(5);
            btnsync.Name = "btnsync";
            btnsync.Size = new Size(184, 32);
            btnsync.TabIndex = 8;
            btnsync.Text = "   Sync";
            btnsync.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnsync.UseVisualStyleBackColor = true;
            // 
            // btnlogs
            // 
            btnlogs.Location = new Point(5, 261);
            btnlogs.Margin = new Padding(5);
            btnlogs.Name = "btnlogs";
            btnlogs.Size = new Size(184, 30);
            btnlogs.TabIndex = 9;
            btnlogs.Text = "Logs";
            btnlogs.UseVisualStyleBackColor = true;
            // 
            // btnsettings
            // 
            btnsettings.Location = new Point(5, 301);
            btnsettings.Margin = new Padding(5);
            btnsettings.Name = "btnsettings";
            btnsettings.Size = new Size(184, 29);
            btnsettings.TabIndex = 10;
            btnsettings.Text = "  Settings";
            btnsettings.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnsettings.UseVisualStyleBackColor = true;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(pictureministore);
            flowLayoutPanel1.Controls.Add(lblministore);
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(200, 100);
            flowLayoutPanel1.TabIndex = 2;
            // 
            // pictureministore
            // 
            pictureministore.Image = (Image)resources.GetObject("pictureministore.Image");
            pictureministore.Location = new Point(3, 3);
            pictureministore.Name = "pictureministore";
            pictureministore.Size = new Size(80, 80);
            pictureministore.TabIndex = 2;
            pictureministore.TabStop = false;
            // 
            // lblministore
            // 
            lblministore.AutoSize = true;
            lblministore.Location = new Point(3, 86);
            lblministore.Name = "lblministore";
            lblministore.Size = new Size(121, 15);
            lblministore.TabIndex = 1;
            lblministore.Text = "MiniStore Back-office";
            lblministore.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { tspready });
            statusStrip1.Location = new Point(0, 428);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // tspready
            // 
            tspready.Name = "tspready";
            tspready.Size = new Size(39, 17);
            tspready.Text = "Ready";
            // 
            // pnlheader
            // 
            pnlheader.Controls.Add(pictureadmin);
            pnlheader.Controls.Add(lbladmin);
            pnlheader.Dock = DockStyle.Top;
            pnlheader.Location = new Point(0, 0);
            pnlheader.Name = "pnlheader";
            pnlheader.Size = new Size(800, 100);
            pnlheader.TabIndex = 0;
            // 
            // pictureadmin
            // 
            pictureadmin.Image = Properties.Resources.icons8_admin_24;
            pictureadmin.Location = new Point(712, 58);
            pictureadmin.Name = "pictureadmin";
            pictureadmin.Size = new Size(24, 25);
            pictureadmin.TabIndex = 1;
            pictureadmin.TabStop = false;
            // 
            // lbladmin
            // 
            lbladmin.AutoSize = true;
            lbladmin.Location = new Point(732, 68);
            lbladmin.Name = "lbladmin";
            lbladmin.Size = new Size(43, 15);
            lbladmin.TabIndex = 0;
            lbladmin.Text = "Admin";
            // 
            // btncustomer
            // 
            btncustomer.Image = (Image)resources.GetObject("btncustomer.Image");
            btncustomer.Location = new Point(5, 90);
            btncustomer.Margin = new Padding(5);
            btncustomer.Name = "btncustomer";
            btncustomer.Size = new Size(184, 33);
            btncustomer.TabIndex = 11;
            btncustomer.Text = " Customer";
            btncustomer.TextImageRelation = TextImageRelation.ImageBeforeText;
            btncustomer.UseVisualStyleBackColor = true;
            btncustomer.Click += btncustomer_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlboady);
            Name = "MainForm";
            Text = "MainForm";
            pnlboady.ResumeLayout(false);
            pnlboady.PerformLayout();
            flpbody.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureministore).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            pnlheader.ResumeLayout(false);
            pnlheader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureadmin).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlboady;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel tspready;
        private Panel pnlheader;
        private FlowLayoutPanel flpbody;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label lblministore;
        private Label lbladmin;
        private PictureBox pictureministore;
        private PictureBox pictureadmin;
        private Button btndashboard;
        private Button btnproducts;
        private Button btnorders;
        private Button btnreports;
        private Button btnsync;
        private Button btnlogs;
        private Button btnsettings;
        private Panel pnlcountainer;
        private Button btncustomer;
    }
}