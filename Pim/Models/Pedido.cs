using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pim.Models
{
    [Table("pedido")]
    public class Pedido
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_pedido")]
        public int Id { get; set; }

        [Column("id_cliente")]
        public int IdCliente { get; set; }

        [Column("observacoes")]
        public string? Observacoes { get; set; }

        [Column("data_hora_pedido")]
        public DateTime? DataHora { get; set; }

        [Column("status_pedido")]
        public string Status { get; set; } = "Pendente";

        [Column("valor_total")]
        public decimal ValorTotal { get; set; }

        // Relacionamento para facilitar o salvamento dos itens
        public List<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
    }
}