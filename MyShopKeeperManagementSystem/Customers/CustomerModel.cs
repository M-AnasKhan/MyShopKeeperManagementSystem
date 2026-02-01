using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Management_System_2._0.Customer
{
    internal class CustomerModel
    {
        private string name;
        private string phone;
        private int age;
        private string address;

        public CustomerModel(string name, string phone, int age, string address)
        {
            this.Name = name;
            this.Phone = phone;
            this.Age = age;
            this.Address = address;
        }

        public string Name { get => name; set => name = value; }
        public string Phone { get => phone; set => phone = value; }
        public int Age { get => age; set => age = value; }
        public string Address { get => address; set => address = value; }

        public override string ToString()
        {
            return ($"{name},{phone},{age},{address}");
        }
        public string tostring()
        {
            return ($"{name} \t {phone} \t {age} \t {address}");
        }
    }
}
