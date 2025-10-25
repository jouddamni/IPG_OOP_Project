using IPG.OOP.Project.Abstracts;

namespace IPG.OOP.Project.Entities
{
    // 2. Inheritance: Derived Class 2
    public class ServiceOrder : OrderBase
    {
        private const decimal ServiceFeePercentage = 0.10m; // 10%

        public ServiceOrder(string name, decimal unitPrice) : base(name, unitPrice)
        {
        }

        // 2. Polymorphism: Override
        // تطبيق الدالة المجردة لحساب الإجمالي للخدمة مع إضافة رسوم خدمة
        public override decimal CalculateTotal()
        {
            decimal subtotal = Quantity * UnitPrice;
            decimal serviceFee = subtotal * ServiceFeePercentage;
            return subtotal + serviceFee;
        }
    }
}
