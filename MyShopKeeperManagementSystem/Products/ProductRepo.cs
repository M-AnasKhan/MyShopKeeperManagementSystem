using Shop_Management_System_2._0.Product;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Shop_Management_System_2._0.Product
{
    internal class ProductRepository
    {
        private readonly string path = "D:\\C#\\ProjectForExtension\\Shop Management System 2.0\\Shop Management System 2.0\\product.txt";
        public void SaveInFile(ProductModel product)
        {
            using (StreamWriter stream = new StreamWriter(path, true))
            {
                stream.WriteLine(product.ToString());
            }
        }

        public void saveAllToFile(List<ProductModel> product)
        {
            File.WriteAllText(path, string.Empty);
            foreach (ProductModel products in product)
            {
                SaveInFile(products);
            }
        }

        public List<ProductModel> getAllData()
        {
            List<ProductModel> productList = new List<ProductModel>();
            using (StreamReader stream = new StreamReader(path))
            {
                string line = "";
                while ((line = stream.ReadLine()) != null)
                {
                    string[] parts = line.Split(',');
                    string name = parts[0];
                    float PurchasePrice = float.Parse(parts[1]);
                    float salePrice = float.Parse(parts[2]);
                    float discount = float.Parse(parts[3]);
                    ProductModel product = new ProductModel(name, PurchasePrice, salePrice, discount);

                    productList.Add(product);
                }
            }
            return productList;
        }
    }
}
