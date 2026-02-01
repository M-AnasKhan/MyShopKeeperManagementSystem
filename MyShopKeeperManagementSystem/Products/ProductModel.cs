using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Management_System_2._0.Product
{
    internal class ProductModel
    {

        private string name;
        private float PurchasePrice;
        private float SalePrice;
        private float discount;

        public string Name
        {
            get => name;
            set => name = value;
        }
        public float PurchasePrice1
        {
            get => PurchasePrice;
            set => PurchasePrice = value;
        }
        public float SalePrice1
        {
            get => SalePrice;
            set => SalePrice = value;
        }
        public float Discount
        {
            get => discount;
            set => discount = value;
        }

        public ProductModel(string name, float purchasePrice, float salePrice, float discount)
        {
            this.Name = name;
            PurchasePrice = purchasePrice;
            SalePrice1 = salePrice;
            this.discount = discount;
        }
        public override string ToString()
        {
            return ($"{Name},{PurchasePrice},{SalePrice1},{discount}");
        }

        public string tostring()
        {
            return ($"{name} \t {PurchasePrice} \t {SalePrice} \t {discount}");
        }
    }
}
