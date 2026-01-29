namespace PAPP_T3.Models
{
    public class SellerRequest
    {
        public int Id { get; set; }
        public string UserId { get; set; } = null!;
        public string TipoVendedor { get; set; } = null!; 
        public string? NIF { get; set; }
        public string? DadosFaturacao { get; set; }
        public bool Approved { get; set; } = false;
        public string? ApproverId { get; set; }
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ApprovedAt { get; set; }
    }
}