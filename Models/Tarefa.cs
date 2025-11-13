using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace TrilhaApiDesafio.Models
{
    /// <summary>
    /// Representa uma tarefa no sistema organizador
    /// </summary>
    public class Tarefa
    {
        /// <summary>
        /// Identificador único da tarefa
        /// </summary>
        public int Id { get; set; }
        
        /// <summary>
        /// Título da tarefa (obrigatório)
        /// </summary>
        [Required(ErrorMessage = "O título é obrigatório")]
        [StringLength(100, ErrorMessage = "O título deve ter no máximo 100 caracteres")]
        public string Titulo { get; set; }
        
        /// <summary>
        /// Descrição detalhada da tarefa
        /// </summary>
        [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres")]
        public string Descricao { get; set; }
        
        /// <summary>
        /// Data de vencimento ou execução da tarefa
        /// </summary>
        [Required(ErrorMessage = "A data é obrigatória")]
        public DateTime Data { get; set; }
        
        /// <summary>
        /// Status atual da tarefa (Pendente/Finalizado)
        /// </summary>
        public EnumStatusTarefa Status { get; set; }
    }
}