namespace App.WindowsApp.Forms
{
    partial class CustomerForm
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
            tableLayoutPanel1 = new TableLayoutPanel();
            lblName = new Label();
            txtName = new TextBox();
            lblPhone = new Label();
            lblEmail = new Label();
            txtAddres = new TextBox();
            txtPhone = new TextBox();
            txtEmail = new TextBox();
            txtId = new TextBox();
            lblAddress = new Label();
            lblId = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            btndelete = new Button();
            btnsave = new Button();
            tableLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 85F));
            tableLayoutPanel1.Controls.Add(lblName, 0, 0);
            tableLayoutPanel1.Controls.Add(txtName, 1, 0);
            tableLayoutPanel1.Controls.Add(lblPhone, 0, 2);
            tableLayoutPanel1.Controls.Add(lblEmail, 0, 3);
            tableLayoutPanel1.Controls.Add(txtAddres, 1, 1);
            tableLayoutPanel1.Controls.Add(txtPhone, 1, 2);
            tableLayoutPanel1.Controls.Add(txtEmail, 1, 3);
            tableLayoutPanel1.Controls.Add(txtId, 1, 4);
            tableLayoutPanel1.Controls.Add(lblAddress, 0, 1);
            tableLayoutPanel1.Controls.Add(lblId, 0, 4);
            tableLayoutPanel1.Dock = DockStyle.Top;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tableLayoutPanel1.Size = new Size(800, 194);
            tableLayoutPanel1.TabIndex = 0;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(3, 0);
            lblName.Name = "lblName";
            lblName.Size = new Size(39, 15);
            lblName.TabIndex = 0;
            lblName.Text = "Name";
            // 
            // txtName
            // 
            txtName.Dock = DockStyle.Fill;
            txtName.Location = new Point(123, 3);
            txtName.Name = "txtName";
            txtName.Size = new Size(674, 23);
            txtName.TabIndex = 1;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(3, 87);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(41, 15);
            lblPhone.TabIndex = 3;
            lblPhone.Text = "Phone";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(3, 125);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(36, 15);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email";
            // 
            // txtAddres
            // 
            txtAddres.Dock = DockStyle.Fill;
            txtAddres.Location = new Point(123, 38);
            txtAddres.Multiline = true;
            txtAddres.Name = "txtAddres";
            txtAddres.ScrollBars = ScrollBars.Vertical;
            txtAddres.Size = new Size(674, 46);
            txtAddres.TabIndex = 6;
            // 
            // txtPhone
            // 
            txtPhone.Dock = DockStyle.Fill;
            txtPhone.Location = new Point(123, 90);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(674, 23);
            txtPhone.TabIndex = 7;
            // 
            // txtEmail
            // 
            txtEmail.Dock = DockStyle.Fill;
            txtEmail.Location = new Point(123, 128);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(674, 23);
            txtEmail.TabIndex = 8;
            // 
            // txtId
            // 
            txtId.Dock = DockStyle.Fill;
            txtId.Location = new Point(123, 166);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(674, 23);
            txtId.TabIndex = 9;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(3, 35);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(49, 15);
            lblAddress.TabIndex = 5;
            lblAddress.Text = "Address";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(3, 163);
            lblId.Name = "lblId";
            lblId.Size = new Size(17, 15);
            lblId.TabIndex = 2;
            lblId.Text = "Id";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(btndelete);
            flowLayoutPanel1.Controls.Add(btnsave);
            flowLayoutPanel1.Dock = DockStyle.Bottom;
            flowLayoutPanel1.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutPanel1.Location = new Point(0, 350);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(800, 100);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // btndelete
            // 
            btndelete.FlatAppearance.BorderSize = 0;
            btndelete.FlatStyle = FlatStyle.Flat;
            btndelete.Font = new Font("Segoe UI", 10.2F);
            btndelete.Image = Properties.Resources.icons8_cancel_241;
            btndelete.Location = new Point(674, 9);
            btndelete.Margin = new Padding(9);
            btndelete.Name = "btndelete";
            btndelete.Padding = new Padding(3);
            btndelete.Size = new Size(117, 44);
            btndelete.TabIndex = 0;
            btndelete.Text = "Delete";
            btndelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            btndelete.UseVisualStyleBackColor = true;
            btndelete.Click += btndelete_Click;
            // 
            // btnsave
            // 
            btnsave.FlatAppearance.BorderSize = 0;
            btnsave.FlatStyle = FlatStyle.Flat;
            btnsave.Font = new Font("Segoe UI", 10.2F);
            btnsave.Image = Properties.Resources.icons8_save_24;
            btnsave.Location = new Point(545, 9);
            btnsave.Margin = new Padding(9);
            btnsave.Name = "btnsave";
            btnsave.Padding = new Padding(3);
            btnsave.Size = new Size(111, 44);
            btnsave.TabIndex = 1;
            btnsave.Text = "Save";
            btnsave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnsave.UseVisualStyleBackColor = true;
            btnsave.Click += btnsave_Click;
            // 
            // CustomerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(tableLayoutPanel1);
            Name = "CustomerForm";
            Load += CustomerForm_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label lblName;
        private TextBox txtName;
        private Label lblId;
        private Label lblPhone;
        private Label lblEmail;
        private Label lblAddress;
        private TextBox txtAddres;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private TextBox txtId;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button btndelete;
        private Button btnsave;
    }
}