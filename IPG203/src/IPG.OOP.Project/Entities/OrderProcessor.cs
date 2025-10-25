using IPG.OOP.Project.Interfaces;

namespace IPG.OOP.Project.Entities
{
    // 2. Polymorphism: Class containing a list of derived objects
    public class OrderProcessor
    {
        // 2. Polymorphism: List of derived objects (IOrderable)
        private readonly List<IOrderable> _items;

        // 5. Static Classes & Members: Static Property
        // خاصية ساكنة لحساب العدد الإجمالي للعناصر المعالجة
        public static int TotalItemsProcessed { get; private set; }

        public OrderProcessor()
        {
            _items = new List<IOrderable>();
        }

        public void AddItem(IOrderable item)
        {
            _items.Add(item);
            TotalItemsProcessed++;
        }

        public decimal CalculateGrandTotal()
        {
            decimal grandTotal = 0;
            // 2. Polymorphism: Iterating over the list and calling the common method
            foreach (var item in _items)
            {
                grandTotal += item.CalculateTotal();
            }
            return grandTotal;
        }

        public void DisplayItems()
        {
            Console.WriteLine("\n--- Order Details ---");
            foreach (var item in _items)
            {
                // استخدام تعدد الأشكال لطباعة التفاصيل
                Console.WriteLine($"- {item.Name} (Price: {item.UnitPrice:C}, Total: {item.CalculateTotal():C})");
            }
            Console.WriteLine("---------------------\n");
        }
    }
}
