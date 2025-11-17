using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb4_GenericCollections
{
    internal class Restaurant
    {
        //List to store all available menu
        private List<MenuItem> _menu = new List<MenuItem>();
        //Manange incoming orders in the queue the orders were placed 
        private Queue<Order> _orderQueue = new Queue<Order>();

        //Method to add a new item to the menu
        public void AddToMenu(MenuItem menuItem)
        {
            //Add menu item to the _menu list 
            _menu.Add(menuItem);
            //Print to confirm item added 
            Console.WriteLine($"{menuItem.Name} har lagts till i meny");
            
        }
        //Print menu 
        public void ShowMenu()
        {
            Console.WriteLine("Meny:");
            //Counter to number each menu item
            int menuNumber = 1;
            //Loop each item in the menu and print name and price 
            foreach (var item in _menu)
            {
                Console.WriteLine($"{menuNumber}. {item.Name} - {item.Price: 0.00} kr");
                menuNumber++;
            }
                Console.WriteLine("--------------------");
        }
        //Creat new order and add it to the queue 
        public void CreateOrder(Order order)
        {
            //Enqueue to add order 
            _orderQueue.Enqueue(order);
            //Show confirmation of created order 
            order.ShowCreatedOrder();
        }
        //Handle the next order in the queue 
        public void HandleOrder()
        {
            //Check if therer is any order in queue 
            if (_orderQueue.Count == 0)
            {
                Console.WriteLine("Det finns inga väntande ordrar i kön just nu.");
                return;
            }
            //Dequeue that handled order 
            var handledOrder = _orderQueue.Dequeue();
            Console.WriteLine($"Order {handledOrder.GetOrderId()} är färdig.");
        }
        //Show current order in the queue 
        public void ShowOrders()
        {
            Console.WriteLine("Aktuella beställningar:");
            //Loop through order in the queue and print it
            foreach (var order in _orderQueue)
            {
                order.ShowOrder();
            }
            Console.WriteLine("--------------------");
        }
        //To shw the next order to serve 
        public void ShowNextOrder()
        {
            //Check if there are any orders in the queue
            if (_orderQueue.Count > 0)
            {
                Console.WriteLine($"Nästa order i kön:");
                //Show order without serive, just peek 
                _orderQueue.Peek().ShowOrder(); 
            }
            else
            {
                Console.WriteLine($"\nDet finns inga väntande ordrar i kön just nu.");
            }
        }
        //To show how many orders are in the queue 
        public void ShowOrderCount()
        {
            if (_orderQueue.Count == 1)
            {
                Console.WriteLine($"\nDet finns {_orderQueue.Count} order i kön");
            }
            if(_orderQueue.Count >1)
            {
                Console.WriteLine($"\nDet finns {_orderQueue.Count} ordrar i kön");
            }
            
        }
       
    }

}
