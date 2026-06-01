using FootballApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FootballApi.Data;

// AppDbContext é o "tradutor" entre os objetos C# e o banco de dados
// O Entity Framework usa essa classe para criar as tabelas e executar as queries
public class AppDbContext : DbContext
{
    // Construtor: recebe as opções de configuração (ex: qual banco usar)
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // DbSet = representa uma tabela no banco
    // Através de "Times" você lê e salva dados na tabela Times
    public DbSet<Time> Times { get; set; }
    public DbSet<Jogador> Jogadores { get; set; }

    // Aqui configuramos as regras das tabelas e os relacionamentos
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configurações da tabela Times
        modelBuilder.Entity<Time>(tabela =>
        {
            tabela.HasKey(t => t.Id);                        // Id é a chave primária
            tabela.Property(t => t.Nome).IsRequired();       // Nome é obrigatório
            tabela.Property(t => t.Cidade).IsRequired();     // Cidade é obrigatória
        });

        // Configurações da tabela Jogadores
        modelBuilder.Entity<Jogador>(tabela =>
        {
            tabela.HasKey(j => j.Id);                        // Id é a chave primária
            tabela.Property(j => j.Nome).IsRequired();       // Nome é obrigatório

            // Relacionamento: Jogador pertence a um Time, Time tem muitos Jogadores
            // Cascade: se deletar o Time, deleta todos os Jogadores dele também
            tabela.HasOne(j => j.Time)
                  .WithMany(t => t.Jogadores)
                  .HasForeignKey(j => j.TimeId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
