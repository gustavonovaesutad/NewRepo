namespace PAPP_T3.Models
{
    public class AdminActionLog
    {
        public int Id { get; set; }
        public string AdminId { get; set; } = null!;
        public string Action { get; set; } = null!;
        public string? Details { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}