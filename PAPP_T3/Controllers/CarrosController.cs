using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PAPP_T3.Data;
using PAPP_T3.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace PAPP_T3.Controllers
{
    public class CarrosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CarrosController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(int? marcaId, string? categoria, string? modelo,
                                               int? anoMin, int? anoMax,
                                               decimal? precoMin, decimal? precoMax,
                                               int? kmMax, string? combustivel, string? caixa,
                                               string? localizacao, string? ordenar)
        {
            var query = _context.Carros
                                .Include(c => c.Marca)
                                .AsQueryable();

            if (marcaId.HasValue)
                query = query.Where(c => c.MarcaId == marcaId.Value);

            if (!string.IsNullOrWhiteSpace(categoria))
                query = query.Where(c => c.Categoria != null && c.Categoria.Contains(categoria));

            if (!string.IsNullOrWhiteSpace(modelo))
                query = query.Where(c => c.Modelo != null && c.Modelo.Contains(modelo));

            if (anoMin.HasValue)
                query = query.Where(c => c.Ano >= anoMin.Value);

            if (anoMax.HasValue)
                query = query.Where(c => c.Ano <= anoMax.Value);

            if (precoMin.HasValue)
                query = query.Where(c => c.Preco >= precoMin.Value);

            if (precoMax.HasValue)
                query = query.Where(c => c.Preco <= precoMax.Value);

            if (kmMax.HasValue)
                query = query.Where(c => c.Kilometros <= kmMax.Value);

            if (!string.IsNullOrWhiteSpace(combustivel))
                query = query.Where(c => c.Combustivel != null && c.Combustivel.Contains(combustivel));

            if (!string.IsNullOrWhiteSpace(caixa))
                query = query.Where(c => c.Caixa != null && c.Caixa.Contains(caixa));

            if (!string.IsNullOrWhiteSpace(localizacao))
                query = query.Where(c => c.Localizacao != null && c.Localizacao.Contains(localizacao));

            query = ordenar switch
            {
                "preco_asc" => query.OrderBy(c => c.Preco),
                "preco_desc" => query.OrderByDescending(c => c.Preco),
                "km_asc" => query.OrderBy(c => c.Kilometros),
                "km_desc" => query.OrderByDescending(c => c.Kilometros),
                "recentes" => query.OrderByDescending(c => c.Ano),
                _ => query.OrderByDescending(c => c.Ano),
            };

            ViewBag.Marcas = new SelectList(_context.Marcas.Where(m => m.Estado).ToList(), "Id", "Name", marcaId);
            ViewBag.Ordenar = ordenar;
            ViewBag.Filtros = new
            {
                categoria,
                modelo,
                anoMin,
                anoMax,
                precoMin,
                precoMax,
                kmMax,
                combustivel,
                caixa,
                localizacao
            };

            return View(await query.ToListAsync());
        }


        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var carro = await _context.Carros
                .Include(c => c.Marca)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (carro == null)
            {
                return NotFound();
            }

            return View(carro);
        }

        [Authorize]
        public IActionResult Create()
        {
            var marcas = _context.Marcas.Where(m => m.Estado).ToList();
            ViewData["MarcaId"] = new SelectList(marcas, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create([Bind("Id,Titulo,Modelo,Categoria,Ano,Kilometros,Preco,Combustivel,Caixa,Localizacao,Descricao,Galeria,MarcaId,Usado")] Carro carro)
        {
            carro.Dono = User?.Identity?.Name;

            var currentYear = DateTime.Now.Year;
            var minYear = currentYear - 5;
            if (carro.Ano < minYear)
            {
                ModelState.AddModelError("Ano", $"O ano não pode ser anterior a {minYear} (mais de 5 anos).");
            }

            if (carro.Kilometros > 100000)
            {
                ModelState.AddModelError("Kilometros", "A quilometragem não pode ser superior a 100000.");
            }

            if (carro.Preco < 0)
            {
                ModelState.AddModelError("Preco", "O preço tem de ser um valor positivo.");
            }

            if (string.IsNullOrWhiteSpace(carro.Titulo))
            {
                ModelState.AddModelError("Titulo", "O título do anúncio é obrigatório.");
            }

            var marca = await _context.Marcas.FindAsync(carro.MarcaId);
            if (marca == null || !marca.Estado)
            {
                ModelState.AddModelError("MarcaId", "Selecione uma marca ativa.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(carro);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            var marcas = _context.Marcas.Where(m => m.Estado).ToList();
            ViewData["MarcaId"] = new SelectList(marcas, "Id", "Name", carro.MarcaId);

            return View(carro);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var carro = await _context.Carros.FindAsync(id);
            if (carro == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (carro.Dono != null && carro.Dono != user?.UserName && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            var marcas = _context.Marcas.Where(m => m.Estado).ToList();
            ViewData["MarcaId"] = new SelectList(marcas, "Id", "Name", carro.MarcaId);

            return View(carro);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Ano,Kilometros,Dono,Usado,Preco,Titulo,Modelo,Categoria,Descricao,Galeria,Localizacao,Combustivel,Caixa,MarcaId,Estado")] Carro carro)
        {
            if (id != carro.Id) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            var existing = await _context.Carros.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);

            if (existing == null) return NotFound();
            if (existing.Dono != null && existing.Dono != user?.UserName && !User.IsInRole("Admin")) return Forbid();

            if (ModelState.IsValid)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(carro.Dono)) carro.Dono = existing.Dono;
                    _context.Update(carro);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CarroExists(carro.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(MyAds));
            }

            var marcas = _context.Marcas.Where(m => m.Estado).ToList();
            ViewData["MarcaId"] = new SelectList(marcas, "Id", "Name", carro.MarcaId);

            return View(carro);
        }

        [Authorize]
        public async Task<IActionResult> Comprar(int id)
        {
            var carro = await _context.Carros.FindAsync(id);
            if (carro == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(carro.Dono))
            {
                return BadRequest("Carro já tem dono.");
            }

            carro.Dono = User?.Identity?.Name;
            _context.Update(carro);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // --- NOVO MÉTODO VENDER ADICIONADO AQUI ---
        [Authorize]
        public async Task<IActionResult> Vender(int id)
        {
            var carro = await _context.Carros.FindAsync(id);
            if (carro == null) return NotFound();

            // Verificar se o utilizador é o dono do carro ou admin
            var user = await _userManager.GetUserAsync(User);
            if (carro.Dono != user?.UserName && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            carro.Estado = EstadoAnuncio.Vendido;
            _context.Update(carro);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MyAds));
        }
        // ------------------------------------------

        [Authorize]
        public async Task<IActionResult> MyAds()
        {
            var user = await _userManager.GetUserAsync(User);
            var userName = user?.UserName;

            var ads = await _context.Carros
                                    .Include(c => c.Marca)
                                    .Where(c => c.Dono == userName)
                                    .ToListAsync();
            return View(ads);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> PauseAd(int id)
        {
            var carro = await _context.Carros.FindAsync(id);
            if (carro == null) return NotFound();
            var user = await _userManager.GetUserAsync(User);
            if (carro.Dono != user?.UserName && !User.IsInRole("Admin")) return Forbid();

            carro.Estado = EstadoAnuncio.Pausado;
            _context.Update(carro);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(MyAds));
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> RemoveAd(int id)
        {
            var carro = await _context.Carros.FindAsync(id);
            if (carro == null) return NotFound();
            var user = await _userManager.GetUserAsync(User);
            if (carro.Dono != user?.UserName && !User.IsInRole("Admin")) return Forbid();

            _context.Carros.Remove(carro);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(MyAds));
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> SetEstado(int id, EstadoAnuncio estado)
        {
            var carro = await _context.Carros.FindAsync(id);
            if (carro == null) return NotFound();
            var user = await _userManager.GetUserAsync(User);
            if (carro.Dono != user?.UserName && !User.IsInRole("Admin")) return Forbid();

            carro.Estado = estado;
            _context.Update(carro);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(MyAds));
        }

        [Authorize]
        public async Task<IActionResult> ManageImages(int id)
        {
            var carro = await _context.Carros.FindAsync(id);
            if (carro == null) return NotFound();
            var user = await _userManager.GetUserAsync(User);
            if (carro.Dono != user?.UserName && !User.IsInRole("Admin")) return Forbid();
            return View(carro);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ManageImages(int id, string galeria)
        {
            var carro = await _context.Carros.FindAsync(id);
            if (carro == null) return NotFound();
            var user = await _userManager.GetUserAsync(User);
            if (carro.Dono != user?.UserName && !User.IsInRole("Admin")) return Forbid();

            carro.Galeria = galeria;
            _context.Update(carro);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(MyAds));
        }

        [Authorize]
        public async Task<IActionResult> ReservedSold()
        {
            var user = await _userManager.GetUserAsync(User);
            var userName = user?.UserName;
            var reserved = await _context.Carros.Where(c => c.Dono == userName && c.Estado == EstadoAnuncio.Reservado).ToListAsync();
            var sold = await _context.Carros.Where(c => c.Dono == userName && c.Estado == EstadoAnuncio.Vendido).ToListAsync();
            ViewBag.Reserved = reserved;
            ViewBag.Sold = sold;
            return View();
        }

        [Authorize]
        public async Task<IActionResult> Historico()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var viewModel = new
            {
                // Busca visitas onde o UserId é igual ao do user logado
                Visitas = await _context.Visitas
                                      .Include(v => v.Carro).ThenInclude(c => c.Marca)
                                      .Where(v => v.UserId == user.Id)
                                      .ToListAsync(),

                // Busca reservas onde o UserId é igual ao do user logado
                Reservas = await _context.Reservas
                                       .Include(r => r.Carro).ThenInclude(c => c.Marca)
                                       .Where(r => r.UserId == user.Id)
                                       .ToListAsync(),

                // Busca encomendas onde o UserId é igual ao do user logado
                Encomendas = await _context.Encomendas
                                         .Include(e => e.Carro).ThenInclude(c => c.Marca)
                                         .Where(e => e.UserId == user.Id)
                                         .ToListAsync()
            };

            return View(viewModel);
        }

        private bool CarroExists(int id)
        {
            return _context.Carros.Any(e => e.Id == id);
        }
    }
}