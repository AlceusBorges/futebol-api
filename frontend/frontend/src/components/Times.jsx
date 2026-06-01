import { useState, useEffect } from "react"

function Times({ token }) {
  const [times, setTimes] = useState([])
  const [jogadoresPorTime, setJogadoresPorTime] = useState({})
  const [nome, setNome] = useState("")
  const [cidade, setCidade] = useState("")
  const [anoFundacao, setAnoFundacao] = useState("")
  const [divisao, setDivisao] = useState("SerieA")
  const [editandoId, setEditandoId] = useState(null)

  const divisoes = ["SerieA", "SerieB", "SerieC", "SerieD"]

  // busca os times quando o componente carrega
  useEffect(() => {
    buscarTimes()
  }, [])

  async function buscarTimes() {
    const response = await fetch("http://localhost:5070/api/times")
    const data = await response.json()
    setTimes(data)

    // busca os jogadores de cada time
    for (const time of data) {
      buscarJogadoresDoTime(time.id)
    }
  }

  async function buscarJogadoresDoTime(timeId) {
    const response = await fetch(`http://localhost:5070/api/times/${timeId}/jogadores`)
    const data = await response.json()
    // guarda os jogadores no estado usando o id do time como chave
    setJogadoresPorTime((prev) => ({ ...prev, [timeId]: data }))
  }

  async function cadastrarTime() {
    await fetch("http://localhost:5070/api/times", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
        "Authorization": `Bearer ${token}`
      },
      body: JSON.stringify({
        nome,
        cidade,
        anoFundacao: Number(anoFundacao),
        divisao
      })
    })

    limparCampos()
    buscarTimes()
  }

  async function atualizarTime() {
    await fetch(`http://localhost:5070/api/times/${editandoId}`, {
      method: "PUT",
      headers: {
        "Content-Type": "application/json",
        "Authorization": `Bearer ${token}`
      },
      body: JSON.stringify({
        id: editandoId,
        nome,
        cidade,
        anoFundacao: Number(anoFundacao),
        divisao
      })
    })

    limparCampos()
    buscarTimes()
  }

  async function deletarTime(id) {
    await fetch(`http://localhost:5070/api/times/${id}`, {
      method: "DELETE",
      headers: {
        "Authorization": `Bearer ${token}`
      }
    })

    buscarTimes()
  }

  function editarTime(time) {
    // preenche os campos com os dados do time selecionado
    setEditandoId(time.id)
    setNome(time.nome)
    setCidade(time.cidade)
    setAnoFundacao(time.anoFundacao)
    setDivisao(time.divisao)
  }

  function limparCampos() {
    setEditandoId(null)
    setNome("")
    setCidade("")
    setAnoFundacao("")
    setDivisao("SerieA")
  }

  return (
    <div>
      <h2>Times</h2>

      <input
        type="text"
        placeholder="Nome"
        value={nome}
        onChange={(e) => setNome(e.target.value)}
      />
      <br /><br />

      <input
        type="text"
        placeholder="Cidade"
        value={cidade}
        onChange={(e) => setCidade(e.target.value)}
      />
      <br /><br />

      <input
        type="number"
        placeholder="Ano de Fundação"
        value={anoFundacao}
        onChange={(e) => setAnoFundacao(e.target.value)}
      />
      <br /><br />

      <select value={divisao} onChange={(e) => setDivisao(e.target.value)}>
        {divisoes.map((d) => (
          <option key={d} value={d}>{d}</option>
        ))}
      </select>
      <br /><br />

      {editandoId ? (
        <>
          <button onClick={atualizarTime}>Salvar</button>
          &nbsp;
          <button onClick={limparCampos}>Cancelar</button>
        </>
      ) : (
        <button onClick={cadastrarTime}>Cadastrar</button>
      )}

      <hr />

      {times.length === 0 && <p>Nenhum time cadastrado.</p>}

      {times.map((t) => (
        <div key={t.id}>
          <h3>{t.nome}</h3>
          <p>Cidade: {t.cidade}</p>
          <p>Fundação: {t.anoFundacao}</p>
          <p>Divisão: {t.divisao}</p>

          <strong>Jogadores:</strong>
          {jogadoresPorTime[t.id] && jogadoresPorTime[t.id].length > 0 ? (
            jogadoresPorTime[t.id].map((j) => (
              <p key={j.id}>— {j.nome} ({j.posicao}, {j.idade} anos)</p>
            ))
          ) : (
            <p>Nenhum jogador neste time.</p>
          )}

          <button onClick={() => editarTime(t)}>Editar</button>
          &nbsp;
          <button onClick={() => deletarTime(t.id)}>Deletar</button>
          <hr />
        </div>
      ))}
    </div>
  )
}

export default Times