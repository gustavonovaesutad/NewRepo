namespace PAPP_T3.Models
{
    public class FavoriteFilter
    {
        public int Id { get; set; }
        public string UserId { get; set; } = null!;
        public string Name { get; set; } = null!; 

        public string FiltersJson { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}