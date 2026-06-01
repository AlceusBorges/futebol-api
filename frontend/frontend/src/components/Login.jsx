import { useState } from "react"

function Login({ onLogin }) {
  const [usuario, setUsuario] = useState("")
  const [senha, setSenha] = useState("")
  const [erro, setErro] = useState("")

  async function fazerLogin() {
    const response = await fetch("http://localhost:5070/api/auth/login", {
      method: "POST",
      headers: {
        "Content-Type": "application/json"
      },
      body: JSON.stringify({ usuario, senha })
    })

    if (response.ok) {
      const data = await response.json()
      // guarda o token e avisa o App que o login foi feito
      onLogin(data.token)
    } else {
      setErro("Usuário ou senha inválidos.")
    }
  }

  return (
    <div>
      <h1>Login</h1>

      <input
        type="text"
        placeholder="Usuário"
        onChange={(e) => setUsuario(e.target.value)}
      />
      <br /><br />

      <input
        type="password"
        placeholder="Senha"
        onChange={(e) => setSenha(e.target.value)}
      />
      <br /><br />

      <button onClick={fazerLogin}>Entrar</button>

      {erro && <p>{erro}</p>}
    </div>
  )
}

export default Login