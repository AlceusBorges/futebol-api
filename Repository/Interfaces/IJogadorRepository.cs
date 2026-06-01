using FootballApi.Models;

namespace FootballApi.Repository.Interfaces;

// Contrato do repositório de Jogadores
public interface IJogadorRepository
{
    Task<List<Jogador>> GetAllAsync();                        // Buscar todos os jogadores
    Task<Jogador?> GetByIdAsync(int id);                     // Buscar um jogador pelo ID
    Task<List<Jogador>> GetByTimeIdAsync(int timeId);        // Buscar jogadores de um time
    Task AddAsync(Jogador jogador);                           // Criar um novo jogador
    Task UpdateAsync(Jogador jogador);                        // Atualizar um jogador existente
    Task DeleteAsync(int id);                                 // Deletar um jogador pelo ID
    Task<bool> ExistsAsync(int id);                           // Verificar se o jogador existe
    Task<bool> TimeExistsAsync(int timeId);                   // Verificar se o Time existe
}
