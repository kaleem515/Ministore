using App.Core.Contracts;
using App.Core.Models;
using App.Core.Utilities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace App.Core.Services
{
    public class DbProductService : IProductService

    {
        private readonly String _connectionString;
        public DbProductService(string connstring)
        {
            _connectionString = connstring;
        }
        void IProductService.Add(Product product)
        {
            throw new NotImplementedException();
        }

        bool IProductService.Delete(string id)
        {
            throw new NotImplementedException();
        }

        List<Product> IProductService.GetAll()
        {

            List<Product> products = new List<Product>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "SELECT * FROM Product";
                cmd.Connection = conn;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while(reader.Read())
                    {
                        Product prod = new Product();
                        prod.Id = reader["Id"].ToString();
                        prod.Name = reader["Name"].ToString();

                        products.Add(prod); 
                    }
                }
                    
            }

            // throw new NotImplementedException();
            return products;
        }

        Product IProductService.GetById(string id)
        {
            throw new NotImplementedException();
        }

        List<Product> IProductService.Search(string text, ProductCategoryEnum? category, ProductCategoryStatus status)
        {
            // throw new NotImplementedException();

            return null,
        }

        bool IProductService.Update(Product product)
        {
            throw new NotImplementedException();
        }
    }
}
