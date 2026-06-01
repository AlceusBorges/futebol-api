import { useState } from "react"
import Login from "./components/Login.jsx"
import Times from "./components/Times.jsx"
import Jogadores from "./components/Jogadores.jsx"

function App() {
  // token guardado no estado — se tiver token, usuário está logado
  const [token, setToken] = useState("")
  const [tela, setTela] = useState("times")

  // Se não tiver token, mostra a tela de login
  if (!token) {
    return <Login onLogin={setToken} />
  }

  return (
    <div>
      <h1>Football API</h1>

      <button onClick={() => setTela("times")}>Times</button>
      &nbsp;
      <button onClick={() => setTela("jogadores")}>Jogadores</button>
      &nbsp;
      <button onClick={() => setToken("")}>Sair</button>

      <hr />

      {tela === "times" && <Times token={token} />}
      {tela === "jogadores" && <Jogadores token={token} />}
    </div>
  )
}

export default App