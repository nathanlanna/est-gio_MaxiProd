
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResidenceManager.Data;
using ResidenceManager.DTO;
using ResidenceManager.Models;
// using ResidenceManager.Service;

namespace ResidenceManager.Controller
{
    [ApiController]
    [Route("api/[Controller]")]
    public class TransacaoController : ControllerBase
    {
         
    
        private readonly AppDbContext _dbContext;

        public TransacaoController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Transacao>>> getTransacoes()
        {
             var transacoes = await _dbContext.Transacoes.Include(t => t.pessoa)
             .ToListAsync();
                   return Ok(transacoes);
        }

        [HttpPost]
        public async Task<ActionResult> InserirTransacao(TransacaoPessoaDto  transacaoDto)
        {
            var transacao = new Transacao
            {
                Descricao = transacaoDto.Descricao,
                Valor = transacaoDto.Valor,
                Tipo = transacaoDto.Tipo,
                PessoaId = transacaoDto.PessoaId,
            };
           await  _dbContext.Transacoes.AddAsync(transacao);
            await _dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(InserirTransacao), new { id = transacao.Id }, transacao);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> getTransacaoId(int id)
        {
            var t = await _dbContext.Transacoes.FindAsync(id);
            if(t==null){
                return NotFound("Transação não encontrada.");
            }
            return Ok(t); 
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> deletarTransacao(int id)
        {
            var t = await _dbContext.Transacoes.FindAsync(id);
            if(t==null){
                return NotFound("Transação não encontrada.");
            }
            _dbContext.Transacoes.Remove(t);
            await _dbContext.SaveChangesAsync(); 
            return Ok(t); 
        }

    }
}