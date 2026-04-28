using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pim.Data;
using Pim.Models;

namespace Pim.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PedidoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PedidoController(AppDbContext context)
        {
            _context = context;
        }

        // --- NOVO: LISTAR TODOS OS PEDIDOS ---
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pedido>>> GetPedidos()
        {
            // O .Include traz os itens associados a cada pedido automaticamente
            return await _context.Pedido
                                 .Include(p => p.Itens)
                                 .OrderByDescending(p => p.DataHora)
                                 .ToListAsync();
        }

        // --- NOVO: BUSCAR UM PEDIDO ESPECÍFICO PELO ID ---
        [HttpGet("{id}")]
        public async Task<ActionResult<Pedido>> GetPedido(int id)
        {
            var pedido = await _context.Pedido
                                       .Include(p => p.Itens)
                                       .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null) return NotFound("Pedido não encontrado.");

            return pedido;
        }

        // --- SEU MÉTODO DE CHECKOUT ---
        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout(Pedido pedido)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                decimal totalGeral = 0;

                foreach (var item in pedido.Itens)
                {
                    var produto = await _context.Produto.FindAsync(item.CodProd);
                    if (produto == null)
                        return BadRequest($"Produto {item.CodProd} não encontrado.");

                    if (produto.Estoque < item.Quantidade)
                        return BadRequest($"Estoque insuficiente para o produto: {produto.Nome}");

                    item.PrecoUnitario = produto.Preco;
                    item.Subtotal = item.Quantidade * item.PrecoUnitario;
                    totalGeral += item.Subtotal;

                    produto.Estoque -= item.Quantidade;
                }

                pedido.ValorTotal = totalGeral;
                pedido.DataHora = DateTime.Now;

                pedido.Status = "Pendente";
                _context.Pedido.Add(pedido);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return Ok(new { message = "Pedido realizado com sucesso!", id_pedido = pedido.Id });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                var mensagemErro = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return StatusCode(500, $"Erro Detalhado: {mensagemErro}");
            }
        }


        // PATCH: api/Pedido/5/status
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> AtualizarStatus(int id, [FromBody] string novoStatus)
        {
            var pedido = await _context.Pedido.FindAsync(id);

            if (pedido == null) return NotFound("Pedido não encontrado.");

            // Lista de status permitidos para evitar erros de digitação
            var statusValidos = new List<string> { "Pendente", "Em Produção", "Pronto", "Retirado" };

            if (!statusValidos.Contains(novoStatus))
            {
                return BadRequest("Status inválido. Use: Pendente, Em Produção, Pronto ou Retirado.");
            }

            pedido.Status = novoStatus;
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Status do pedido {id} atualizado para {novoStatus}." });
        }
    }
}