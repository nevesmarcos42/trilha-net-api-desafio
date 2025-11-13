using Microsoft.AspNetCore.Mvc;
using TrilhaApiDesafio.Context;
using TrilhaApiDesafio.Models;

namespace TrilhaApiDesafio.Controllers
{
    /// <summary>
    /// Controller responsável pelas operações CRUD de tarefas
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public class TarefaController : ControllerBase
    {
        private readonly OrganizadorContext _context;

        public TarefaController(OrganizadorContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtém uma tarefa específica pelo seu ID
        /// </summary>
        /// <param name="id">ID da tarefa a ser buscada</param>
        /// <returns>Os dados da tarefa encontrada ou NotFound se não existir</returns>
        /// <response code="200">Tarefa encontrada com sucesso</response>
        /// <response code="404">Tarefa não encontrada</response>
        [HttpGet("{id}")]
        public IActionResult ObterPorId(int id)
        {
            // Busca a tarefa pelo ID no banco de dados
            var tarefa = _context.Tarefas.Find(id);
            
            // Valida se a tarefa foi encontrada
            if (tarefa == null)
                return NotFound($"Tarefa com ID {id} não foi encontrada");
            
            return Ok(tarefa);
        }

        /// <summary>
        /// Obtém todas as tarefas cadastradas no sistema
        /// </summary>
        /// <returns>Lista com todas as tarefas</returns>
        /// <response code="200">Lista de tarefas retornada com sucesso</response>
        [HttpGet("ObterTodos")]
        public IActionResult ObterTodos()
        {
            // Busca todas as tarefas cadastradas no banco de dados
            var tarefas = _context.Tarefas.ToList();
            return Ok(tarefas);
        }

        /// <summary>
        /// Busca tarefas que contenham o título especificado
        /// </summary>
        /// <param name="titulo">Texto a ser buscado no título das tarefas</param>
        /// <returns>Lista de tarefas que contêm o título informado</returns>
        /// <response code="200">Lista de tarefas retornada com sucesso</response>
        /// <response code="400">Título não foi informado</response>
        [HttpGet("ObterPorTitulo")]
        public IActionResult ObterPorTitulo(string titulo)
        {
            // Valida se o parâmetro título foi fornecido
            if (string.IsNullOrWhiteSpace(titulo))
                return BadRequest(new { Erro = "O título deve ser informado" });
                
            // Busca tarefas que contenham o título especificado (busca parcial, case-insensitive)
            var tarefas = _context.Tarefas.Where(x => x.Titulo.Contains(titulo)).ToList();
            return Ok(tarefas);
        }

        /// <summary>
        /// Busca tarefas pela data especificada
        /// </summary>
        /// <param name="data">Data a ser buscada (formato: YYYY-MM-DD)</param>
        /// <returns>Lista de tarefas da data informada</returns>
        /// <response code="200">Lista de tarefas retornada com sucesso</response>
        [HttpGet("ObterPorData")]
        public IActionResult ObterPorData(DateTime data)
        {
            var tarefa = _context.Tarefas.Where(x => x.Data.Date == data.Date);
            return Ok(tarefa);
        }

        /// <summary>
        /// Busca tarefas pelo status especificado
        /// </summary>
        /// <param name="status">Status da tarefa (Pendente ou Finalizado)</param>
        /// <returns>Lista de tarefas com o status informado</returns>
        /// <response code="200">Lista de tarefas retornada com sucesso</response>
        [HttpGet("ObterPorStatus")]
        public IActionResult ObterPorStatus(EnumStatusTarefa status)
        {
            // Busca tarefas que tenham o status especificado
            var tarefa = _context.Tarefas.Where(x => x.Status == status);
            return Ok(tarefa);
        }

        /// <summary>
        /// Cria uma nova tarefa no sistema
        /// </summary>
        /// <param name="tarefa">Dados da tarefa a ser criada</param>
        /// <returns>A tarefa criada com o ID gerado</returns>
        /// <response code="201">Tarefa criada com sucesso</response>
        /// <response code="400">Dados inválidos fornecidos</response>
        [HttpPost]
        public IActionResult Criar(Tarefa tarefa)
        {
            // Validações de entrada
            if (string.IsNullOrWhiteSpace(tarefa.Titulo))
                return BadRequest(new { Erro = "O título da tarefa é obrigatório" });
                
            if (tarefa.Data == DateTime.MinValue)
                return BadRequest(new { Erro = "A data da tarefa não pode ser vazia" });

            // Adiciona a tarefa ao contexto e salva no banco de dados
            _context.Tarefas.Add(tarefa);
            _context.SaveChanges();
            
            return CreatedAtAction(nameof(ObterPorId), new { id = tarefa.Id }, tarefa);
        }

        /// <summary>
        /// Atualiza uma tarefa existente
        /// </summary>
        /// <param name="id">ID da tarefa a ser atualizada</param>
        /// <param name="tarefa">Novos dados da tarefa</param>
        /// <returns>A tarefa atualizada</returns>
        /// <response code="200">Tarefa atualizada com sucesso</response>
        /// <response code="400">Dados inválidos fornecidos</response>
        /// <response code="404">Tarefa não encontrada</response>
        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Tarefa tarefa)
        {
            var tarefaBanco = _context.Tarefas.Find(id);

            if (tarefaBanco == null)
                return NotFound($"Tarefa com ID {id} não foi encontrada");

            // Validações de entrada
            if (string.IsNullOrWhiteSpace(tarefa.Titulo))
                return BadRequest(new { Erro = "O título da tarefa é obrigatório" });
                
            if (tarefa.Data == DateTime.MinValue)
                return BadRequest(new { Erro = "A data da tarefa não pode ser vazia" });

            // Atualiza as propriedades da tarefa existente com os novos valores
            tarefaBanco.Titulo = tarefa.Titulo;
            tarefaBanco.Descricao = tarefa.Descricao;
            tarefaBanco.Data = tarefa.Data;
            tarefaBanco.Status = tarefa.Status;
            
            // Salva as alterações no banco de dados
            _context.SaveChanges();
            
            return Ok(tarefaBanco);
        }

        /// <summary>
        /// Remove uma tarefa do sistema
        /// </summary>
        /// <param name="id">ID da tarefa a ser removida</param>
        /// <returns>Confirmação da remoção</returns>
        /// <response code="204">Tarefa removida com sucesso</response>
        /// <response code="404">Tarefa não encontrada</response>
        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            var tarefaBanco = _context.Tarefas.Find(id);

            if (tarefaBanco == null)
                return NotFound($"Tarefa com ID {id} não foi encontrada");

            // Remove a tarefa do contexto e salva as mudanças no banco
            _context.Tarefas.Remove(tarefaBanco);
            _context.SaveChanges();
            
            return NoContent();
        }
    }
}
