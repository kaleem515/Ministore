using App.Core.Contracts;
using App.Core.Models;
using App.WindowsApp.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace App.WindowsApp.Views
{
    public partial class CustomerView : UserControl
    {
        private readonly ICustomerService _customerService;
        private BindingSource _bindingSource = new BindingSource();

        public CustomerView(ICustomerService _service)
        {
            InitializeComponent();
            _customerService = _service;
            dgvCustomers.DataSource = _bindingSource;
        }


        private void LoadCustomers()
        {
            var customers = _customerService.GetAll();
            _bindingSource.DataSource = customers;
            lblcount.Text = $"Total:{customers.Count}";
        }

        private void flbsearch_Paint(object sender, PaintEventArgs e)
        {
            // You can leave it empty if you don’t need it
        }

        private void tsbadd_Click(object sender, EventArgs e)
        {
            using var form = new CustomerForm(_customerService, CustomerFormModeEnum.Add);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadCustomers();
            }

        }

        private void tsbedit_Click(object sender, EventArgs e)
        {
            var selectedCustomer = _bindingSource.Current as Customer;
            if (selectedCustomer != null)
            {
                using var form = new CustomerForm(_customerService, CustomerFormModeEnum.Add);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadCustomers();
                }

            }

        }


        private void tsbvieww_Click(object sender, EventArgs e)
        {
            var selectedCustomer = _bindingSource.Current as Customer;
            if (selectedCustomer != null)
            {
                using var form = new CustomerForm(_customerService, CustomerFormModeEnum.View, selectedCustomer);
                form.ShowDialog();

            }
        }


        private void tsbdelete_Click(object sender, EventArgs e)
        {
            var selectedCustomer = _bindingSource.Current as Customer;
            if (selectedCustomer != null)
            {
                var confirm = MessageBox.Show("Are you sure you want to delete?", "Confirm Delete?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm == DialogResult.Yes)
                {
                    _customerService.Delete(selectedCustomer.Id);
                    LoadCustomers();
                }

            }


        }

        private void tsbrefressh_Click(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void txbsearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }


        private void ApplyFilters()
        {
            var customers = _customerService.Search(txbsearch.Text);
            _bindingSource.DataSource = customers;
            lblcount.Text = $"Showing: {customers}";

        }

    }
}
