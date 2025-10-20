using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AvaliacaoQuestor.Data;
using AvaliacaoQuestor.DTOs;
using AvaliacaoQuestor.Models;
using Microsoft.AspNetCore.Authorization;

namespace AvaliacaoQuestor.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class BancoController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public BancoController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Banco>> PostBanco([FromBody] BancoCadastroDTO bancoDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var banco = _mapper.Map<Banco>(bancoDto);

            if (await _context.Bancos.AnyAsync(b => b.Codigo == banco.Codigo))
            {
                return BadRequest("O Código do Banco já existe.");
            }

            _context.Bancos.Add(banco);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBancoByCodigo), new { codigo = banco.Codigo }, banco);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Banco>>> GetBancos()
        {
            return Ok(await _context.Bancos.ToListAsync());
        }

        [HttpGet("{codigo}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Banco>> GetBancoByCodigo(string codigo)
        {
            var banco = await _context.Bancos
                .FirstOrDefaultAsync(b => b.Codigo == codigo);

            if (banco == null)
            {
                return NotFound($"Banco com código {codigo} não encontrado.");
            }

            return Ok(banco);
        }
    }
}
