using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Management_System_2._0.Product
{
    internal class ProductUI
    {
        private ProductService _service = new ProductService();
        public void productDriver()
        {
            while (true)
            {
                string option = Menu();
                if (option == "1")
                {
                    ProductModel product = takeItem();
                    _service.saveRecord(product);
                }
                else if (option == "2")
                {
                    updateProduct();
                }
                else if (option == "3")
                {
                    deleteProduct();
                }
                else if (option == "4")
                {
                    display();
                }
                else if (option == "0")
                {
                    break;
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Invalid option option entered!!");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }
        public string Menu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine("                Product Management                  ");
            Console.WriteLine("----------------------------------------------------");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n1: Add New Product");
            Console.WriteLine("2: Update Product");
            Console.WriteLine("3: Delete Product");
            Console.WriteLine("4: View All Products");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("0: Back to Main Menu");
            Console.ForegroundColor = ConsoleColor.White;

            Console.Write("\nEnter your option: ");
            string option = Console.ReadLine();
            return option;
        }

        public ProductModel takeItem()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine("                Product Management                  ");
            Console.WriteLine("----------------------------------------------------");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter product name: ");
            string name = Console.ReadLine();
            Console.Write("Enter product purchase price: ");
            float purchasePrice = float.Parse(Console.ReadLine());
            Console.Write("Enter product sale price: ");
            float salePrice = float.Parse(Console.ReadLine());
            Console.Write("Enter product discount: ");

            float discount = float.Parse(Console.ReadLine());

            ProductModel product = new ProductModel(name, purchasePrice, salePrice, discount);
            return product;

        }
        public void display()
        {
            List<ProductModel> products = _service.getAll();
            Console.WriteLine("\nName \t Purch \t Sale \t Disc");
            foreach (ProductModel product in products)
            {
                Console.WriteLine(product.tostring());
            }
            Console.ReadKey();
        }
        public void updateProduct()
        {
            Console.Clear();
            Console.Write("Enter product name: ");
            string name = Console.ReadLine();
            Console.Write("Enter product price to update: ");
            float price = float.Parse(Console.ReadLine());

            if (_service.updateRecord(name, price))
            {
                Console.WriteLine("Product updated succesfully!!");
            }
            else
            {
                Console.WriteLine("Update product failed, check information!!");
            }
            Console.ReadKey();
        }

        public void deleteProduct()
        {
            Console.Clear();
            Console.Write("Enter the name of product to delete: ");
            string name = Console.ReadLine();

            if (_service.DeleteRecord(name))
            {
                Console.WriteLine("Product removed succesfully!!");
            }
            else
            {
                Console.WriteLine("Product not found in the list!!");
            }
            Console.ReadKey();
        }
    }
}
