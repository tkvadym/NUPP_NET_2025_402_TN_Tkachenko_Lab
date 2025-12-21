using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurant.Common;
using Restaurant.Infrastructure;
using Restaurant.Infrastructure.Models;
using Restaurant.REST.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Restaurant.REST.Controllers
{
    /// <summary>
    /// Контролер для управління стравами (Dishes)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class DishesController : ControllerBase
    {
        private readonly ICrudServiceAsyncModel<DishModel> _dishService;
        private readonly ICrudServiceAsyncModel<MenuItemModel> _menuItemService;
        private readonly RestaurantContext _context;

        public DishesController(
            ICrudServiceAsyncModel<DishModel> dishService,
            ICrudServiceAsyncModel<MenuItemModel> menuItemService,
            RestaurantContext context)
        {
            _dishService = dishService;
            _menuItemService = menuItemService;
            _context = context;
        }

        /// <summary>
        /// Отримати всі страви
        /// </summary>
        /// <returns>Список всіх страв</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DishDto>>> GetAllDishes()
        {
            var dishes = await _context.Dishes
                .Include(d => d.MenuItem)
                .ToListAsync();
            var result = dishes.Select(d => MapToDto(d)).ToList();
            return Ok(result);
        }

        /// <summary>
        /// Отримати страву за ID
        /// </summary>
        /// <param name="id">Ідентифікатор страви</param>
        /// <returns>Страва або 404 якщо не знайдено</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<DishDto>> GetDishById(Guid id)
        {
            var dish = await _context.Dishes
                .Include(d => d.MenuItem)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (dish == null)
            {
                return NotFound($"Страву з ID {id} не знайдено");
            }

            return Ok(MapToDto(dish));
        }

        /// <summary>
        /// Створити нову страву
        /// </summary>
        /// <param name="createDto">Дані для створення страви</param>
        /// <returns>Створена страва</returns>
        [Authorize(Roles = "Manager,Admin")]
        [HttpPost]
        public async Task<ActionResult<DishDto>> CreateDish([FromBody] CreateDishDto createDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Створюємо MenuItem
            var menuItem = new MenuItemModel
            {
                Id = Guid.NewGuid(),
                Name = createDto.Name,
                Price = createDto.Price,
                Description = createDto.Description,
                Discriminator = "Dish"
            };

            await _menuItemService.CreateAsync(menuItem);

            // Створюємо Dish
            var dish = new DishModel
            {
                Id = Guid.NewGuid(),
                MenuItemId = menuItem.Id,
                MenuItem = menuItem,
                Calories = createDto.Calories,
                CuisineType = createDto.CuisineType,
                IsVegetarian = createDto.IsVegetarian
            };

            var created = await _dishService.CreateAsync(dish);
            if (!created)
            {
                return StatusCode(500, "Помилка при створенні страви");
            }

            return CreatedAtAction(nameof(GetDishById), new { id = dish.Id }, MapToDto(dish));
        }

        /// <summary>
        /// Оновити страву
        /// </summary>
        /// <param name="id">Ідентифікатор страви</param>
        /// <param name="updateDto">Дані для оновлення</param>
        /// <returns>Оновлена страва або 404 якщо не знайдено</returns>
        [Authorize(Roles = "Manager,Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<DishDto>> UpdateDish(Guid id, [FromBody] UpdateDishDto updateDto)
        {
            var dish = await _context.Dishes
                .Include(d => d.MenuItem)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (dish == null)
            {
                return NotFound($"Страву з ID {id} не знайдено");
            }

            // Оновлюємо MenuItem
            if (dish.MenuItem != null)
            {
                if (!string.IsNullOrEmpty(updateDto.Name))
                    dish.MenuItem.Name = updateDto.Name;
                if (updateDto.Price.HasValue)
                    dish.MenuItem.Price = updateDto.Price.Value;
                if (!string.IsNullOrEmpty(updateDto.Description))
                    dish.MenuItem.Description = updateDto.Description;

                await _menuItemService.UpdateAsync(dish.MenuItem);
            }

            // Оновлюємо Dish
            if (updateDto.Calories.HasValue)
                dish.Calories = updateDto.Calories.Value;
            if (!string.IsNullOrEmpty(updateDto.CuisineType))
                dish.CuisineType = updateDto.CuisineType;
            if (updateDto.IsVegetarian.HasValue)
                dish.IsVegetarian = updateDto.IsVegetarian.Value;

            var updated = await _dishService.UpdateAsync(dish);
            if (!updated)
            {
                return StatusCode(500, "Помилка при оновленні страви");
            }

            return Ok(MapToDto(dish));
        }

        /// <summary>
        /// Видалити страву
        /// </summary>
        /// <param name="id">Ідентифікатор страви</param>
        /// <returns>204 No Content або 404 якщо не знайдено</returns>
        [Authorize(Roles = "Manager,Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDish(Guid id)
        {
            var dish = await _context.Dishes
                .Include(d => d.MenuItem)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (dish == null)
            {
                return NotFound($"Страву з ID {id} не знайдено");
            }

            var deleted = await _dishService.RemoveAsync(dish);
            if (!deleted)
            {
                return StatusCode(500, "Помилка при видаленні страви");
            }

            return NoContent();
        }

        /// <summary>
        /// Отримати страви з пагінацією
        /// </summary>
        /// <param name="page">Номер сторінки (починаючи з 0)</param>
        /// <param name="amount">Кількість елементів на сторінці</param>
        /// <returns>Список страв</returns>
        [HttpGet("page/{page}/amount/{amount}")]
        public async Task<ActionResult<IEnumerable<DishDto>>> GetDishesPaginated(int page, int amount)
        {
            if (page < 0 || amount <= 0)
            {
                return BadRequest("Номер сторінки повинен бути >= 0, кількість елементів повинна бути > 0");
            }

            var dishes = await _context.Dishes
                .Include(d => d.MenuItem)
                .Skip(page * amount)
                .Take(amount)
                .ToListAsync();
            var result = dishes.Select(d => MapToDto(d)).ToList();
            return Ok(result);
        }

        private DishDto MapToDto(DishModel dish)
        {
            return new DishDto
            {
                Id = dish.Id,
                Name = dish.MenuItem?.Name ?? "Невідомо",
                Price = dish.MenuItem?.Price ?? 0,
                Description = dish.MenuItem?.Description ?? "",
                Calories = dish.Calories,
                CuisineType = dish.CuisineType,
                IsVegetarian = dish.IsVegetarian
            };
        }
    }
}