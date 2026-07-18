using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using Microsoft.EntityFrameworkCore;
using ResidenceManager.models;
using ResidenceManager.Models;

namespace ResidenceManager.Data
{
 // Criando o  contexto usado para o banco de dados;
    public class AppDbContext : DbContext
    {
     public AppDbContext(DbContextOptions options) : base(options)
        {
            
        }
        // Criação e instanciamento da tabela de Pessoas.
    public DbSet<Pessoa> Pessoas {get;set;}

        // Criação e instanciamento da tabela de Transaction.
    public DbSet<Transacao> Transacoes {get;set;}

     protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Transacao>()
        .HasOne(p => p.pessoa)
        .WithMany() // Se o cliente não tiver uma lista de pedidos nele)
        .OnDelete(DeleteBehavior.Restrict); // Evita deletar o cliente em cascata
}
        
    }
}