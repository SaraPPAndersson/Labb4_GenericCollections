namespace Labb4_GenericCollections
{                                           //Sara Andersson SUT25
    internal class Program
    {
        static void Main(string[] args)
        {
            //Created restaurant objects 
            var restaurant = new Restaurant();
           
            //Cretated menu object
            var carbonara = new MenuItem(1, "Carbonara", 129);
            var margherita = new MenuItem(2,"Margherita", 99);
            var cheeseburgare = new MenuItem(3, "Cheeseburgare", 149);
            var ceasarsallad = new MenuItem(4,"Ceasarsallad", 89);
         
            //Added meal in menu
            restaurant.AddToMenu(carbonara);
            restaurant.AddToMenu(margherita);
            restaurant.AddToMenu(cheeseburgare);
            restaurant.AddToMenu(ceasarsallad);
            Console.WriteLine("--------------------");
            //Show current menu 
            restaurant.ShowMenu();

            //Cretated order from the menu list
            var order1 = new Order(new List<MenuItem>() {carbonara, cheeseburgare }, 23);
            restaurant.CreateOrder(order1);

            var order2 = new Order(new List<MenuItem>() {margherita, cheeseburgare, ceasarsallad }, 25);
            restaurant.CreateOrder(order2);

            var order3 = new Order(new List<MenuItem>(){ carbonara, margherita,margherita}, 28);
            restaurant.CreateOrder(order3);
            Console.WriteLine("--------------------");

            restaurant.ShowOrders();
            restaurant.ShowOrderCount();
            restaurant.ShowNextOrder();
            restaurant.HandleOrder();
            restaurant.ShowOrderCount();
            Console.WriteLine("--------------------");
            //Create new order 
            var order4 = new Order(new List<MenuItem>() { ceasarsallad }, 20);
            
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
