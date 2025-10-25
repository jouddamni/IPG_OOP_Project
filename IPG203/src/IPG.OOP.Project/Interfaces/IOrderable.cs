namespace IPG.OOP.Project.Interfaces
{
    // 1. Abstraction: Interface
    // واجهة أساسية تحدد العمليات الأساسية التي يمكن طلبها
    public interface IOrderable
    {
        // خاصية للقراءة فقط لاسم العنصر
        string Name { get; }

        // خاصية للقراءة فقط لسعر الوحدة
        decimal UnitPrice { get; }

        // خاصية لحساب السعر الإجمالي
        decimal CalculateTotal();
    }
}
