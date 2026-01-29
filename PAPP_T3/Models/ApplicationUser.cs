using Microsoft.AspNetCore.Identity;

namespace PAPP_T3.Models
{
    public class ApplicationUser : IdentityUser
    {

        public string? Nome { get; set; }
        public string? Morada { get; set; }
        public string? Contactos { get; set; } 

        public string? PreferencesJson { get; set; }

        public string? TipoVendedor { get; set; } 
        public string? NIF { get; set; }
        public string? DadosFaturacao { get; set; }
    }
}