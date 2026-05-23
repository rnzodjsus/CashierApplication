using System;

namespace ItemNamespace
{
   
    public class Item
    {
        protected string item_name;
        protected double item_price;
        protected int item_quantity;
        protected double total_price;

        public Item(string name, double price, int quantity)
        {
            item_name = name;
            item_price = price;
            item_quantity = quantity;
        }

        public virtual double getTotalPrice()
        {
            total_price = item_price * item_quantity;
            return total_price;
        }

        public virtual void setPayment(double amount)
        {
            
        }
    }

    
    public class DiscountedItem : Item
    {
        private double item_discount;
        private double discounted_price;
        private double payment_amount;
        private double change;

        public DiscountedItem(string name, double price, int quantity, double discount)
            : base(name, price, quantity)
        {
            item_discount = discount * 0.01; 
        }

        public override double getTotalPrice()
        {
            double discountValue = item_price * item_discount;
            discounted_price = item_price - discountValue;
            total_price = discounted_price * item_quantity;
            return total_price;
        }

        public override void setPayment(double amount)
        {
            payment_amount = amount;
            change = payment_amount - total_price;
        }

        public double getChange()
        {
            return change;
        }
    }
}
