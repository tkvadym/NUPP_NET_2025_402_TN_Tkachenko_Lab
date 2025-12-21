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
    /// Контролер для управління напоями (Beverages)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class BeveragesController : ControllerBase
    {
        private readonly ICrudServiceAsyncModel<BeverageModel> _beverageService;
        private readonly ICrudServiceAsyncModel<MenuItemModel> _menuItemService;
        private readonly RestaurantContext _context;

        public BeveragesController(
            ICrudServiceAsyncModel<BeverageModel> beverageService,
            ICrudServiceAsyncModel<MenuItemModel> menuItemService,
            RestaurantContext context)
        {
            _beverageService = beverageService;
            _menuItemService = menuItemService;
            _context = context;
        }

        /// <summary>
        /// Отримати всі напої
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BeverageDto>>> GetAllBeverages()
        {
            var beverages = await _context.Beverages
                .Include(b => b.MenuItem)
                .ToListAsync();
            var result = beverages.Select(b => MapToDto(b)).ToList();
            return Ok(result);
        }

        /// <summary>
        /// Отримати напій за ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<BeverageDto>> GetBeverageById(Guid id)
        {
            var beverage = await _context.Beverages
                .Include(b => b.MenuItem)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (beverage == null)
            {
                return NotFound($"Напій з ID {id} не знайдено");
            }

            return Ok(MapToDto(beverage));
        }

        /// <summary>
        /// Створити новий напій
        /// </summary>
        [Authorize(Roles = "Manager,Admin")]
        [HttpPost]
        public async Task<ActionResult<BeverageDto>> CreateBeverage([FromBody] CreateBeverageDto createDto)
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
                Discriminator = "Beverage"
            };

            await _menuItemService.CreateAsync(menuItem);

            var beverage = new BeverageModel
            {
                Id = Guid.NewGuid(),
                MenuItemId = menuItem.Id,
                MenuItem = menuItem,
                Volume = createDto.Volume,
                IsAlcoholic = createDto.IsAlcoholic,
                Temperature = createDto.Temperature
            };

            var created = await _beverageService.CreateAsync(beverage);
            if (!created)
            {
                return StatusCode(500, "Помилка при створенні напою");
            }

            return CreatedAtAction(nameof(GetBeverageById), new { id = beverage.Id }, MapToDto(beverage));
        }

        /// <summary>
        /// Оновити напій
        /// </summary>
        [Authorize(Roles = "Manager,Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<BeverageDto>> UpdateBeverage(Guid id, [FromBody] UpdateBeverageDto updateDto)
        {
            var beverage = await _context.Beverages
                .Include(b => b.MenuItem)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (beverage == null)
            {
                return NotFound($"Напій з ID {id} не знайдено");
            }

            if (beverage.MenuItem != null)
            {
                if (!string.IsNullOrEmpty(updateDto.Name))
                    beverage.MenuItem.Name = updateDto.Name;
                if (updateDto.Price.HasValue)
                    beverage.MenuItem.Price = updateDto.Price.Value;
                if (!string.IsNullOrEmpty(updateDto.Description))
                    beverage.MenuItem.Description = updateDto.Description;

                await _menuItemService.UpdateAsync(beverage.MenuItem);
            }

            if (updateDto.Volume.HasValue)
                beverage.Volume = updateDto.Volume.Value;
            if (updateDto.IsAlcoholic.HasValue)
                beverage.IsAlcoholic = updateDto.IsAlcoholic.Value;
            if (!string.IsNullOrEmpty(updateDto.Temperature))
                beverage.Temperature = updateDto.Temperature;

            var updated = await _beverageService.UpdateAsync(beverage);
            if (!updated)
            {
                return StatusCode(500, "Помилка при оновленні напою");
            }

            return Ok(MapToDto(beverage));
        }

        /// <summary>
        /// Видалити напій
        /// </summary>
        [Authorize(Roles = "Manager,Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBeverage(Guid id)
        {
            var beverage = await _context.Beverages
                .Include(b => b.MenuItem)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (beverage == null)
            {
                return NotFound($"Напій з ID {id} не знайдено");
            }

            var deleted = await _beverageService.RemoveAsync(beverage);
            if (!deleted)
            {
                return StatusCode(500, "Помилка при видаленні напою");
            }

            return NoContent();
        }

        /// <summary>
        /// Отримати напої з пагінацією
        /// </summary>
        [HttpGet("page/{page}/amount/{amount}")]
        public async Task<ActionResult<IEnumerable<BeverageDto>>> GetBeveragesPaginated(int page, int amount)
        {
            if (page < 0 || amount <= 0)
            {
                return BadRequest("Номер сторінки повинен бути >= 0, кількість елементів повинна бути > 0");
            }

            var beverages = await _context.Beverages
                .Include(b => b.MenuItem)
                .Skip(page * amount)
                .Take(amount)
                .ToListAsync();
            var result = beverages.Select(b => MapToDto(b)).ToList();
            return Ok(result);
        }

        private BeverageDto MapToDto(BeverageModel beverage)
        {
            return new BeverageDto
            {
                Id = beverage.Id,
                Name = beverage.MenuItem?.Name ?? "Невідомо",
                Price = beverage.MenuItem?.Price ?? 0,
                Description = beverage.MenuItem?.Description ?? "",
                Volume = beverage.Volume,
                IsAlcoholic = beverage.IsAlcoholic,
                Temperature = beverage.Temperature
            };
        }
    }
}