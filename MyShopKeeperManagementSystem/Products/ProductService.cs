using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Management_System_2._0.Product
{

    internal class ProductService
    {

        private ProductRepository _repo = new ProductRepository();
        public ProductService()
        {

        }

        public ProductModel searchProduct(string name)
        {
            List<ProductModel> products = _repo.getAllData();
            foreach (ProductModel product in products)
            {
                if (product.Name == name)
                {
                    return product;
                }
            }
            return null;
        }
        public void saveRecord(ProductModel product)
        {
            _repo.SaveInFile(product);
        }

        public List<ProductModel> getAll()
        {
            return _repo.getAllData();
        }
        public bool DeleteRecord(string name)
        {
            List<ProductModel> products = _repo.getAllData();
            int count = 0;
            foreach (ProductModel product in products)
            {
                if (product.Name == name)
                {
                    products.RemoveAt(count);
                    _repo.saveAllToFile(products);
                    return true;
                }
                count++;
            }
            return false;
        }

        public bool updateRecord(string name, float price)
        {
            List<ProductModel> products = _repo.getAllData();
            int count = 0;
            foreach (ProductModel product in products)
            {
                if (product.Name == name)
                {
                    products[count].SalePrice1 = price;
                    _repo.saveAllToFile(products);
                    return true;
                }
                count++;
            }
            return false;
        }
    }
}
