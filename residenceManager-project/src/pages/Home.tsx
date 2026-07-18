
import { useEffect, useState } from 'react';
import './Home.css'
import api from '../Service/ApiService';
import Trash from '../assets/excluir.png';
import CadastroPessoaComponente from '../components/PessoaComponente/CadastroPessoaComponent';
import CadastroTransacaoComponent from '../components/TransacaoComponente/CadastroTransacaoCompomponent';

function Home() {

  const [pessoas, setPessoas] = useState([])
  const [transacoes, setTransacoes] = useState([])
  const [isPessoaOpen, setOpenPessoa] = useState(false)
  const [isTransacaoOpen, setOpenTransacao] = useState(false)

  function mostrarMenu() {
    const menu = document.getElementById('meu-menu');
    menu?.classList.toggle('mostrar')
  };
  async function getPessoas() {
    const pessoasDaApi = await api.get('/api/Pessoa')
    setPessoas(pessoasDaApi.data);
  }

  async function getTransacoes() {
    const transactionApi = await api.get('/api/Transacao');    
    setTransacoes(transactionApi.data);
  }
  
  useEffect(() => {
    getPessoas();
    getTransacoes();
  }, []);
  
  return (
    <div className='container'>
      {isPessoaOpen && (
        <div className='aba_cadastro'><CadastroPessoaComponente /><button className='fechar_btn' onClick={() => setOpenPessoa(false)}>X</button></div>
      )}
      {isTransacaoOpen && (
        <div className='aba_cadastro'><CadastroTransacaoComponent /><button className='fechar_btn' onClick={() => setOpenTransacao(false)}>X</button></div>
      )}
      <header className='cabecalho'>
        <div className='pessoas_vitrine'>
          <ul>
            {pessoas.map(pessoa => (
              <li key={pessoa.id} className='pessoa_tag'>
                <img />
                <span>{pessoa.nome}</span>
              </li>
            ))}
          </ul>
        </div>
        <div className='menu_container'>
          <button onClick={mostrarMenu} id="botao-menu">☰ Menu</button>
          <nav id="meu-menu" className="menu-oculto">
            <ul>
              <li><a href="#" onClick={() =>  setOpenPessoa(true)}>Cadastrar Pessoa</a></li>
              <li><a href="#" onClick={() =>  setOpenTransacao(true)}>Nova Transacao</a></li>
            </ul>
          </nav>
        </div>
      </header>
      <section className='dash_board'>
        <div>
          <div className='grafico_div'></div>
          <div className='transacao_div'>
            <table className='transacao_tb'>
              <thead>
                <tr>
                  <td>Descrição</td>
                  <td>Valor</td>
                  <td>Usuário</td>
                  <td>Ação</td>
                </tr>
              </thead>
              <tbody>
                {transacoes.map(transacao => (
                  
                  <tr>
                    <td>{transacao.descricao}</td>
                    <td>{transacao.valor}</td>
                    <td>{pessoas.find(p => p.id === transacao.pessoaId)?.nome || 'Usuário não encontrado'}</td>
                    <button><img width="20px" height="20px" src={Trash} /></button>
                  </tr>
                ))}
              </tbody>

            </table>
          </div>
        </div>
      </section>
      <footer></footer>
    </div>
  )
}

export default Home
