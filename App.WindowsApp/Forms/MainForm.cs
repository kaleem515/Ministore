using App.Core.Services;
using App.Core.Contracts;
using App.WindowsApp.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Configuration;

namespace App.WindowsApp.Forms
{
    public partial class MainForm : Form
    {
       
        private Button _activeButon;

        private readonly Color NavNormalBlack = Color.FromArgb(244, 244, 246);
        private readonly Color NavActiveBlack = Color.FromArgb(153, 153, 161);

        private readonly Color NavNormalFore = Color.Black;
        private readonly Color NavActiveFore = Color.Black;

        string connstring = ConfigurationManager.ConnectionStrings["MinistoreDB"].ConnectionString;
        //InMemoryProductService _productService = new DBPro();
        IProductService _productService = new DBProductService("connectionString");
        _productService = new DbProductService(connString);

        IProductService _productService = new DBProductService();
        InMemoryCustomerService _customerService = new InMemoryCustomerService();
        private readonly Dictionary<Type, UserControl> _view = new Dictionary<Type, UserControl>();


        public MainForm()
        {
            InitializeComponent();

            connstring= ConfigurationManager.ConnectionStrings["MinistoreDB"].ConnectionString;
            _productService = new DBProductService(connstring);
                
        }

        private void btndashboard_Click(object sender, EventArgs e)
        {
            pnlcountainer.Controls.Clear();
            pnlcountainer.Controls.Add(new DasboardView());


        }

        private void pnlcountainer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnproducts_Click(object sender, EventArgs e)
        {

            pnlcountainer.Controls.Clear();
            pnlcountainer.Controls.Add(new ProductView());
        }

        private void btncustomer_Click(object sender, EventArgs e)
        {
            ShowView(() => new CustomerView(_customerService));
        }


        private void ShowView<T>(Func<T> factory) where T : UserControl
        {
            var key = typeof(T).Name;

            if ( !_views.TryGetValue(key, out var view))
            {
                view = factory();
                _views[key] = view;
            }

            view.Dock = DockStyle.Fill;
            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(view);
        }
    }

}
