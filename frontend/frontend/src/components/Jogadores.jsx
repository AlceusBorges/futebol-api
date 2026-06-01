import { useState, useEffect } from "react"

function Jogadores({ token }) {
  const [jogadores, setJogadores] = useState([])
  const [times, setTimes] = useState([])
  const [nome, setNome] = useState("")
  const [posicao, setPosicao] = useState("Goleiro")
  const [idade, setIdade] = useState("")
  const [timeId, setTimeId] = useState("")
  const [editandoId, setEditandoId] = useState(null)

  const posicoes = ["Goleiro", "Zagueiro", "Lateral", "Volante", "Meia", "Atacante"]

  // busca jogadores e times quando o componente carrega
  useEffect(() => {
    buscarJogadores()
    buscarTimes()
  }, [])

  async function buscarJogadores() {
    const response = await fetch("http://localhost:5070/api/jogadores")
    const data = await response.json()
    setJogadores(data)
  }

  async function buscarTimes() {
    const response = await fetch("http://localhost:5070/api/times")
    const data = await response.json()
    setTimes(data)
  }

  async function cadastrarJogador() {
    await fetch("http://localhost:5070/api/jogadores", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
        "Authorization": `Bearer ${token}`
      },
      body: JSON.stringify({
        nome,
        posicao,
        idade: Number(idade),
        timeId: Number(timeId)
      })
    })

    limparCampos()
    buscarJogadores()
  }

  async function atualizarJogador() {
    await fetch(`http://localhost:5070/api/jogadores/${editandoId}`, {
      method: "PUT",
      headers: {
        "Content-Type": "application/json",
        "Authorization": `Bearer ${token}`
      },
      body: JSON.stringify({
        id: editandoId,
        nome,
        posicao,
        idade: Number(idade),
        timeId: Number(timeId)
      })
    })

    limparCampos()
    buscarJogadores()
  }

  async function deletarJogador(id) {
    await fetch(`http://localhost:5070/api/jogadores/${id}`, {
      method: "DELETE",
      headers: {
        "Authorization": `Bearer ${token}`
      }
    })

    buscarJogadores()
  }

  function editarJogador(jogador) {
    // preenche os campos com os dados do jogador selecionado
    setEditandoId(jogador.id)
    setNome(jogador.nome)
    setPosicao(jogador.posicao)
    setIdade(jogador.idade)
    setTimeId(jogador.timeId)
  }

  function limparCampos() {
    setEditandoId(null)
    setNome("")
    setPosicao("Goleiro")
    setIdade("")
    setTimeId("")
  }

  // busca o nome do time pelo id para exibir na lista
  function getNomeTime(id) {
    const time = times.find((t) => t.id === id)
    return time ? time.nome : "Time não encontrado"
  }

  return (
    <div>
      <h2>Jogadores</h2>

      <input
        type="text"
        placeholder="Nome"
        value={nome}
        onChange={(e) => setNome(e.target.value)}
      />
      <br /><br />

      <select value={posicao} onChange={(e) => setPosicao(e.target.value)}>
        {posicoes.map((p) => (
          <option key={p} value={p}>{p}</option>
        ))}
      </select>
      <br /><br />

      <input
        type="number"
        placeholder="Idade"
        value={idade}
        onChange={(e) => setIdade(e.target.value)}
      />
      <br /><br />

      <select value={timeId} onChange={(e) => setTimeId(e.target.value)}>
        <option value="">Selecione um time</option>
        {times.map((t) => (
          <option key={t.id} value={t.id}>{t.nome}</option>
        ))}
      </select>
      <br /><br />

      {editandoId ? (
        <>
          <button onClick={atualizarJogador}>Salvar</button>
          &nbsp;
          <button onClick={limparCampos}>Cancelar</button>
        </>
      ) : (
        <button onClick={cadastrarJogador}>Cadastrar</button>
      )}

      <hr />

      {jogadores.length === 0 && <p>Nenhum jogador cadastrado.</p>}

      {jogadores.map((j) => (
        <div key={j.id}>
          <h3>{j.nome}</h3>
          <p>Posição: {j.posicao}</p>
          <p>Idade: {j.idade}</p>
          <p>Time: {getNomeTime(j.timeId)}</p>
          <button onClick={() => editarJogador(j)}>Editar</button>
          &nbsp;
          <button onClick={() => deletarJogador(j.id)}>Deletar</button>
          <hr />
        </div>
      ))}
    </div>
  )
}

export default Jogadores