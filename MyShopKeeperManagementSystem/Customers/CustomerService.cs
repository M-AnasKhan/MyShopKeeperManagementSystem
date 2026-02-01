using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Management_System_2._0.Customer
{
    internal class CustomerService
    {
        private CustomerRepository _repo = new CustomerRepository();

        public CustomerService()
        {

        }
        public CustomerModel searchCustomer(string name)
        {
            List<CustomerModel> customers = _repo.getAllData();
            foreach (CustomerModel customer in customers)
            {
                if (customer.Name == name)
                {
                    return customer;
                }
            }
            return null;
        }
        public void save(CustomerModel customer)
        {
            _repo.saveInFile(customer);
        }
        public List<CustomerModel> getAll()
        {
            return _repo.getAllData();
        }
        public bool update(string name, string phone, int age, string addrress)
        {
            List<CustomerModel> customers = _repo.getAllData();
            int count = 0;
            foreach (CustomerModel customer in customers)
            {
                if (customer.Name == name)
                {
                    customers[count].Phone = phone;
                    customers[count].Age = age;
                    customers[count].Address = addrress;  
                    _repo.saveAll(customers);
                    return true;
                }
                count++;
            }
            return false;
        }

        public bool delete(string name)
        {
            List<CustomerModel> customerList = _repo.getAllData();
            int count = 0;
            foreach (CustomerModel customer in customerList)
            {
                if (customer.Name == name)
                {
                    customerList.RemoveAt(count);
                    _repo.saveAll(customerList);
                    return true;
                }
                count++;
            }
            return false;
        }
    }
}
