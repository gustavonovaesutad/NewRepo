namespace PAPP_T3.Models
{
    public class Visita
    {
        public int Id { get; set; }
        public int CarroId { get; set; }
        public string UserId { get; set; } = null!;
        public DateTime ScheduledAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? Notes { get; set; }

        public Carro? Carro { get; set; }
    }
}