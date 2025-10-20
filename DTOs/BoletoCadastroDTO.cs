using System.ComponentModel.DataAnnotations;

namespace AvaliacaoQuestor.DTOs
{
    public class BoletoCadastroDTO 
    {
        [Required(ErrorMessage = "O Nome do Pagador é obrigatório.")]
        public string NomePagador { get; set; }

        [Required(ErrorMessage = "O CPF/CNPJ do Pagador é obrigatório.")]
        public string CpfCnpjPagador { get; set; }

        [Required(ErrorMessage = "O Nome do Beneficiário é obrigatório.")]
        public string NomeBeneficiario { get; set; }

        [Required(ErrorMessage = "O CPF/CNPJ do Beneficiário é obrigatório.")]
        public string CpfCnpjBeneficiario { get; set; }

        [Required(ErrorMessage = "O Valor é obrigatório.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O Valor deve ser maior que zero.")]
        public decimal Valor { get; set; }

        [Required(ErrorMessage = "A Data de Vencimento é obrigatória.")]
        public DateTime DataVencimento { get; set; }
        public string Observacao { get; set; }

        [Required(ErrorMessage = "O Id do Banco é obrigatório.")]
        public int BancoId { get; set; }
    }
}
