using IPG.OOP.Project.Abstracts;

namespace IPG.OOP.Project.Entities
{
    // 2. Inheritance: Derived Class 3
    public class DiscountedProductOrder : OrderBase
    {
        private readonly decimal _discountRate;

        // 3. Encapsulation: Constructor for immutable fields
        public DiscountedProductOrder(string name, decimal unitPrice, decimal discountRate) : base(name, unitPrice)
        {
            if (discountRate < 0 || discountRate > 1)
            {
                throw new ArgumentException("Discount rate must be between 0 and 1.");
            }
            _discountRate = discountRate;
        }

        // 2. Polymorphism: Override
        // تطبيق الدالة المجردة لحساب الإجمالي مع تطبيق الخصم
        public override decimal CalculateTotal()
        {
            decimal subtotal = Quantity * UnitPrice;
            return subtotal * (1 - _discountRate);
        }
    }
}
