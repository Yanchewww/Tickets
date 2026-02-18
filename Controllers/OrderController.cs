using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Tickets.Data;
using Tickets.Models;

namespace Tickets.Controllers
{
    [Authorize] // Само логнати потребители имат достъп
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrderController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // 1. Форма за резервация (Book)
        public async Task<IActionResult> Book(int flightId)
        {
            var fl = await _context.Flights.FindAsync(flightId);
            if (fl == null) return NotFound();

            // Подготвяме модел за изгледа
            var order = new Order
            {
                FlightId = flightId,
                Flight = fl
            };
            return View(order);
        }

        // 2. Обработка на поръчката
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmBooking(int flightId, int ticketsCount)
        {
            // Взимаме ID на текущия потребител
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var order = new Order
            {
                FlightId = flightId,
                CustomerId = userId,
                TicketsCount = ticketsCount,
                OrderedOn = DateTime.Now
            };

            if (ticketsCount > 0)
            {
                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(MyFlights));
            }

            return RedirectToAction("Book", new { flightId = flightId });
        }

        // 3. Моите събития (My Events)
        public async Task<IActionResult> MyFlights()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Взимаме поръчките на потребителя заедно с информацията за събитията
            var myOrders = await _context.Orders
                .Include(o => o.Flight)
                .Where(o => o.CustomerId == userId)
                .OrderByDescending(o => o.OrderedOn)
                .ToListAsync();

            return View(myOrders);
        }

        // 4. Всички поръчки (Само за Администратор)
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> AllOrders()
        {
            var allOrders = await _context.Orders
                .Include(o => o.Flight)
                .Include(o => o.Customer)
                .OrderByDescending(o => o.OrderedOn)
                .ToListAsync();

            return View(allOrders);
        }
    }
}
