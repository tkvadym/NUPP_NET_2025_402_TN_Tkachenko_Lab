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
    /// Контролер для управління десертами (Desserts)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class DessertsController : ControllerBase
    {
        private readonly ICrudServiceAsyncModel<DessertModel> _dessertService;
        private readonly ICrudServiceAsyncModel<MenuItemModel> _menuItemService;
        private readonly RestaurantContext _context;

        public DessertsController(
            ICrudServiceAsyncModel<DessertModel> dessertService,
            ICrudServiceAsyncModel<MenuItemModel> menuItemService,
            RestaurantContext context)
        {
            _dessertService = dessertService;
            _menuItemService = menuItemService;
            _context = context;
        }

        /// <summary>
        /// Отримати всі десерти
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DessertDto>>> GetAllDesserts()
        {
            var desserts = await _context.Desserts
                .Include(d => d.MenuItem)
                .ToListAsync();
            var result = desserts.Select(d => MapToDto(d)).ToList();
            return Ok(result);
        }

        /// <summary>
        /// Отримати десерт за ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<DessertDto>> GetDessertById(Guid id)
        {
            var dessert = await _context.Desserts
                .Include(d => d.MenuItem)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (dessert == null)
            {
                return NotFound($"Десерт з ID {id} не знайдено");
            }

            return Ok(MapToDto(dessert));
        }

        /// <summary>
        /// Створити новий десерт
        /// </summary>
        [Authorize(Roles = "Manager,Admin")]
        [HttpPost]
        public async Task<ActionResult<DessertDto>> CreateDessert([FromBody] CreateDessertDto createDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var menuItem = new MenuItemModel
            {
                Id = Guid.NewGuid(),
                Name = createDto.Name,
                Price = createDto.Price,
                Description = createDto.Description,
                Discriminator = "Dessert"
            };

            await _menuItemService.CreateAsync(menuItem);

            var dessert = new DessertModel
            {
                Id = Guid.NewGuid(),
                MenuItemId = menuItem.Id,
                MenuItem = menuItem,
                SugarContent = createDto.SugarContent,
                Type = createDto.Type,
                IsGlutenFree = createDto.IsGlutenFree
            };

            var created = await _dessertService.CreateAsync(dessert);
            if (!created)
            {
                return StatusCode(500, "Помилка при створенні десерту");
            }

            return CreatedAtAction(nameof(GetDessertById), new { id = dessert.Id }, MapToDto(dessert));
        }

        /// <summary>
        /// Оновити десерт
        /// </summary>
        [Authorize(Roles = "Manager,Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<DessertDto>> UpdateDessert(Guid id, [FromBody] UpdateDessertDto updateDto)
        {
            var dessert = await _context.Desserts
                .Include(d => d.MenuItem)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (dessert == null)
            {
                return NotFound($"Десерт з ID {id} не знайдено");
            }

            if (dessert.MenuItem != null)
            {
                if (!string.IsNullOrEmpty(updateDto.Name))
                    dessert.MenuItem.Name = updateDto.Name;
                if (updateDto.Price.HasValue)
                    dessert.MenuItem.Price = updateDto.Price.Value;
                if (!string.IsNullOrEmpty(updateDto.Description))
                    dessert.MenuItem.Description = updateDto.Description;

                await _menuItemService.UpdateAsync(dessert.MenuItem);
            }

            if (updateDto.SugarContent.HasValue)
                dessert.SugarContent = updateDto.SugarContent.Value;
            if (!string.IsNullOrEmpty(updateDto.Type))
                dessert.Type = updateDto.Type;
            if (updateDto.IsGlutenFree.HasValue)
                dessert.IsGlutenFree = updateDto.IsGlutenFree.Value;

            var updated = await _dessertService.UpdateAsync(dessert);
            if (!updated)
            {
                return StatusCode(500, "Помилка при оновленні десерту");
            }

            return Ok(MapToDto(dessert));
        }

        /// <summary>
        /// Видалити десерт
        /// </summary>
        [Authorize(Roles = "Manager,Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDessert(Guid id)
        {
            var dessert = await _context.Desserts
                .Include(d => d.MenuItem)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (dessert == null)
            {
                return NotFound($"Десерт з ID {id} не знайдено");
            }

            var deleted = await _dessertService.RemoveAsync(dessert);
            if (!deleted)
            {
                return StatusCode(500, "Помилка при видаленні десерту");
            }

            return NoContent();
        }

        /// <summary>
        /// Отримати десерти з пагінацією
        /// </summary>
        [HttpGet("page/{page}/amount/{amount}")]
        public async Task<ActionResult<IEnumerable<DessertDto>>> GetDessertsPaginated(int page, int amount)
        {
            if (page < 0 || amount <= 0)
            {
                return BadRequest("Номер сторінки повинен бути >= 0, кількість елементів повинна бути > 0");
            }

            var desserts = await _context.Desserts
                .Include(d => d.MenuItem)
                .Skip(page * amount)
                .Take(amount)
                .ToListAsync();
            var result = desserts.Select(d => MapToDto(d)).ToList();
            return Ok(result);
        }

        private DessertDto MapToDto(DessertModel dessert)
        {
            return new DessertDto
            {
                Id = dessert.Id,
                Name = dessert.MenuItem?.Name ?? "Невідомо",
                Price = dessert.MenuItem?.Price ?? 0,
                Description = dessert.MenuItem?.Description ?? "",
                SugarContent = dessert.SugarContent,
                Type = dessert.Type,
                IsGlutenFree = dessert.IsGlutenFree
            };
        }
    }
}