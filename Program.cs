namespace Labb4_GenericCollections
{                                           //Sara Andersson SUT25
    internal class Program
    {
        static void Main(string[] args)
        {
            //Created restaurant objects 
            var restaurant = new Restaurant();
           
            //Adding items to the menu list inside restaurant object 
            var carbonara = new MenuItem(1, "Carbonara", 129);
            var margherita = new MenuItem(2,"Margherita", 99);
            var cheeseburgare = new MenuItem(3, "Cheeseburgare", 149);
            var ceasarsallad = new MenuItem(4,"Ceasarsallad", 89);
         
            //Adding items to the menu list inside restaurant object 
            restaurant.AddToMenu(carbonara);
            restaurant.AddToMenu(margherita);
            restaurant.AddToMenu(cheeseburgare);
            restaurant.AddToMenu(ceasarsallad);
            Console.WriteLine("--------------------");
            //Show current menu 
            restaurant.ShowMenu();
            
            //Cretated order from the menu list
            var order1 = new Order(new List<MenuItem>(), 23);
            order1.AddItem(carbonara);
            order1.AddItem(cheeseburgare);
            restaurant.CreateOrder(order1);

            var order2 = new Order(new List<MenuItem>(), 25);
            order2.AddItem(margherita);
            order2.AddItem(cheeseburgare);
            order2.AddItem(ceasarsallad);
            restaurant.CreateOrder(order2);

            var order3 = new Order(new List<MenuItem>(), 28);
            order3.AddItem(carbonara);
            order3.AddItem(margherita);
            order3.AddItem(margherita);
            restaurant.CreateOrder(order3);
            Console.WriteLine("--------------------");

            restaurant.ShowOrders();
            restaurant.ShowOrderCount();
            restaurant.ShowNextOrder();
            restaurant.HandleOrder();
            restaurant.ShowOrderCount();
            Console.WriteLine("--------------------");
            //Create new order 
            var order4 = new Order(new List<MenuItem>(), 20);
            order4.AddItem(ceasarsallad);
            restaurant.CreateOrder(order4);
            restaurant.ShowOrderCount();
            restaurant.HandleOrder();
            restaurant.HandleOrder();
            restaurant.ShowOrderCount();
            Console.WriteLine("--------------------");
            restaurant.ShowNextOrder();
            restaurant.HandleOrder();
            restaurant.HandleOrder();

            Console.ReadKey();

        }
    }
}
