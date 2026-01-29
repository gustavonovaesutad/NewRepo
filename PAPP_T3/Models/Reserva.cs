namespace PAPP_T3.Models
{
    public class Reserva
    {
        public int Id { get; set; }
        public int CarroId { get; set; }
        public string UserId { get; set; } = null!;
        public DateTime ReservedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; }
        public bool Cancelled { get; set; } = false;

        public Carro? Carro { get; set; }
    }
}