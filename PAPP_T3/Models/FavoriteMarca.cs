namespace PAPP_T3.Models
{
    public class FavoriteMarca
    {
        public int Id { get; set; }
        public string UserId { get; set; } = null!;
        public int MarcaId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Marca? Marca { get; set; }
    }
}