using ConsoleToWebAPI.Models;
using System.Collections.Generic;

namespace ConsoleToWebAPI.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly List<ProductModel> products = new();

        public int AddProduct(ProductModel product)
        {
            product.Id = products.Count + 1;
            products.Add(product);
            return product.Id;
        }

        public List<ProductModel> GetAllProducts()
        {
            return products;
        }
        public string GetName()
        {
            return "Name from ProductRepository";
        }
    }
}