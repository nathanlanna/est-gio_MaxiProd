
import { useEffect, useRef, useState } from 'react';
import api from '../../Service/ApiService'
import './CadastroTansacaoComponente.css'

function CadastroTransacaoComponent() {

    const [pessoas, setPessoas] = useState([])
    const [transacoes, setTransacoes] = useState([])

    const inputDescricao = useRef(null);
    const inputValor = useRef(null);
    const inputTipo = useRef(null);
    const inputPessoa = useRef(null);  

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
        getTransacoes()
    }, []);

    const tipos: string[] = ["Receita", "Despesa"];
    const [tipoSelect, setTipoSelect] = useState([]);

    const handleCheckedChange = (item) => {

        if (tipoSelect.includes(item)) {
            setTipoSelect(tipoSelect.filter((i) => i != item))

        } else {
            setTipoSelect([...tipoSelect, item])
        }
    };

    

    async function criarTransacao(){
        api.post('api/Transacao',{
            descricao: inputDescricao.current.value,
            valor: inputValor.current.value,
            tipo: inputTipo.current.value,
            pessoa: inputPessoa.current.value
        });
        getTransacoes();
        
    }

    return (
        <div id='divisor' className="section_container">
            <div className='popbox'>

                <div className="dados_container">
                    <label form="name">Descricao: </label>
                    <input type="text" placeholder="Qual a natureza do lançamento:" className="inputName" ref={inputDescricao}></input>
                    <label form="">Tipo: </label>
                    {tipos.map((tipo) => (
                        <div key={tipo} style={{ marginBottom: '8px' }}>
                            <label>
                                <input
                                    type="checkbox"
                                    value={tipo}
                                    checked={tipoSelect.includes(tipo)} // Preenche/marca o input
                                    onChange={() => handleCheckedChange(tipo)}
                                    ref={inputTipo} // Atualiza o estado ao clicar
                                />
                                {tipo}
                            </label>
                        </div>
                    ))}
                    {/* <input type="checkbox" placeholder="Qual o tipo do lançamento" className="inputEmail" ></input> */}
                    <label form="idade">Valor: </label>
                    <input type="text" placeholder="digite o valor da transação" className="inputAge" ref={inputValor}></input>
                    <label form="pessoa">Pessoa: </label>
                    {pessoas.map((pessoa) => (
                        <div key={pessoa.id} style={{ marginBottom: '8px' }}>
                            <label>
                                <input
                                    type="checkbox"
                                    value={pessoa.id
                                    }
                                    checked={tipoSelect.includes(pessoa)} // Preenche/marca o input
                                    onChange={() => handleCheckedChange(pessoa.nome)} // Atualiza o estado ao clicar
                                    ref={inputPessoa}
                                />
                                {pessoa.nome}
                            </label>
                        </div>))}
                    <label onClick={criarTransacao} className='botao_cadastro'>CADASTRAR</label>

                </div>

            </div>
        </div>
    );
}
export default CadastroTransacaoComponent;