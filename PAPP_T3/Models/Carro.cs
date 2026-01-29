namespace PAPP_T3.Models
{
    public enum EstadoAnuncio
    {
        Ativo,
        Reservado,
        Vendido,
        Pausado
    }

    public class Carro
    {
        public int Id { get; set; }
        public string? Titulo { get; set; } 
        public string? Modelo { get; set; }
        public string? Categoria { get; set; }
        public int Ano { get; set; }
        public int Kilometros { get; set; }
        public decimal Preco { get; set; }
        public string? Combustivel { get; set; }
        public string? Caixa { get; set; }
        public string? Localizacao { get; set; }
        public string? Descricao { get; set; }

        public string? Galeria { get; set; }

        public string? Dono { get; set; } = null; 
        public int MarcaId { get; set; }
        public virtual Marca? Marca { get; set; }

        public bool Usado { get; set; } = false;
        public EstadoAnuncio Estado { get; set; } = EstadoAnuncio.Ativo;
    }
}
