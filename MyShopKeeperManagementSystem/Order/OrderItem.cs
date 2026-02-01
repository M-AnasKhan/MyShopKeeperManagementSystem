
using Shop_Management_System_2._0.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Management_System_2._0.Orders
{
    internal class OrderItem
    {
        private string name;
        private float purchasePrice;
        private float salePrice;
        private float discount;
        private int quantity;

        public OrderItem(ProductModel product, int quantity)
        {
            this.Name = product.Name;
            this.PurchasePrice = product.PurchasePrice1;
            this.SalePrice = product.SalePrice1;
            this.Discount = product.Discount;
            this.Quantity = quantity;
        }

        public string Name { get => name; set => name = value; }
        public float PurchasePrice { get => purchasePrice; set => purchasePrice = value; }
        public float SalePrice { get => salePrice; set => salePrice = value; }
        public float Discount { get => discount; set => discount = value; }
        public int Quantity { get => quantity; set => quantity = value; }

        public override string ToString()
        {
            return ($"{name},{purchasePrice},{salePrice},{discount},{quantity}\n");
        }
        public float TotalPrice()
        {
            return (salePrice - discount) * quantity;
        }
        public string tostring()
        {
            return ($"{name} \t {purchasePrice} \t {salePrice} {discount} \t {quantity}");
        }
    }
}
