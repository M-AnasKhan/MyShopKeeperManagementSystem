
using Shop_Management_System_2._0.Customer;
using Shop_Management_System_2._0.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Management_System_2._0.Orders
{
    internal class OrderUI
    {
        private OrderService _service = new OrderService();
        private CustomerService _customerService = new CustomerService();
        private CustomerUI _customerUI = new CustomerUI();
        private ProductService _productService = new ProductService();
        private ProductUI _productUI = new ProductUI();

        public void orderDriver()
        {
            while (true)
            {
                string option = orderMenu();
                if (option == "1")
                {
                    displayAll();
                }
                else if (option == "2")
                {
                    searchOrderByName();
                }
                else if (option == "0")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Entered wrong option!!!");
                    Console.ReadKey();
                }
            }
        }
        public string orderMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine("                 Order Management                   ");
            Console.WriteLine("----------------------------------------------------");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n1: View all Orders");
            Console.WriteLine("2: View orders by customer name");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("0: Back to Main Menu");
            Console.ForegroundColor = ConsoleColor.White;

            Console.Write("\nEnter your option: ");
            string option = Console.ReadLine();
            return option;

        }

        public OrderModel takeOrder()
        {
            Console.Clear();
            Console.Write("Enter customer name: ");
            string Cname = Console.ReadLine();

            int orderId = (_service.getAll()).Count + 1;
            CustomerModel customer = _customerService.searchCustomer(Cname);

            if (customer == null)
            {
                CustomerModel cu = _customerUI.takeCustomer();
                customer = cu;
                _customerService.save(customer);
            }

            OrderModel order = new OrderModel(orderId, customer);
            bool added = true;
            while (true)
            {
                Console.Write("\nEnter product name or 'done to stop': ");
                string Pname = Console.ReadLine();
                if (Pname == "stop")
                {
                    if (order.Orders.Count == 0)
                    {
                        added = false;
                    }
                    break;
                }

                ProductModel product = _productService.searchProduct(Pname);

                if (product == null)
                {
                    Console.WriteLine("product entered is not in list!!");
                    Console.ReadKey();
                    continue;
                }
                Console.Write("Enter Quantity of product: ");
                int quantity = int.Parse(Console.ReadLine());

                OrderItem oi = new OrderItem(product, quantity);
                order.Orders.Add(oi);


            }
            if (added == false)
            {
                Console.Clear();
                Console.WriteLine("No items added to order!!");
                Console.ReadKey();
                return null;
            }
            Console.Clear();
            Console.WriteLine("Order palced successfully!!\n");
            Console.WriteLine(order.tostring());
            Console.ReadKey();
            return order;
        }

        public void displayAll()
        {
            Console.Clear();
            List<OrderModel> orderList = _service.getAll();
            foreach (OrderModel order in orderList)
            {
                Console.WriteLine(order.tostring());
            }
            Console.ReadKey();
        }

        public void searchOrderByName()
        {
            Console.Clear();
            Console.Write("Enter name of customer: ");
            string name = Console.ReadLine();
            List<OrderModel> orders = _service.getOrder(name);
            if (orders == null)
            {
                Console.WriteLine("There are no orders with the name!!");
            }
            else
            {
                Console.Clear();
                foreach (OrderModel order in orders)
                {
                    Console.WriteLine($"{order.tostring()}");
                }
            }
            Console.ReadKey();
        }
    }
}
