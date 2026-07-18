// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using Microsoft.AspNetCore.Http.HttpResults;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
// using ResidenceManager.Data;
// using ResidenceManager.Models;

// namespace ResidenceManager.Service
// {
//     //Serviço para gerenciar as transações
//     public class TransacaoService  
//     {
//         private readonly AppDbContext _context;

//         // Injeta o contexto do banco de dados na classe
//         public TransacaoService (AppDbContext context)
//         {
//             _context = context;
//         }
//         //traz todas as transações do BD;
//         public async Task<List<Transacao>> ListarTransacoes()
//         {
//             var transacoes = await _context.Transacoes.ToListAsync();
//             return transacoes;
//         }

//         //insere a transação no bd
//         public async Task criarTransacao(Transacao transacao)
//         {
//             await  _context.Transacoes.AddAsync(transacao);
//             await _context.SaveChangesAsync();


//         }

//         //recupera uma transacao pelo ID
//         public async Task<Transacao> acharTransacaoId(int id)
//         {
//             var t = await _context.Transacoes.FindAsync(id);
//             if (t == null)
//             {
//                 return null;
//             }
//             return t;
//         }
//         public async Task<String> deletarTransacao(int id)
//         {
//             var t = await acharTransacaoId(id);
//             if(t == null)
//             {
//                 return null;
//             } 
//             _context.Transacoes.Remove(t);
//             await _context.SaveChangesAsync(); 
//             return "apagado";   
//         }

//     }
// }