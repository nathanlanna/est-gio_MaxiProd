using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResidenceManager.Data;
using ResidenceManager.models;

namespace ResidenceManager.Controller 
{
    [ApiController]
    [Route("api/[Controller]")]
    public class PessoaController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public PessoaController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpPost]
        public async Task<IActionResult> InsertPessoa(Pessoa pessoa)
        {
            await _dbContext.Pessoas.AddAsync(pessoa);
          await _dbContext.SaveChangesAsync();
          return Ok(pessoa.Id);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pessoa>>> ObterPessoas()
        {
            var pessoas = await _dbContext.Pessoas.ToListAsync<Pessoa>();
            return Ok(pessoas);
        }
        
        [HttpGet ("{id}")]
        public async Task<ActionResult<IEnumerable<Pessoa>>> ObterPessoasId(int id)
        {
            var pessoa = await _dbContext.Pessoas.FindAsync(id);
            if(pessoa == null)
            {
                return NotFound("Pessoa não encontrada.");
            }
            
            return Ok(pessoa);
        }

        [HttpDelete ("{id}")]
        public async Task<IActionResult> deletePessoa(int id)
        {
            var pessoa = await _dbContext.Pessoas.FindAsync(id);
           var trasacoesFilhos = _dbContext.Transacoes.Where(t => t.PessoaId == id).ToList();

            if(pessoa == null)
            {
                return NotFound("Pessoa não encontrada.");
            } 
            _dbContext.Transacoes.RemoveRange(trasacoesFilhos);
            _dbContext.Pessoas.Remove(pessoa);
            await _dbContext.SaveChangesAsync();
            return Ok(pessoa);
        }
    }
}