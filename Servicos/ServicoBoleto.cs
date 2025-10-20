using AvaliacaoQuestor.Data;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using AvaliacaoQuestor.Models;

namespace AvaliacaoQuestor.Servicos
{
    public class ServicoBoleto
    {
        private readonly AppDbContext _context;

        public ServicoBoleto(AppDbContext context)
        {
            _context = context;
        }

        public Boleto CalcularValorComJuros(Boleto boleto)
        {
            if (DateTime.Today > boleto.DataVencimento)
            {
                var banco = _context.Bancos.Find(boleto.BancoId);

                decimal juros = (boleto.Valor * banco.PercentualJuros) / 100;
                boleto.Valor += juros; 
            }

            return boleto;
        }

        public async Task<bool> BancoExiste(int bancoId)
        {
            return await _context.Bancos.AnyAsync(b => b.Id == bancoId);
        }
    }
}
