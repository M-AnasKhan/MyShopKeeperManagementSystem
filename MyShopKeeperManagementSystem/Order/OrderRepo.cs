
using Shop_Management_System_2._0.Customer;
using Shop_Management_System_2._0.Product;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Management_System_2._0.Orders
{
    internal class OrderRepository
    {
        private readonly string path =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "order.txt");

        public void saveInFile(OrderModel order)
        {
            using (StreamWriter stream = new StreamWriter(path, true))
            {
                stream.Write(order.ToString());
            }
        }
        public void saveAll(List<OrderModel> orderList)
        {
            File.WriteAllText(path, string.Empty);
            foreach (OrderModel order in orderList)
            {
                saveInFile(order);
            }
        }

        public List<OrderModel> getAllData()
        {
            List<OrderModel> orderList = new List<OrderModel>();
            if (!File.Exists(path))
            {
                File.Create(path).Close();
            }

            using (StreamReader stream = new StreamReader(path))
            {
                OrderModel currentOrder = null;
                string line = "";
                while ((line = stream.ReadLine()) != null)
                {
                    if (line.StartsWith("customer"))
                    {
                        string[] parts = line.Split(',');
                        int id = int.Parse(parts[1]);
                        string name = parts[2];
                        string phone = parts[3];
                        int age = int.Parse(parts[4]);
                        string address = parts[5];

                        CustomerModel customer = new CustomerModel(name, phone, age, address);
                        currentOrder = new OrderModel(id, customer);
                        orderList.Add(currentOrder);
                    }
                    else if (line.StartsWith("item") && currentOrder != null)
                    {
                        string[] parts = line.Split(',');
                        string name = parts[1];
                        float purchasePrice = float.Parse(parts[2]);
                        float salePrice = float.Parse(parts[3]);
                        float discount = float.Parse(parts[4]);
                        int quantity = int.Parse(parts[5]);

                        ProductModel product = new ProductModel(name, purchasePrice, salePrice, discount);
                        OrderItem orderItem = new OrderItem(product, quantity);

                        currentOrder.Orders.Add(orderItem);
                    }
                }
            }

            return orderList;
        }

    }
}
