namespace Restaurant.Common
{
    // Клас з методами розширення
    public static class MenuItemExtensions
    {
        // Метод розширення для MenuItem
        public static string GetFullDescription(this MenuItem item)
        {
            return $"[{item.GetCategory()}] {item.GetInfo()}";
        }

        // Метод розширення для перевірки дорогого товару
        public static bool IsExpensive(this MenuItem item, decimal threshold = 500m)
        {
            return item.Price > threshold;
        }
    }
}