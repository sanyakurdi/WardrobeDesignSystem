using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WardrobeDesignSystem.Data;
using WardrobeDesignSystem.Models;
using System.Threading.Tasks;
using System;

namespace WardrobeDesignSystem.Controllers
{
    public class WardrobeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public WardrobeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Wardrobe
        public async Task<IActionResult> Index()
        {
            var wardrobes = await _context.Wardrobes.Include(w => w.Order).ToListAsync();
            return View(wardrobes);
        }

        // GET: Wardrobe/Create
        public async Task<IActionResult> Create()
        {
            var materials = await _context.Materials.ToListAsync();
            ViewBag.Materials = materials;
            Console.WriteLine($"Загружено материалов: {(materials != null ? materials.Count : 0)}");
            return View();
        }

        // POST: Wardrobe/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Wardrobe wardrobe)
        {
            if (ModelState.IsValid)
            {
                var material = await _context.Materials.FirstOrDefaultAsync(m => m.Name == wardrobe.Material);
                if (material == null)
                {
                    ModelState.AddModelError("Material", "Выбранный материал не найден.");
                    ViewBag.Materials = await _context.Materials.ToListAsync();
                    return View(wardrobe);
                }

                // Расчет стоимости
                decimal area = (decimal)(wardrobe.Width * wardrobe.Height) / 10000;
                decimal baseCost = material.PricePerSquareMeter * area;

                decimal multiplier = 1.0m;
                if (wardrobe.HasFloor) multiplier += 0.10m;
                if (wardrobe.HasCeiling) multiplier += 0.10m;
                if (wardrobe.HasBackWall) multiplier += 0.15m;
                if (wardrobe.HasMezzanine) multiplier += 0.20m;

                decimal totalCost = baseCost * multiplier;

                // Учет внутреннего наполнения
                if (wardrobe.HasInternalLighting) totalCost += 1000;
                if (wardrobe.HasClothingRod) totalCost += 500;
                if (wardrobe.HasMirror) totalCost += 1500;
                if (wardrobe.HasBuiltInSocket) totalCost += 800;
                if (wardrobe.HasPullOutIroningBoard) totalCost += 2000;

                wardrobe.TotalCost = totalCost;

                try
                {
                    _context.Add(wardrobe);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Шкаф успешно создан! Финальная стоимость: {wardrobe.TotalCost} руб.";
                    ViewBag.TotalCost = wardrobe.TotalCost;
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Ошибка при сохранении данных. Попробуйте снова.");
                    ViewBag.Materials = await _context.Materials.ToListAsync();
                    return View(wardrobe);
                }
            }

            ViewBag.Materials = await _context.Materials.ToListAsync();
            return View(wardrobe);
        }

        // GET: Wardrobe/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var wardrobe = await _context.Wardrobes.FindAsync(id);
            if (wardrobe == null)
            {
                return NotFound();
            }

            var materials = await _context.Materials.ToListAsync();
            ViewBag.Materials = materials;
            Console.WriteLine($"Edit GET: Загружено материалов: {(materials != null ? materials.Count : 0)}");
            return View(wardrobe);
        }

        // POST: Wardrobe/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Wardrobe wardrobe)
        {
            if (id != wardrobe.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var material = await _context.Materials.FirstOrDefaultAsync(m => m.Name == wardrobe.Material);
                if (material == null)
                {
                    ModelState.AddModelError("Material", "Выбранный материал не найден.");
                    var materials = await _context.Materials.ToListAsync();
                    ViewBag.Materials = materials;
                    Console.WriteLine($"Edit POST: Загружено материалов после ошибки материала: {(materials != null ? materials.Count : 0)}");
                    return View(wardrobe);
                }

                // Расчет стоимости
                decimal area = (decimal)(wardrobe.Width * wardrobe.Height) / 10000;
                decimal baseCost = material.PricePerSquareMeter * area;

                decimal multiplier = 1.0m;
                if (wardrobe.HasFloor) multiplier += 0.10m;
                if (wardrobe.HasCeiling) multiplier += 0.10m;
                if (wardrobe.HasBackWall) multiplier += 0.15m;
                if (wardrobe.HasMezzanine) multiplier += 0.20m;

                wardrobe.TotalCost = baseCost * multiplier;

                try
                {
                    Console.WriteLine($"Попытка обновить шкаф ID {wardrobe.Id}: Width={wardrobe.Width}, Height={wardrobe.Height}, TotalCost={wardrobe.TotalCost}");
                    _context.Update(wardrobe);
                    await _context.SaveChangesAsync();
                    Console.WriteLine($"Шкаф ID {wardrobe.Id} успешно обновлен.");

                    // Обновление TotalAmount связанного заказа
                    if (wardrobe.OrderId.HasValue)
                    {
                        var order = await _context.Orders
                            .Include(o => o.Wardrobes)
                            .FirstOrDefaultAsync(o => o.Id == wardrobe.OrderId);
                        if (order != null)
                        {
                            order.TotalAmount = order.Wardrobes.Sum(w => w.TotalCost);
                            await _context.SaveChangesAsync();
                            Console.WriteLine($"Обновлен заказ ID {order.Id}: TotalAmount={order.TotalAmount}");
                        }
                    }

                    TempData["SuccessMessage"] = "Шкаф успешно обновлен!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка обновления шкафа: {ex.Message}");
                    Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                    ModelState.AddModelError("", "Ошибка при обновлении шкафа. Попробуйте снова.");
                }
            }

            var materialsOnError = await _context.Materials.ToListAsync();
            ViewBag.Materials = materialsOnError;
            Console.WriteLine($"Edit POST: Загружено материалов при ошибке: {(materialsOnError != null ? materialsOnError.Count : 0)}");
            return View(wardrobe);
        }

        // GET: Wardrobe/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var wardrobe = await _context.Wardrobes
                .Include(w => w.Order)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (wardrobe == null)
            {
                return NotFound();
            }

            return View(wardrobe);
        }

        // POST: Wardrobe/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var wardrobe = await _context.Wardrobes.FindAsync(id);
                if (wardrobe != null)
                {
                    var orderId = wardrobe.OrderId;
                    _context.Wardrobes.Remove(wardrobe);
                    await _context.SaveChangesAsync();
                    Console.WriteLine($"Шкаф ID {id} успешно удален.");

                    // Обновление TotalAmount связанного заказа
                    if (orderId.HasValue)
                    {
                        var order = await _context.Orders
                            .Include(o => o.Wardrobes)
                            .FirstOrDefaultAsync(o => o.Id == orderId);
                        if (order != null)
                        {
                            order.TotalAmount = order.Wardrobes.Sum(w => w.TotalCost);
                            await _context.SaveChangesAsync();
                            Console.WriteLine($"Обновлен заказ ID {orderId}: TotalAmount={order.TotalAmount}");
                        }
                    }

                    TempData["SuccessMessage"] = "Шкаф успешно удален!";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка удаления шкафа: {ex.Message}");
                Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                TempData["ErrorMessage"] = "Ошибка при удалении шкафа. Попробуйте снова.";
                return RedirectToAction(nameof(Delete), new { id });
            }

            return RedirectToAction(nameof(Index));
        }
    }
}