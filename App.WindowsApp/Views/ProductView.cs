//using App.Core.Contracts;
//using App.Core.Utilities;
//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Text;
//using System.Windows.Forms;

//namespace App.WindowsApp.Views
//{
//    public partial class ProductsView : UserControl


//    {
//        BindingSource BindingSource = new BindingSource();
//        IProductService _productService;
//        public ProductsView(IProductService _ser)
//        {
//            _productService = _ser;
//            InitializeComponent();
//            dgvProducts.DataSource = dgvBindingSource;
//        }
//        private void ProductsView_Load(object sender, EventArgs e)
//        {
//            cmbCategory.Items.Clear();
//            cmbCategory.Items.Add("--All--");
//            cmbCategory.Items.Add Range( Enum.GetNamE(typeof();(ProductCategoryEnum)));
//            cmbCategory.SelectedIndex = 0;

//            cmbStockStatus.Items.Clear();
//            cmbStockStatus.Items.Add("--All--");
//            cmbStockStatus.Items.Add Range(Enum.GetNames(typeof();(ProductStatusEnum)));
//            cmbStockStatus.SelectedIndex = 0;





//        }
//        private void toolStripLabel4_Click(object sender, EventArgs e)
//        {

//        }

//        private void toolStripButton2_Click(object sender, EventArgs e)
//        {

//        }

//        private void btnproducts_Click(object sender, EventArgs e)
//        {
//            ShowView(() => new ProductsView(_productService));
//        }
//    }
//} 
