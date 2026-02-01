using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Management_System_2._0.Customer
{
    internal class CustomerRepository
    {
        private readonly string path = "D:\\C#\\ProjectForExtension\\Shop Management System 2.0\\Shop Management System 2.0\\customers.txt";

        public void saveInFile(CustomerModel customer)
        {
            using (StreamWriter stream = new StreamWriter(path, true))
            {
                stream.WriteLine(customer.ToString());
            }
        }

        public void saveAll(List<CustomerModel> customers)
        {
            File.WriteAllText(path, string.Empty);
            foreach (CustomerModel customer in customers)
            {
                saveInFile(customer);
            }
        }

        public List<CustomerModel> getAllData()
        {
            List<CustomerModel> customerList = new List<CustomerModel>();
            using (StreamReader stream = new StreamReader(path))
            {
                string line = "";
                while ((line = stream.ReadLine()) != null)
                {
                    string[] parts = line.Split(',');
                    string name = parts[0];
                    string phone = parts[1];
                    int age = int.Parse(parts[2]);
                    string address = parts[3];
                    CustomerModel customer = new CustomerModel(name, phone, age, address);

                    customerList.Add(customer);
                }
            }
            return customerList;
        }
    }
}
