using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WardrobeDesignSystem.Data;
using WardrobeDesignSystem.Models;
using System.Threading.Tasks;
using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WardrobeDesignSystem.Controllers
{
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Order
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders.Include(o => o.Wardrobes).ToListAsync();
            return View(orders);
        }

        // POST: Order/Pay/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Pay(int id)
        {
            try
            {
                var order = await _context.Orders.FindAsync(id);
                if (order == null)
                {
                    TempData["ErrorMessage"] = "Заказ не найден.";
                    return RedirectToAction(nameof(Index));
                }

                if (order.IsPaid)
                {
                    TempData["ErrorMessage"] = "Заказ уже оплачен.";
                    return RedirectToAction(nameof(Index));
                }

                order.IsPaid = true;
                order.PaymentTime = DateTime.Now;
                await _context.SaveChangesAsync();
                Console.WriteLine($"Заказ ID {id} успешно оплачен.");
                TempData["SuccessMessage"] = "Заказ успешно оплачен!";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка оплаты заказа: {ex.Message}");
                Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                TempData["ErrorMessage"] = "Ошибка при обработке оплаты. Попробуйте снова.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Order/Create
        public async Task<IActionResult> Create()
        {
            var model = new OrderViewModel
            {
                AvailableWardrobes = await _context.Wardrobes
                    .Where(w => w.OrderId == null)
                    .Select(w => new SelectListItem
                    {
                        Value = w.Id.ToString(),
                        Text = $"{w.Width} x {w.Height} x {w.Depth} см, Материал: {w.Material}, Цвет: {w.Color}"
                    })
                    .ToListAsync()
            };
            Console.WriteLine($"Create GET: Доступно шкафов: {model.AvailableWardrobes.Count}");
            return View(model);
        }

        // POST: Order/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrderViewModel model)
        {
            Console.WriteLine($"POST Order/Create: ClientName={model.ClientName}, ClientPhone={model.ClientPhone}, " +
                              $"SelectedWardrobeIds={(model.SelectedWardrobeIds != null ? string.Join(",", model.SelectedWardrobeIds) : "null")}");

            // Очистка ошибок, связанных с Wardrobes, так как оно не обязательно
            if (ModelState.ContainsKey("Wardrobes"))
            {
                ModelState.Remove("Wardrobes");
            }

            if (ModelState.IsValid)
            {
                var order = new Order
                {
                    ClientName = model.ClientName,
                    ClientPhone = model.ClientPhone,
                    OrderDate = DateTime.Now,
                    IsPaid = false,
                    TotalAmount = 0
                };

                try
                {
                    _context.Add(order);
                    await _context.SaveChangesAsync();
                    Console.WriteLine($"Заказ ID {order.Id} успешно сохранен.");

                    // Привязка выбранных шкафов
                    if (model.SelectedWardrobeIds != null && model.SelectedWardrobeIds.Any())
                    {
                        var wardrobes = await _context.Wardrobes
                            .Where(w => model.SelectedWardrobeIds.Contains(w.Id) && w.OrderId == null)
                            .ToListAsync();
                        foreach (var wardrobe in wardrobes)
                        {
                            wardrobe.OrderId = order.Id;
                            order.TotalAmount += wardrobe.TotalCost;
                        }
                        await _context.SaveChangesAsync();
                        Console.WriteLine($"Привязаны шкафы: {string.Join(", ", wardrobes.Select(w => w.Id))}");
                    }
                    else
                    {
                        Console.WriteLine("Шкафы не выбраны.");
                    }

                    TempData["SuccessMessage"] = "Заказ успешно создан!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка сохранения заказа: {ex.Message}");
                    Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                    ModelState.AddModelError("", "Ошибка при сохранении заказа. Попробуйте снова.");
                }
            }
            else
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                Console.WriteLine($"Ошибки валидации модели: {string.Join(", ", errors)}");
                TempData["ErrorMessage"] = "Пожалуйста, исправьте ошибки в форме: " + string.Join(", ", errors);
            }

            // Восстановить список доступных шкафов при ошибке
            model.AvailableWardrobes = await _context.Wardrobes
                .Where(w => w.OrderId == null)
                .Select(w => new SelectListItem
                {
                    Value = w.Id.ToString(),
                    Text = $"{w.Width} x {w.Height} x {w.Depth} см, Материал: {w.Material}, Цвет: {w.Color}"
                })
                .ToListAsync();
            return View(model);
        }

        // GET: Order/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Wardrobes)
                .FirstOrDefaultAsync(o => o.Id == id);
            if (order == null)
            {
                return NotFound();
            }

            var model = new OrderViewModel
            {
                Id = order.Id,
                ClientName = order.ClientName,
                ClientPhone = order.ClientPhone,
                SelectedWardrobeIds = order.Wardrobes.Select(w => w.Id).ToArray(),
                AvailableWardrobes = await _context.Wardrobes
                    .Where(w => w.OrderId == null || w.OrderId == id)
                    .Select(w => new SelectListItem
                    {
                        Value = w.Id.ToString(),
                        Text = $"{w.Width} x {w.Height} x {w.Depth} см, Материал: {w.Material}, Цвет: {w.Color}"
                    })
                    .ToListAsync()
            };
            Console.WriteLine($"Edit GET: Доступно шкафов: {model.AvailableWardrobes.Count}, Выбрано: {(model.SelectedWardrobeIds != null ? model.SelectedWardrobeIds.Length : 0)}");
            return View(model);
        }

        // POST: Order/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, OrderViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            // Очистка ошибок, связанных с Wardrobes
            if (ModelState.ContainsKey("Wardrobes"))
            {
                ModelState.Remove("Wardrobes");
            }

            if (ModelState.IsValid)
            {
                var order = await _context.Orders
                    .Include(o => o.Wardrobes)
                    .FirstOrDefaultAsync(o => o.Id == id);
                if (order == null)
                {
                    return NotFound();
                }

                try
                {
                    order.ClientName = model.ClientName;
                    order.ClientPhone = model.ClientPhone;

                    // Отвязка старых шкафов
                    foreach (var wardrobe in order.Wardrobes)
                    {
                        wardrobe.OrderId = null;
                    }

                    order.TotalAmount = 0;
                    if (model.SelectedWardrobeIds != null && model.SelectedWardrobeIds.Any())
                    {
                        var wardrobes = await _context.Wardrobes
                            .Where(w => model.SelectedWardrobeIds.Contains(w.Id) && (w.OrderId == null || w.OrderId == id))
                            .ToListAsync();
                        foreach (var wardrobe in wardrobes)
                        {
                            wardrobe.OrderId = order.Id;
                            order.TotalAmount += wardrobe.TotalCost;
                        }
                    }

                    await _context.SaveChangesAsync();
                    Console.WriteLine($"Заказ ID {order.Id} успешно обновлен.");
                    TempData["SuccessMessage"] = "Заказ успешно обновлен!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка обновления заказа: {ex.Message}");
                    Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                    ModelState.AddModelError("", "Ошибка при обновлении заказа. Попробуйте снова.");
                }
            }
            else
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                Console.WriteLine($"Ошибки валидации модели: {string.Join(", ", errors)}");
                TempData["ErrorMessage"] = "Пожалуйста, исправьте ошибки в форме: " + string.Join(", ", errors);
            }

            // Восстановить список доступных шкафов при ошибке
            model.AvailableWardrobes = await _context.Wardrobes
                .Where(w => w.OrderId == null || w.OrderId == id)
                .Select(w => new SelectListItem
                {
                    Value = w.Id.ToString(),
                    Text = $"{w.Width} x {w.Height} x {w.Depth} см, Материал: {w.Material}, Цвет: {w.Color}"
                })
                .ToListAsync();
            return View(model);
        }

        // GET: Order/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Wardrobes)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: Order/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var order = await _context.Orders
                    .Include(o => o.Wardrobes)
                    .FirstOrDefaultAsync(o => o.Id == id);
                if (order != null)
                {
                    foreach (var wardrobe in order.Wardrobes)
                    {
                        wardrobe.OrderId = null; // Отвязываем шкафы
                    }
                    _context.Orders.Remove(order);
                    await _context.SaveChangesAsync();
                    Console.WriteLine($"Заказ ID {id} успешно удален.");
                    TempData["SuccessMessage"] = "Заказ успешно удален!";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка удаления заказа: {ex.Message}");
                Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                TempData["ErrorMessage"] = "Ошибка при удалении заказа. Попробуйте снова.";
                return RedirectToAction(nameof(Delete), new { id });
            }

            return RedirectToAction(nameof(Index));
        }
    }
}