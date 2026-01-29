using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PAPP_T3.Models;

namespace PAPP_T3.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Marca> Marcas { get; set; }
        public DbSet<Carro> Carros { get; set; }

        public DbSet<FavoriteFilter> FavoriteFilters { get; set; }
        public DbSet<FavoriteMarca> FavoriteMarcas { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<Visita> Visitas { get; set; }
        public DbSet<Encomenda> Encomendas { get; set; }
        public DbSet<Denuncia> Denuncias { get; set; }

        public DbSet<BlockRecord> BlockRecords { get; set; }

        public DbSet<SellerRequest> SellerRequests { get; set; }

        public DbSet<AdminActionLog> AdminActionLogs { get; set; }
    }
}
