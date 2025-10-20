using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AvaliacaoQuestor.Data;
using AvaliacaoQuestor.DTOs;
using AvaliacaoQuestor.Models;
using AvaliacaoQuestor.Servicos;
using Microsoft.AspNetCore.Authorization;

namespace AvaliacaoQuestor.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class BoletoController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly ServicoBoleto _servicoBoleto;

        public BoletoController(AppDbContext context, IMapper mapper, ServicoBoleto servicoBoleto)
        {
            _context = context;
            _mapper = mapper;
            _servicoBoleto = servicoBoleto;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Boleto>> PostBoleto([FromBody] BoletoCadastroDTO boletoDto)
        {
            if (!ModelState.IsValid) 
            {
                return BadRequest(ModelState);
            }

            if (!await _servicoBoleto.BancoExiste(boletoDto.BancoId))
            {
                return BadRequest("O BancoId fornecido não existe.");
            }

            var boleto = _mapper.Map<Boleto>(boletoDto);
            boleto.Id = Guid.NewGuid(); 

            _context.Boletos.Add(boleto);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBoletoById), new { id = boleto.Id }, boleto);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Boleto>> GetBoletoById(Guid id)
        {
            var boleto = await _context.Boletos
                .Include(b => b.Banco)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (boleto == null)
            {
                return NotFound($"Boleto com ID {id} não encontrado.");
            }

            var boletoAjustado = _servicoBoleto.CalcularValorComJuros(boleto);

            // Se desejar retornar o valor ajustado sem alterar o DB, 
            // mapeie para um DTO de leitura aqui. 
            // Por simplicidade, retornaremos a Entidade com o valor ajustado.
            return Ok(boletoAjustado);
        }
    }
}
