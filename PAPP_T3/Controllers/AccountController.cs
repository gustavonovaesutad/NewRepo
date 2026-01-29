using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PAPP_T3.Models;
using PAPP_T3.Data;
using Microsoft.EntityFrameworkCore;

namespace PAPP_T3.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _context;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }


        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(string userId, string code)
        {
            if (userId == null || code == null) return BadRequest();
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();
            var result = await _userManager.ConfirmEmailAsync(user, code);
            if (result.Succeeded)
            {
                return View("ConfirmEmail");
            }
            return BadRequest(result.Errors);
        }

        [Authorize]
        [HttpGet]
        public IActionResult RequestSeller()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> RequestSeller(string tipoVendedor, string? nif, string? dadosFaturacao)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();
            var existing = await _context.SellerRequests.FirstOrDefaultAsync(s => s.UserId == user.Id && !s.Approved);
            if (existing != null) return BadRequest("Pedido pendente");
            var req = new SellerRequest { UserId = user.Id, TipoVendedor = tipoVendedor, NIF = nif, DadosFaturacao = dadosFaturacao };
            _context.SellerRequests.Add(req);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}