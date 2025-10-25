namespace IPG.OOP.Project.Helpers
{
    // 5. Static Classes & Members: Static Class
    // صف ساكن يحتوي على دوال للتحقق من صحة البيانات
    public static class ValidationHelper
    {
        // 5. Static Classes & Members: Static Method
        /// <summary>
        /// يتحقق من أن السعر لا يقل عن الصفر.
        /// </summary>
        public static bool IsPriceValid(decimal price)
        {
            return price >= 0;
        }

        // 5. Static Classes & Members: Static Method
        /// <summary>
        /// يتحقق من أن الاسم ليس فارغًا أو مسافات بيضاء.
        /// </summary>
        public static bool IsNameValid(string name)
        {
            return !string.IsNullOrWhiteSpace(name);
        }
    }
}
