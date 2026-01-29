namespace PAPP_T3.Models
{
    public class BlockRecord
    {
        public int Id { get; set; }
        public string UserId { get; set; } = null!;
        public string Reason { get; set; } = null!;
        public string? AdminId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool Active { get; set; } = true;
    }
}