using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Management_System_2._0.Orders
{
    internal class OrderService
    {
        private OrderRepository _repo = new OrderRepository();

        public OrderService()
        {

        }

        public void save(OrderModel order)
        {
            _repo.saveInFile(order);
        }

        public List<OrderModel> getAll()
        {
            return _repo.getAllData();
        }

        public List<OrderModel> getOrder(string name)
        {
            List<OrderModel> orders = _repo.getAllData();
            List<OrderModel> found = new List<OrderModel>();
            foreach (OrderModel order in orders)
            {
                if (order.Customer.Name == name)
                {
                    found.Add(order);
                }
            }
            return found;
        }
    }
}
