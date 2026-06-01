using FootballApi.Models;
using FootballApi.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FootballApi.Controllers;

[ApiController]
[Route("api/times")]
public class TimesController : ControllerBase
{
    private readonly ITimeRepository _timeRepository;
    private readonly IJogadorRepository _jogadorRepository;

    // Injeta os dois repositórios — precisamos do de jogadores para o endpoint de listagem
    public TimesController(ITimeRepository timeRepository, IJogadorRepository jogadorRepository)
    {
        _timeRepository = timeRepository;
        _jogadorRepository = jogadorRepository;
    }

    // GET /api/times → retorna todos os times (sem jogadores)
    [HttpGet]
    public async Task<ActionResult<List<Time>>> GetAll()
    {
        var times = await _timeRepository.GetAllAsync();
        return Ok(times);
    }

    // GET /api/times/1 → retorna um time pelo ID (sem jogadores)
    [HttpGet("{id}")]
    public async Task<ActionResult<Time>> GetById(int id)
    {
        var time = await _timeRepository.GetByIdAsync(id);

        if (time == null)
            return NotFound(new { mensagem = $"Time com ID {id} não encontrado." });

        return Ok(time);
    }

    // GET /api/times/1/jogadores → retorna todos os jogadores vinculados ao time
    [HttpGet("{id}/jogadores")]
    public async Task<ActionResult<List<Jogador>>> GetJogadores(int id)
    {
        // Regra de negócio: o time deve existir
        if (!await _timeRepository.ExistsAsync(id))
            return NotFound(new { mensagem = $"Time com ID {id} não encontrado." });

        var jogadores = await _jogadorRepository.GetByTimeIdAsync(id);
        return Ok(jogadores);
    }

    // POST /api/times → cria apenas o time, sem jogadores
    // Body: { "nome": "Athletico", "cidade": "Curitiba", "anoFundacao": 1924 }
    [HttpPost]
    public async Task<ActionResult<Time>> Create([FromBody] Time time)
    {
        // Garante que não venha lista de jogadores no body — time é criado vazio
        time.Jogadores = new List<Jogador>();

        await _timeRepository.AddAsync(time);
        return CreatedAtAction(nameof(GetById), new { id = time.Id }, time);
    }

    // PUT /api/times/1 → atualiza os dados do time
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Time time)
    {
        if (id != time.Id)
            return BadRequest(new { mensagem = "O ID da URL não corresponde ao ID do body." });

        if (!await _timeRepository.ExistsAsync(id))
            return NotFound(new { mensagem = $"Time com ID {id} não encontrado." });

        await _timeRepository.UpdateAsync(time);
        return NoContent();
    }

    // DELETE /api/times/1 → deleta o time e seus jogadores (Cascade Delete)
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _timeRepository.ExistsAsync(id))
            return NotFound(new { mensagem = $"Time com ID {id} não encontrado." });

        await _timeRepository.DeleteAsync(id);
        return NoContent();
    }
}
