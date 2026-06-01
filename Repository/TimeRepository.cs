using FootballApi.Data;
using FootballApi.Models;
using FootballApi.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FootballApi.Repository;

// Implementação concreta do repositório de Times
// É aqui que o banco de dados é acessado de verdade
public class TimeRepository : ITimeRepository
{
    // _context é o nosso acesso ao banco de dados
    private readonly AppDbContext _context;

    // Construtor: o ASP.NET injeta o AppDbContext automaticamente (Dependency Injection)
    public TimeRepository(AppDbContext context)
    {
        _context = context;
    }

    // Busca todos os times no banco e retorna como lista
    public async Task<List<Time>> GetAllAsync()
    {
        return await _context.Times.ToListAsync();
    }

    // Busca um time pelo ID. Retorna null se não encontrar
    public async Task<Time?> GetByIdAsync(int id)
    {
        return await _context.Times.FindAsync(id);
    }

    // Adiciona um novo time ao banco e salva
    public async Task AddAsync(Time time)
    {
        _context.Times.Add(time);
        await _context.SaveChangesAsync();
    }

    // Marca o time como modificado e salva as alterações
    public async Task UpdateAsync(Time time)
    {
        _context.Entry(time).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    // Busca o time pelo ID, remove e salva
    public async Task DeleteAsync(int id)
    {
        var time = await _context.Times.FindAsync(id);
        if (time != null)
        {
            _context.Times.Remove(time);
            await _context.SaveChangesAsync();
        }
    }

    // Verifica se existe algum time com esse ID (retorna true/false)
    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Times.AnyAsync(t => t.Id == id);
    }
}
