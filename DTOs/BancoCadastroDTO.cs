using System.ComponentModel.DataAnnotations;

namespace AvaliacaoQuestor.DTOs
{
    public class BancoCadastroDTO 
    {
        [Required(ErrorMessage = "O Nome do Banco é obrigatório.")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O Código do Banco é obrigatório.")]
        public string Codigo { get; set; }

        [Required(ErrorMessage = "O Percentual de Juros é obrigatório.")]
        [Range(0, 100, ErrorMessage = "O Percentual de Juros deve estar entre 0 e 100.")]
        public decimal PercentualJuros { get; set; }
    }
}
