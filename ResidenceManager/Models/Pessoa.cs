using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Microsoft.EntityFrameworkCore;

namespace ResidenceManager.models;

public class Pessoa
{
    [Key]
     [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id{get;set;}
    
    public string? Nome{get;set;}
    public string? Email{get;set;}

    public int Idade{get;set;}


}