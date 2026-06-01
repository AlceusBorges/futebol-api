using FootballApi.Data;
using FootballApi.Models;
using FootballApi.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FootballApi.Repository;

// Implementação concreta do repositório de Jogadores
public class JogadorRepository : IJogadorRepository
{
    private readonly AppDbContext _context;

    // O ASP.NET injeta o AppDbContext automaticamente
    public JogadorRepository(AppDbContext context)
    {
        _context = context;
    }

    // Retorna todos os jogadores do banco
    public async Task<List<Jogador>> GetAllAsync()
    {
        return await _context.Jogadores.ToListAsync();
    }

    // Busca um jogador pelo ID. Retorna null se não encontrar
    public async Task<Jogador?> GetByIdAsync(int id)
    {
        return await _context.Jogadores.FindAsync(id);
    }

    // Busca todos os jogadores que pertencem a um time específico
    public async Task<List<Jogador>> GetByTimeIdAsync(int timeId)
    {
        return await _context.Jogadores
            .Where(j => j.TimeId == timeId)
            .ToListAsync();
    }

    // Adiciona um jogador ao banco e salva
    public async Task AddAsync(Jogador jogador)
    {
        _context.Jogadores.Add(jogador);
        await _context.SaveChangesAsync();
    }

    // Marca como modificado e salva as alterações
    public async Task UpdateAsync(Jogador jogador)
    {
        _context.Entry(jogador).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    // Remove o jogador do banco e salva
    public async Task DeleteAsync(int id)
    {
        var jogador = await _context.Jogadores.FindAsync(id);
        if (jogador != null)
        {
            _context.Jogadores.Remove(jogador);
            await _context.SaveChangesAsync();
        }
    }

    // Verifica se existe um jogador com esse ID
    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Jogadores.AnyAsync(j => j.Id == id);
    }

    // Regra de negócio: verifica se o time que o jogador quer entrar existe
    // Usado antes de criar ou atualizar um jogador
    public async Task<bool> TimeExistsAsync(int timeId)
    {
        return await _context.Times.AnyAsync(t => t.Id == timeId);
    }
}
