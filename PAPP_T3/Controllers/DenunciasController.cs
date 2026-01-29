using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PAPP_T3.Data;
using PAPP_T3.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace PAPP_T3.Controllers
{
    [Authorize]
    public class DenunciasController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DenunciasController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // --- ÁREA DO UTILIZADOR (CRIAR DENÚNCIA) ---

        // GET: Denunciar um Carro ou Utilizador
        public IActionResult Create(int? carroId, string? targetUserId)
        {
            if (carroId == null && targetUserId == null) return NotFound();

            ViewBag.CarroId = carroId;
            ViewBag.TargetUserId = targetUserId;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Denuncia denuncia)
        {
            var user = await _userManager.GetUserAsync(User);
            denuncia.ReporterId = user.Id;
            denuncia.CreatedAt = DateTime.Now;
            denuncia.Status = ReportStatus.Open;
            denuncia.Outcome = ReportOutcome.Pending;

            if (!string.IsNullOrWhiteSpace(denuncia.Title) && !string.IsNullOrWhiteSpace(denuncia.Description))
            {
                _context.Add(denuncia);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Carros"); // Ou página de sucesso
            }
            return View(denuncia);
        }

        // --- ÁREA DO ADMIN (BACKOFFICE) ---
        // Nota: Idealmente deves ter [Authorize(Roles = "Admin")] aqui.
        // Vou usar verificação manual para garantir que funciona no teu teste atual.

        public async Task<IActionResult> Index(string filterStatus)
        {
            if (!User.IsInRole("Admin")) return Forbid(); // Segurança

            var query = _context.Denuncias
                .Include(d => d.Reporter)
                .Include(d => d.Carro)
                .Include(d => d.TargetUser)
                .AsQueryable();

            if (!string.IsNullOrEmpty(filterStatus) && Enum.TryParse(filterStatus, out ReportStatus status))
            {
                query = query.Where(d => d.Status == status);
            }

            return View(await query.OrderByDescending(d => d.CreatedAt).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (!User.IsInRole("Admin")) return Forbid();
            if (id == null) return NotFound();

            var denuncia = await _context.Denuncias
                .Include(d => d.Reporter)
                .Include(d => d.Carro)
                .Include(d => d.TargetUser)
                .Include(d => d.ProcessedBy)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (denuncia == null) return NotFound();

            return View(denuncia);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, ReportStatus newStatus, string adminNotes, ReportOutcome outcome)
        {
            if (!User.IsInRole("Admin")) return Forbid();

            var denuncia = await _context.Denuncias.FindAsync(id);
            if (denuncia == null) return NotFound();

            var admin = await _userManager.GetUserAsync(User);

            // Atualiza estado
            denuncia.Status = newStatus;
            denuncia.AdminNotes = adminNotes;
            denuncia.Outcome = outcome;
            denuncia.ProcessedById = admin.Id;

            if (newStatus == ReportStatus.Closed)
            {
                denuncia.ClosedAt = DateTime.Now;
            }

            _context.Update(denuncia);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = id });
        }
    }
}