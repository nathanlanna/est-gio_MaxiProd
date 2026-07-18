
import { useEffect, useState, useRef } from 'react';
import Trash from '../../assets/excluir.png';
import api from '../../Service/ApiService'
import './CadastroPessoaComponente.css'

function CadastroPessoaComponente(){
const [pessoas, setPessoas] = useState([])
const inputName = useRef(null);
const inputIdade = useRef(null);
const inputEmail = useRef(null);

  async function getPessoas() {
    const pessoasDaApi = await api.get('/api/Pessoa')
    setPessoas(pessoasDaApi.data);
  }
  

  async function createPessoa() {
    await api.post('api/Pessoa',{
        nome: inputName.current.value,
        email: inputEmail.current.value,
        idade: inputIdade.current.value
    });
    getPessoas(); 
  }

  useEffect(() => {
    getPessoas();
  }, []);

    function deletarPessoa(id): void {
        api.delete(`api/Pessoa/${id}`)
        getPessoas();
    }

    return(
        <div id='divisor' className="section_container">
            <div className='popbox'>
                
            <div className="dados_container">
                <label form="name">Name: </label>
                <input type="text" placeholder="digite seu nome:" className="inputName" ref={inputName}></input>
                <label form="email">Email: </label>
                <input type="text" placeholder="digite seu email"className="inputEmail" ref={inputEmail}></input>
                <label form="idade">Idade: </label>
                <input type="text" placeholder="digite sua idade" className="inputAge" ref={inputIdade}></input>
                <button onClick={createPessoa} className='botao_cadastro'>CADASTRAR</button>
                
            </div>
            <div className="tabela_pessoas">
                <table>
                    <thead>
                        <tr>
                            <th>Nome</th>
                            <td>Idade</td>
                            <td>Email</td>
                            <td>Action</td>
                        </tr>
                    </thead>
                    <tbody>
                        {pessoas.map(pessoa => (
                            <tr key={pessoa.id}>
                                <th>{pessoa.nome}</th>
                                <td>{pessoa.idade}</td>
                                <td>{pessoa.email}</td>
                                <td><button onClick={()=>deletarPessoa(pessoa.id)}><img width="20px" height="20px" src={Trash}/></button></td>
                            </tr>
                        ))}
                            
                    </tbody>
                </table>
            </div>

        </div>
        </div>
    );
}
export default CadastroPessoaComponente;