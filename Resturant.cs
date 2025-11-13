namespace Labb_4___Generic_collections
{
    internal class Resturant
    {
        public List<MenuItem> menu;
        public Queue<Order> orders;

        public Resturant()
        {
            menu = new List<MenuItem>();
            orders = new Queue<Order>();
        }

        public void AddtoMenu(MenuItem menuItem)
        {
            menu.Add(menuItem);
            Console.WriteLine($"{menuItem.Name} har lagts till i menyn.");
        }

        public void ShowMenu()
        {
            Console.WriteLine("Meny:");
            foreach (var item in menu)
            {
                Console.WriteLine(item);
            }
        }

        //Add a new order to the queue
        public void CreateOrder(Order order)
        {
            orders.Enqueue(order);
            Console.WriteLine($"Beställning {order} har lagts till.");
        }

        //Handle the first order in queue and removes it from the queue
        public void HandleOrder(Order order)
        {
            orders.Dequeue();
            Console.WriteLine($"\nOrder {order} färdig.");
        }

        //Show current orders in queue
        public void ShowOrders()
        {
            Console.WriteLine("Aktuella beställningar:");
            foreach (var order in orders)
            {
                order.ShowCurrentOrder();
                Console.WriteLine("");
            }
        }

        public void ShowNextOrder()
        {
            if (orders.Count > 0)
            {
                Console.WriteLine("\nNästa order i kön:");
                orders.Peek().ShowCurrentOrder();
            }
            else
            {
                Console.WriteLine("\nDet finns inga väntade ordrar i kön just nu.");
            }
        }

        //Print the amount of orders in the queue
        public void ShowOrderCount()
        {
            int orderAmount = 0;
            foreach (var order in orders)
            {
                orderAmount++;
            }
            Console.WriteLine($"\nDet är {orderAmount} ordrar i kön.");
        }

        public void MakeLine()
        {
            Console.WriteLine("---------------");
        }
    }
}
