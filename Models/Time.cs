using System.Text.Json.Serialization;
using FootballApi.Models.Enums;

namespace FootballApi.Models;

// Model = classe que representa uma tabela no banco de dados
// Cada propriedade aqui vira uma coluna na tabela "Times"
public class Time
{
    public int Id { get; set; }                          // Chave primária (gerada automaticamente)
    public string Nome { get; set; } = string.Empty;    // Nome do time
    public string Cidade { get; set; } = string.Empty;  // Cidade do time
    public int AnoFundacao { get; set; }                 // Ano de fundação
    public Divisao Divisao { get; set; }                 // Divisão do time (SerieA, SerieB...)

    // Um time tem muitos jogadores (relação 1 para muitos)
    // [JsonIgnore] evita loop infinito: Time → Jogador → Time → Jogador...
    [JsonIgnore]
    public List<Jogador> Jogadores { get; set; } = new List<Jogador>();
}