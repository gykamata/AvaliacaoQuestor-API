using System.ComponentModel.DataAnnotations;

namespace AvaliacaoQuestor.Models
{
    public class Banco
    {
        [Key]
        public int Id { get; set; } 

        [Required]
        public string Nome { get; set; } 

        [Required]
        public string Codigo { get; set; } 

        [Required]
        public decimal PercentualJuros { get; set; } 

        // Propriedade de navegação para Boletos
        public ICollection<Boleto> Boletos { get; set; }
    }
}
