using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PAPP_T3.Data;
using PAPP_T3.Models;

namespace PAPP_T3.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult CreateAdmin()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAdmin(string email, string password)
        {
            var user = new ApplicationUser { UserName = email, Email = email };
            var r = await _userManager.CreateAsync(user, password);
            if (!r.Succeeded) return BadRequest(r.Errors);
            await _userManager.AddToRoleAsync(user, "Admin");
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Users()
        {
            var users = await _userManager.Users.ToListAsync();
            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> EditUser(string id, string email)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            user.Email = email; user.UserName = email;
            await _userManager.UpdateAsync(user);
            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        public async Task<IActionResult> BlockUser(string id, string reason)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            user.LockoutEnd = DateTimeOffset.MaxValue;
            await _userManager.UpdateAsync(user);
            var adminId = _userManager.GetUserId(User);
            _context.BlockRecords.Add(new BlockRecord { UserId = id, Reason = reason, Active = true, AdminId = adminId });
            _context.AdminActionLogs.Add(new AdminActionLog { AdminId = adminId, Action = $"BlockUser:{id}", Details = reason });
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        public async Task<IActionResult> UnblockUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            user.LockoutEnd = null;
            await _userManager.UpdateAsync(user);
            var rec = await _context.BlockRecords.Where(b => b.UserId == id && b.Active).FirstOrDefaultAsync();
            if (rec != null) { rec.Active = false; rec.AdminId = _userManager.GetUserId(User); }
            _context.AdminActionLogs.Add(new AdminActionLog { AdminId = _userManager.GetUserId(User), Action = $"UnblockUser:{id}", Details = null });
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Users));
        }

        public async Task<IActionResult> Ads()
        {
            var ads = await _context.Carros.Include(c => c.Marca).ToListAsync();
            return View(ads);
        }

        [HttpPost]
        public async Task<IActionResult> PauseAd(int id)
        {
            var carro = await _context.Carros.FindAsync(id);
            if (carro == null) return NotFound();
            carro.Estado = EstadoAnuncio.Pausado;
            _context.Update(carro);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Ads));
        }

        [HttpPost]
        public async Task<IActionResult> RemoveAd(int id)
        {
            var carro = await _context.Carros.FindAsync(id);
            if (carro == null) return NotFound();
            _context.Carros.Remove(carro);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Ads));
        }

        public async Task<IActionResult> Stats()
        {
            var totalUsers = await _userManager.Users.CountAsync();
            var buyers = await _context.Encomendas.Select(e => e.UserId).Distinct().CountAsync();
            var sellers = await _context.Carros.Where(c => c.Dono != null).Select(c => c.Dono).Distinct().CountAsync();
            var activeAds = await _context.Carros.CountAsync(c => c.Estado == EstadoAnuncio.Ativo);
            var sales = await _context.Encomendas.CountAsync(e => e.Estado == EstadoPagamento.Pago);
            var topMarcas = await _context.Carros.GroupBy(c => c.MarcaId).Select(g => new { MarcaId = g.Key, Count = g.Count() }).OrderByDescending(x => x.Count).Take(5).ToListAsync();

            ViewBag.TotalUsers = totalUsers;
            ViewBag.Buyers = buyers;
            ViewBag.Sellers = sellers;
            ViewBag.ActiveAds = activeAds;
            ViewBag.Sales = sales;
            ViewBag.TopMarcas = topMarcas;
            return View();
        }

        public async Task<IActionResult> SellerRequests()
        {
            var reqs = await _context.SellerRequests.ToListAsync();
            return View(reqs);
        }

        [HttpPost]
        public async Task<IActionResult> ApproveSellerRequest(int id)
        {
            var req = await _context.SellerRequests.FindAsync(id);
            if (req == null) return NotFound();
            req.Approved = true;
            req.ApprovedAt = DateTime.UtcNow;
            req.ApproverId = _userManager.GetUserId(User);
            _context.Update(req);

            var user = await _userManager.FindByIdAsync(req.UserId);
            if (user != null)
            {
                user.TipoVendedor = req.TipoVendedor;
                user.NIF = req.NIF;
                user.DadosFaturacao = req.DadosFaturacao;
                await _userManager.UpdateAsync(user);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("SellerRequests");
        }

    }
}