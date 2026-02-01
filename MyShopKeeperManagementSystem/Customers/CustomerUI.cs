using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Management_System_2._0.Customer
{
    internal class CustomerUI
    {
        private CustomerService _service = new CustomerService();
        public void CustomerDriver()
        {
            while (true)
            {
                string option = CustomerMenu();
                if (option == "1")
                {
                    CustomerModel customer = takeCustomer();
                    _service.save(customer);
                }
                else if (option == "2")
                {
                    update();
                }
                else if (option == "3")
                {
                    delete();
                }
                else if (option == "4")
                {
                    displayAll();
                }
                else if (option == "0")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("\nEntered the wrong option!!!");
                    Console.ReadKey();
                }
            }
        }
        public string CustomerMenu()
        {

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine("               Customer Management                  ");
            Console.WriteLine("----------------------------------------------------");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\n1: Add New Customer");
            Console.WriteLine("2: Update Customer");
            Console.WriteLine("3: Delete Customer");
            Console.WriteLine("4: View All Customers");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("0: Back to Main Menu");
            Console.ForegroundColor = ConsoleColor.White;

            Console.Write("\nEnter your option: ");
            string option = Console.ReadLine();
            return option;
        }

        public CustomerModel takeCustomer()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine("               Customer Management                  ");
            Console.WriteLine("----------------------------------------------------");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter Customer Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Customer phone: ");
            string phone = Console.ReadLine();
            Console.Write("Enter Customer Age: ");
            int age = int.Parse(Console.ReadLine());
            Console.Write("Enter Customer Address: ");
            string address = Console.ReadLine();

            CustomerModel customer = new CustomerModel(name, phone, age, address);
            return customer;
        }

        public void update()
        {
            Console.Clear();
            Console.Write("Enter Customer name: ");
            string name = Console.ReadLine();
            Console.Write("Enter NEW Customer phone: ");
            string phone = Console.ReadLine();
            Console.Write("Enter NEW Customer age: ");
            int age = int.Parse(Console.ReadLine());
            Console.Write("Enter NEW Customer address: ");
            string address = Console.ReadLine();

            if (_service.update(name, phone, age, address))
            {
                Console.WriteLine("Update successful");
            }
            else
            {
                Console.WriteLine("Update failed, Record not found");
            }
            Console.ReadKey();
        }

        public void delete()
        {
            Console.Clear();
            Console.Write("Enter Customer name: ");
            string name = Console.ReadLine();
            if (_service.delete(name))
            {
                Console.WriteLine("Customer deleted succesfully!!");
            }
            else
            {
                Console.WriteLine("Delete unsuccesful, Check your info!");
            }
            Console.ReadKey();
        }

        public void displayAll()
        {
            List<CustomerModel> customerList = _service.getAll();
            Console.WriteLine("\nName \t Phone \t Age \t Address");
            foreach (CustomerModel customer in customerList)
            {
                Console.WriteLine(customer.tostring());
            }
            Console.ReadKey();
        }
    }
}
