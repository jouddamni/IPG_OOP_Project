using IPG.OOP.Project.Abstracts;
using IPG.OOP.Project.Entities;
using IPG.OOP.Project.Helpers;

namespace IPG.OOP.Project
{
    class Program
    {
        // 4. Delegates & Events: Event Handler Method
        static void HandleQuantityChange(string itemName, int newQuantity)
        {
            Console.WriteLine($"[EVENT] Quantity for '{itemName}' changed to {newQuantity}.");
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Starting IPG OOP Project Simulation...");

            // 5. Static Classes & Members: Using Static Class for validation
            if (!ValidationHelper.IsNameValid("Test"))
            {
                Console.WriteLine("Validation failed for name.");
                return;
            }
            if (!ValidationHelper.IsPriceValid(100))
            {
                Console.WriteLine("Validation failed for price.");
                return;
            }
            Console.WriteLine("Initial Validation Passed.");

            // 2. Inheritance: Creating derived objects
            var laptop = new ProductOrder("Laptop", 1200.00m);
            var softwareLicense = new ServiceOrder("Software License", 50.00m);
            var keyboard = new DiscountedProductOrder("Mechanical Keyboard", 150.00m, 0.20m); // 20% discount

            // 4. Delegates & Events: Subscribing to the event
            laptop.QuantityChanged += HandleQuantityChange;
            softwareLicense.QuantityChanged += HandleQuantityChange;

            // 3. Encapsulation: Setting Quantity via Property (triggers event)
            laptop.Quantity = 2;
            softwareLicense.Quantity = 1;
            keyboard.Quantity = 3;

            // 3. Encapsulation: Testing read-only properties
            Console.WriteLine($"\nItem: {laptop.Name}, Unit Price: {laptop.UnitPrice:C}");

            // 5. Static Classes & Members: Using Static Property (TotalItemsProcessed is 0 before adding to processor)
            Console.WriteLine($"Total items processed before adding: {OrderProcessor.TotalItemsProcessed}");

            // 2. Polymorphism: Using the OrderProcessor
            var processor = new OrderProcessor();
            processor.AddItem(laptop);
            processor.AddItem(softwareLicense);
            processor.AddItem(keyboard);

            // 5. Static Classes & Members: Using Static Property (TotalItemsProcessed is 3 after adding)
            Console.WriteLine($"Total items processed after adding: {OrderProcessor.TotalItemsProcessed}");

            // 2. Polymorphism: Calculating total (each object uses its own overridden CalculateTotal)
            decimal grandTotal = processor.CalculateGrandTotal();

            processor.DisplayItems();

            Console.WriteLine($"Grand Total for all items: {grandTotal:C}");

            // 4. Delegates & Events: Testing event again
            Console.WriteLine("\nTesting another quantity change:");
            laptop.Quantity = 3; // This will trigger the event handler

            Console.WriteLine("\nSimulation Finished.");
        }
    }
}
