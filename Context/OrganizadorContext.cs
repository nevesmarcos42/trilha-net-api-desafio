using Microsoft.EntityFrameworkCore;
using TrilhaApiDesafio.Models;

namespace TrilhaApiDesafio.Context
{
    /// <summary>
    /// Contexto do Entity Framework para o sistema organizador de tarefas
    /// </summary>
    public class OrganizadorContext : DbContext
    {
        public OrganizadorContext(DbContextOptions<OrganizadorContext> options) : base(options)
        {
            
        }

        /// <summary>
        /// DbSet representando a tabela de Tarefas no banco de dados
        /// </summary>
        public DbSet<Tarefa> Tarefas { get; set; }

        /// <summary>
        /// Configurações adicionais do modelo de dados
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configurações específicas para a entidade Tarefa
            modelBuilder.Entity<Tarefa>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Titulo)
                      .IsRequired()
                      .HasMaxLength(100);
                entity.Property(t => t.Descricao)
                      .HasMaxLength(500);
                entity.Property(t => t.Data)
                      .IsRequired();
                entity.Property(t => t.Status)
                      .IsRequired();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}