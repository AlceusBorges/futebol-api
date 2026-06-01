using FootballApi.Models.Enums;
using System.Text.Json.Serialization;

namespace FootballApi.Models;

// Cada propriedade aqui vira uma coluna na tabela "Jogadores"
public class Jogador
{
    public int Id { get; set; }                          // Chave primária
    public string Nome { get; set; } = string.Empty;    // Nome do jogador
    public Posicao Posicao { get; set; }                 // Usa o enum Posicao
    public int Idade { get; set; }                       // Idade do jogador
    public int TimeId { get; set; }                      // Chave estrangeira → aponta para Time

    // Objeto de navegação: permite acessar os dados do time via jogador.Time
    // [JsonIgnore] evita o loop infinito na serialização
    [JsonIgnore]
    public Time? Time { get; set; }
}
