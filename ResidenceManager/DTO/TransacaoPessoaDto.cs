using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ResidenceManager.DTO
{
    public class TransacaoPessoaDto
    {
        public string Descricao { get; set; }
        public decimal Valor { get; set; }  
        
        public string Tipo { get; set; }
        public int PessoaId { get; set; } 
    }
}