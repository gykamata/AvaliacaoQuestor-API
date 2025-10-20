using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AvaliacaoQuestor.Models
{
    public class Boleto
    {
        [Key]
        public Guid Id { get; set; } 

        [Required]
        public string NomePagador { get; set; } 

        [Required]
        public string CpfCnpjPagador { get; set; } 

        [Required]
        public string NomeBeneficiario { get; set; } 

        [Required]
        public string CpfCnpjBeneficiario { get; set; } 

        [Required]
        public decimal Valor { get; set; } 

        [Required]
        public DateTime DataVencimento { get; set; } 

        public string Observacao { get; set; } 

        [ForeignKey("Banco")]
        public int BancoId { get; set; } 
        public Banco Banco { get; set; } 
    }
}
