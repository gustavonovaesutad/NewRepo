using PAPP_T3.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace PAPP_T3.Data
{
    public class DbInitializer
    {
        private ApplicationDbContext _context;
        private readonly ILogger<DbInitializer> _logger;

        public DbInitializer(ApplicationDbContext context, ILogger<DbInitializer> logger)
        {
            _context = context;
            _logger = logger;
        }

        public void Run()
        {
            try
            {
                _logger.LogInformation("Applying pending migrations (if any)");
                _context.Database.Migrate();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database.Migrate() failed");
                throw new InvalidOperationException("Applying migrations failed. Check connection string and database permissions.", ex);
            }

            if (!_context.Database.CanConnect())
            {
                throw new InvalidOperationException("Cannot connect to database after migrations. Check connection string and that the server is running.");
            }

            var pending = _context.Database.GetPendingMigrations();
            if (pending != null && pending.Any())
            {
                _logger.LogWarning("There are still pending migrations after calling Migrate(): {Migrations}", string.Join(",", pending));
            }

            if (_context.Marcas.Any())
            {
                return;
            }

            var _marcas = new Marca[]
            {
                new Marca { Name = "Citroen",Estado=true},
                new Marca { Name = "Audi",Estado=false},
                new Marca { Name = "Tesla",Estado=true},
                new Marca { Name = "Mercedes",Estado=true }
            };

            _context.Marcas.AddRange(_marcas);

            _context.SaveChanges();
  
            var _carros = new Carro[]
            {
                new Carro { Ano = 2022, Kilometros=23500, Marca=_marcas.Single(x=>x.Name=="Citroen") },
                new Carro { Ano = 2025, Kilometros=5350 ,Marca=_marcas.Single(x=>x.Name=="Mercedes")},
                new Carro { Ano = 2023, Kilometros=12636,Marca=_marcas.Single(x=>x.Name=="Citroen") },
                new Carro { Ano = 2024, Kilometros=11200,Marca=_marcas.Single(x=>x.Name=="Audi") },
                new Carro { Ano = 2025, Kilometros=5300 ,Marca=_marcas.Single(x=>x.Name=="Tesla")},
                new Carro { Ano = 2023, Kilometros=17321,Marca=_marcas.Single(x=>x.Name=="Citroen") }
            };

            _context.Carros.AddRange(_carros);

            _context.SaveChanges();
        }
    }
}
