using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb4_GenericCollections
{
    internal class Order
    {
        // I denna klass använder vi i stället private fields
        static int orderIdCounter = 1;
        private int _orderId;
        
        private List<MenuItem> _orderItems;
        private int _tableNumber;

        public Order(List<MenuItem> orderItems, int tableNumber)
        {
            // Automatiskt skapande av id
            _orderId = orderIdCounter;
            orderIdCounter++;
            _orderItems = orderItems;
            _tableNumber = tableNumber;
        }
         //To show full order details 
        public void ShowOrder()
        {
            //Print the order ID like 1, 2, 3 in the list 
            Console.WriteLine($"Order {_orderId}: ");
            //Loop through each item in the order and print
            foreach (var item in _orderItems)
            {
                Console.WriteLine($"1 st {item.Name}");

            }
            //Call GetTotalPrice method to print total price and tablenumber
            Console.WriteLine($"Summa: {GetTotalPrice():0.00} kr\n" +
                $"Till bord nummer {_tableNumber}\n");

        }
        //Greated a method to calculate the total price of the order
        public decimal GetTotalPrice()
        {
            //Set from 0,  no item has been added yet
            decimal total = 0;
            //Go thruogh each item in the order
            foreach (MenuItem item in _orderItems)
            {
                total = total + item.Price;
            }
            //Return total price 
            return total;
        }
        //Method to add one more item in the order 
        public void AddItem(MenuItem item)
        {
            //Add the item to the list of order items 
            _orderItems.Add(item);
        }
        public void ShowCreatedOrder()
        {
            Console.WriteLine($"Beställning nr {_orderId} har lagt till.");
        }
        //Method to return order's ID number 
        public int GetOrderId()
        {
            return _orderId;
        }
    }
}
