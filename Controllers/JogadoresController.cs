using FootballApi.Models;
using FootballApi.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FootballApi.Controllers;

[ApiController]
[Route("api/jogadores")]
public class JogadoresController : ControllerBase
{
    private readonly IJogadorRepository _jogadorRepository;

    public JogadoresController(IJogadorRepository jogadorRepository)
    {
        _jogadorRepository = jogadorRepository;
    }

    // GET /api/jogadores → retorna todos os jogadores
    [HttpGet]
    public async Task<ActionResult<List<Jogador>>> GetAll()
    {
        var jogadores = await _jogadorRepository.GetAllAsync();
        return Ok(jogadores);
    }

    // GET /api/jogadores/1 → retorna um jogador pelo ID
    [HttpGet("{id}")]
    public async Task<ActionResult<Jogador>> GetById(int id)
    {
        var jogador = await _jogadorRepository.GetByIdAsync(id);

        if (jogador == null)
            return NotFound(new { mensagem = $"Jogador com ID {id} não encontrado." });

        return Ok(jogador);
    }

    // POST /api/jogadores → cria um novo jogador
    [HttpPost]
    public async Task<ActionResult<Jogador>> Create([FromBody] Jogador jogador)
    {
        // Regra de negócio: não é possível cadastrar um jogador em um time que não existe
        if (!await _jogadorRepository.TimeExistsAsync(jogador.TimeId))
            return BadRequest(new { mensagem = $"Time com ID {jogador.TimeId} não existe." });

        await _jogadorRepository.AddAsync(jogador);
        return CreatedAtAction(nameof(GetById), new { id = jogador.Id }, jogador);
    }

    // PUT /api/jogadores/1 → atualiza um jogador existente
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Jogador jogador)
    {
        // Regra de negócio: ID da URL deve bater com ID do body
        if (id != jogador.Id)
            return BadRequest(new { mensagem = "O ID da URL não corresponde ao ID do body." });

        // Regra de negócio: jogador deve existir
        if (!await _jogadorRepository.ExistsAsync(id))
            return NotFound(new { mensagem = $"Jogador com ID {id} não encontrado." });

        // Regra de negócio: o time de destino deve existir
        if (!await _jogadorRepository.TimeExistsAsync(jogador.TimeId))
            return BadRequest(new { mensagem = $"Time com ID {jogador.TimeId} não existe." });

        await _jogadorRepository.UpdateAsync(jogador);
        return NoContent();
    }

    // DELETE /api/jogadores/1 → deleta um jogador
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _jogadorRepository.ExistsAsync(id))
            return NotFound(new { mensagem = $"Jogador com ID {id} não encontrado." });

        await _jogadorRepository.DeleteAsync(id);
        return NoContent();
    }
}
