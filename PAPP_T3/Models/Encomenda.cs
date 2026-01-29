namespace PAPP_T3.Models
{
    public enum EstadoPagamento
    {
        Pendente,
        Pago,
        Cancelado
    }

    public class Encomenda
    {
        public int Id { get; set; }
        public string UserId { get; set; } = null!;
        public int CarroId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public EstadoPagamento Estado { get; set; } = EstadoPagamento.Pendente;

        public Carro? Carro { get; set; }
    }
}