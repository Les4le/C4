using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace с4
{
    class Product
    {
        public string Name { get; set; }

        private int quantity;
        public int Quantity
        {
            get => quantity;
            set => quantity = value < 0 ? 0 : value;
        }

        private double price;
        public double Price
        {
            get => price;
            set => price = value < 0 ? 0 : value;
        }

        public Product(string name, int quantity, double price)
        {
            Name = name;
            Quantity = quantity;
            Price = price;
        }

        public static Product operator +(Product p, int amount)
        {
            p.Quantity += amount;
            return p;
        }

        public static Product operator -(Product p, int amount)
        {
            p.Quantity -= amount;
            return p;
        }

        public static bool operator ==(Product a, Product b)
        {
            return a.Price == b.Price;
        }

        public static bool operator !=(Product a, Product b)
        {
            return a.Price != b.Price;
        }

        public static bool operator >(Product a, Product b)
        {
            return a.Quantity > b.Quantity;
        }

        public static bool operator <(Product a, Product b)
        {
            return a.Quantity < b.Quantity;
        }

        public override bool Equals(object obj)
        {
            if (obj is Product p)
                return this.Price == p.Price;
            return false;
        }

        public override int GetHashCode() => Price.GetHashCode();
    }
}
