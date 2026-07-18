using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using System.Linq;
using System.Threading.Tasks;
using ResidenceManager.models;

namespace ResidenceManager.Models
{
    //Entidade representante das transações;
    public class Transacao
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id {get;set;}

        public String Descricao {get;set;}

        public decimal Valor {get;set;}

        public String Tipo {get;set;}

        //Pessoa cadastrada sendo passada obrigatoriamente
        [Required]
        public Pessoa pessoa {get;set;}

        [ForeignKey("pessoa")]
        public int PessoaId {get;set;}  
    }
}