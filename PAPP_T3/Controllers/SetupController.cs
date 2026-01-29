using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PAPP_T3.Models;
using System.Threading.Tasks;

namespace PAPP_T3.Controllers
{
    public class SetupController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public SetupController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            // 1. Garante que a Role "Admin" existe na base de dados
            if (!await _roleManager.RoleExistsAsync("Admin"))
            {
                await _roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            // 2. Pega no utilizador que está logado atualmente
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Content("ERRO: Precisas de fazer Login no site primeiro!");
            }

            // 3. Dá a permissão de Admin a esse utilizador
            if (!await _userManager.IsInRoleAsync(user, "Admin"))
            {
                await _userManager.AddToRoleAsync(user, "Admin");
                return Content($"SUCESSO! O utilizador {user.Email} agora é ADMIN. \n\nIMPORTANTE: Faz LOGOUT e volta a entrar para veres o menu!");
            }

            return Content($"O utilizador {user.Email} JÁ É Admin! Faz Logout e Login se não vires o menu.");
        }
    }
}