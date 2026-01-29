using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PAPP_T3.Data;
using PAPP_T3.Models;

namespace PAPP_T3.Controllers
{
    [Authorize]
    public class UserActionsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public UserActionsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> FavoriteFilters()
        {
            var userId = _userManager.GetUserId(User);
            var list = await _context.FavoriteFilters.Where(f => f.UserId == userId).ToListAsync();
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> SaveFavoriteFilter(string name, string filtersJson)
        {
            var userId = _userManager.GetUserId(User);
            var f = new FavoriteFilter { Name = name, FiltersJson = filtersJson, UserId = userId };
            _context.FavoriteFilters.Add(f);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(FavoriteFilters));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleFavoriteMarca(int marcaId)
        {
            var userId = _userManager.GetUserId(User);
            var existing = await _context.FavoriteMarcas.FirstOrDefaultAsync(f => f.UserId == userId && f.MarcaId == marcaId);
            if (existing != null)
            {
                _context.FavoriteMarcas.Remove(existing);
            }
            else
            {
                _context.FavoriteMarcas.Add(new FavoriteMarca { UserId = userId, MarcaId = marcaId });
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Carros");
        }

        [HttpPost]
        public async Task<IActionResult> Reservar(int carroId, int minutosValidade = 60)
        {
            var userId = _userManager.GetUserId(User);

            var now = DateTime.UtcNow;
            var existing = await _context.Reservas.FirstOrDefaultAsync(r => r.CarroId == carroId && !r.Cancelled && r.ExpiresAt > now);
            if (existing != null)
            {
                return BadRequest("Carro já reservado por outro utilizador.");
            }
            var reserva = new Reserva { CarroId = carroId, UserId = userId, ReservedAt = now, ExpiresAt = now.AddMinutes(minutosValidade) };
            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Carros");
        }

        [HttpGet]
        public async Task<IActionResult> Reservas()
        {
            var userId = _userManager.GetUserId(User);
            var list = await _context.Reservas.Include(r => r.Carro).Where(r => r.UserId == userId).ToListAsync();
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> CancelarReserva(int id)
        {
            var userId = _userManager.GetUserId(User);
            var r = await _context.Reservas.FindAsync(id);
            if (r == null || r.UserId != userId) return NotFound();
            r.Cancelled = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Reservas));
        }

        [HttpGet]
        public async Task<IActionResult> ScheduleVisita(int carroId)
        {
            ViewData["CarroId"] = carroId;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ScheduleVisita(int carroId, DateTime scheduledAt, string? notes)
        {
            var userId = _userManager.GetUserId(User);
            var v = new Visita { CarroId = carroId, UserId = userId, ScheduledAt = scheduledAt, Notes = notes };
            _context.Visitas.Add(v);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Carros");
        }

        [HttpGet]
        public async Task<IActionResult> Visitas()
        {
            var userId = _userManager.GetUserId(User);
            var list = await _context.Visitas.Include(v => v.Carro).Where(v => v.UserId == userId).ToListAsync();
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> Comprar(int carroId)
        {
            var userId = _userManager.GetUserId(User);

            var e = new Encomenda { CarroId = carroId, UserId = userId, Estado = EstadoPagamento.Pendente };
            _context.Encomendas.Add(e);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Encomendas));
        }

        [HttpGet]
        public async Task<IActionResult> Encomendas()
        {
            var userId = _userManager.GetUserId(User);
            var list = await _context.Encomendas.Include(en => en.Carro).Where(en => en.UserId == userId).ToListAsync();
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> SetPagamento(int id, EstadoPagamento estado)
        {
            var userId = _userManager.GetUserId(User);
            var en = await _context.Encomendas.FindAsync(id);
            if (en == null || en.UserId != userId) return NotFound();
            en.Estado = estado;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Encomendas));
        }
    }
}