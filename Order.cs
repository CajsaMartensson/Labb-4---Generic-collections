namespace Labb_4___Generic_collections
{
    internal class Order
    {
        static int orderIdCounter = 1;
        private int _orderId;
        private List<MenuItem> _orderItems;
        private int _tableNumber;

        public Order(List<MenuItem> orderItems, int tableNumber)
        {
            _orderId = orderIdCounter;
            orderIdCounter++;
            _orderItems = orderItems;
            _tableNumber = tableNumber;
        }
        public override string ToString()
        {
            return $"{_orderId}";
        }

        public void ShowCurrentOrder()
        {
            decimal total = 0;
            Console.WriteLine($"Order {_orderId}:");

            foreach (var order in _orderItems)
            {
                Console.WriteLine("1 st " + order.Name);
                total += order.Price;
            }

            Console.WriteLine($"Summa: {total:C}\n" +
                $"Till bord nummer {_tableNumber}");
        }
    }
}
