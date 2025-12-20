using Restaurant.Infrastructure.Models;

namespace Restaurant.Common
{
    public static class ModelMapper
    {
        // Конвертація MenuItem -> MenuItemModel
        public static MenuItemModel ToModel(MenuItem item)
        {
            return new MenuItemModel
            {
                Id = item.Id,
                Name = item.Name,
                Price = item.Price,
                Description = item.Description,
                Discriminator = item.GetType().Name
            };
        }

        // Конвертація Dish -> DishModel
        public static DishModel ToModel(Dish dish, MenuItemModel menuItem)
        {
            return new DishModel
            {
                Id = dish.Id,
                MenuItemId = menuItem.Id,
                MenuItem = menuItem,
                Calories = dish.Calories,
                CuisineType = dish.CuisineType,
                IsVegetarian = dish.IsVegetarian
            };
        }

        // Конвертація Beverage -> BeverageModel
        public static BeverageModel ToModel(Beverage beverage, MenuItemModel menuItem)
        {
            return new BeverageModel
            {
                Id = beverage.Id,
                MenuItemId = menuItem.Id,
                MenuItem = menuItem,
                Volume = beverage.Volume,
                IsAlcoholic = beverage.IsAlcoholic,
                Temperature = beverage.Temperature
            };
        }

        // Конвертація Dessert -> DessertModel
        public static DessertModel ToModel(Dessert dessert, MenuItemModel menuItem)
        {
            return new DessertModel
            {
                Id = dessert.Id,
                MenuItemId = menuItem.Id,
                MenuItem = menuItem,
                SugarContent = dessert.SugarContent,
                Type = dessert.Type,
                IsGlutenFree = dessert.IsGlutenFree
            };
        }

        // Конвертація MenuItemModel -> MenuItem (базовий)
        public static MenuItem ToDomain(MenuItemModel model)
        {
            // Це базовий метод, конкретні типи обробляються окремо
            return null;
        }
    }
}