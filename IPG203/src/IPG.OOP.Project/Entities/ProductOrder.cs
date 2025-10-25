using IPG.OOP.Project.Abstracts;

namespace IPG.OOP.Project.Entities
{
    // 2. Inheritance: Derived Class 1
    public class ProductOrder : OrderBase
    {
        public ProductOrder(string name, decimal unitPrice) : base(name, unitPrice)
        {
        }

        // 2. Polymorphism: Override
        // تطبيق الدالة المجردة لحساب الإجمالي للمنتج
        public override decimal CalculateTotal()
        {
            // حساب الإجمالي: الكمية * سعر الوحدة
            return Quantity * UnitPrice;
        }
    }
}
