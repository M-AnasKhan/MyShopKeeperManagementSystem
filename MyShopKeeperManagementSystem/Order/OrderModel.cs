using Shop_Management_System_2._0.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Management_System_2._0.Orders
{
    internal class OrderModel
    {
        private int id;
        private CustomerModel customer;
        private List<OrderItem> orders = new List<OrderItem>();

        public OrderModel(int id, CustomerModel customer)
        {
            this.Id = id;
            this.Customer = customer;
        }
        public int Id { get => id; set => id = value; }


        internal CustomerModel Customer { get => customer; set => customer = value; }
        internal List<OrderItem> Orders { get => orders; set => orders = value; }

        public float Amount()
        {
            float total = 0;
            foreach (OrderItem item in Orders)
            {
                total += item.TotalPrice();
            }
            return total;
        }
        public override string ToString()
        {
            string result = "";
            result += ($"customer,{Id},{customer.ToString()}\n");
            foreach (OrderItem item in orders)
            {
                result += ($"item,{item.ToString()}");
            }
            return result;
        }
        public string tostring()
        {

            string result = "";
            result += ($"Order ID: {Id} \tCustomer Info:  {customer.tostring()}\n\nOrdered Products\n");
            foreach (OrderItem item in orders)
            {
                result += ($"  -{item.tostring()}\n");
            }
            result += ($"Grand Total: {Amount()}\n");
            result += ("-----------------------------------------------------------------------\n");
            return result;
        }
    }
}
