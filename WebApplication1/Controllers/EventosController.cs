using Microsoft.AspNetCore.Mvc;
using FireSharp.Interfaces;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventosController : ControllerBase
    {
        private readonly IFirebaseClient _client;

        public EventosController(IFirebaseClient client)
        {
            _client = client;
        }

        // Este método permite criar um novo evento via POST
        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] Evento novoEvento)
        {
            var response = await _client.PushAsync("eventos/", novoEvento);
            return Ok(new { mensagem = "Evento guardado no Firebase!", id = response.Result.name });
        }

        // Este método lista todos os eventos via GET
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var response = await _client.GetAsync("eventos/");
            return Ok(response.Body);
        }

        // Método para deletar um evento existente
        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletar(string id)
        {
            // Remove o evento específico baseado no ID gerado pelo Firebase
            await _client.DeleteAsync("eventos/" + id);
            return Ok(new { mensagem = "Evento removido com sucesso!" });
        }

        // Método para atualizar um evento existente
        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(string id, [FromBody] Evento eventoAtualizado)
        {
            // O Firebase usa o método SetAsync para substituir os dados no caminho especificado
            var response = await _client.SetAsync("eventos/" + id, eventoAtualizado);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return Ok(new { mensagem = "Evento atualizado com sucesso!", dados = response.ResultAs<Evento>() });
            }

            return BadRequest("Erro ao atualizar o evento.");
        }
    }
}