namespace PAPP_T3.Models
{
    public class Marca
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Boolean Estado { get; set; } = true;
        public ICollection<Carro>? Carros { get; set; }
    }
}
