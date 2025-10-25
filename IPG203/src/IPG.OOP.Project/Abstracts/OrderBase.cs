using IPG.OOP.Project.Interfaces;

namespace IPG.OOP.Project.Abstracts
{
    // 1. Abstraction: Abstract Class
    // صف مجرد يطبق الواجهة ويحتوي على خصائص مشتركة ودالة مجردة
    public abstract class OrderBase : IOrderable
    {
        // 3. Encapsulation: Private Fields
        private readonly string _name;
        private readonly decimal _unitPrice;
        private int _quantity;

        // 4. Delegates & Events: Delegate Definition
        // تعريف مفوض يستخدم للإبلاغ عن تغيير في الكمية
        public delegate void QuantityChangedHandler(string itemName, int newQuantity);

        // 4. Delegates & Events: Event
        // حدث يطلق عند تغيير الكمية
        public event QuantityChangedHandler? QuantityChanged;

        // 3. Encapsulation: Constructor for immutable fields
        public OrderBase(string name, decimal unitPrice)
        {
            _name = name;
            _unitPrice = unitPrice;
        }

        // 3. Encapsulation: Property (Read-Only)
        public string Name => _name;

        // 3. Encapsulation: Property (Read-Only)
        public decimal UnitPrice => _unitPrice;

        // 3. Encapsulation: Property (Read/Write with internal logic)
        public int Quantity
        {
            get => _quantity;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Quantity cannot be negative.");
                }

                if (_quantity != value)
                {
                    _quantity = value;
                    // 4. Delegates & Events: Event Invocation
                    QuantityChanged?.Invoke(Name, _quantity);
                }
            }
        }

        // 1. Abstraction: Abstract Method
        // دالة مجردة يجب على الصفوف المشتقة تطبيقها
        public abstract decimal CalculateTotal();
    }
}
