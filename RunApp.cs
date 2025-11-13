namespace Labb_4___Generic_collections
{
    internal class RunApp
    {
        public static void Run()
        {
            var myResturant = new Resturant();

            var item1 = new MenuItem(1, "Carbonara", 199);
            var item2 = new MenuItem(2, "Bolognese", 179);
            var item3 = new MenuItem(3, "Hamburgare", 229);
            var item4 = new MenuItem(4, "Ceasarsallad", 129);

            myResturant.AddtoMenu(item1);
            myResturant.AddtoMenu(item2);
            myResturant.AddtoMenu(item3);
            myResturant.AddtoMenu(item4);

            myResturant.MakeLine();

            myResturant.ShowMenu();

            myResturant.MakeLine();

            var order1 = new Order(new List<MenuItem>() { item3, item4 }, 25);
            var order2 = new Order(new List<MenuItem>() { item4, item1, item3 }, 13);
            var order3 = new Order(new List<MenuItem>() { item1, item2 }, 29);
            var order4 = new Order(new List<MenuItem>() { item1, item3, item2, item4 }, 2);

            myResturant.CreateOrder(order1);
            myResturant.CreateOrder(order2);
            myResturant.CreateOrder(order3);

            myResturant.MakeLine();

            myResturant.ShowOrders();

            myResturant.MakeLine();

            myResturant.ShowOrderCount();

            myResturant.ShowNextOrder();

            myResturant.HandleOrder(order1);

            myResturant.ShowOrderCount();

            myResturant.MakeLine();

            myResturant.CreateOrder(order4);

            myResturant.ShowOrderCount();

            myResturant.HandleOrder(order2);

            myResturant.HandleOrder(order3);

            myResturant.ShowOrderCount();

            myResturant.MakeLine();

            myResturant.ShowNextOrder();

            myResturant.HandleOrder(order4);

            myResturant.ShowNextOrder();
        }
    }
}
