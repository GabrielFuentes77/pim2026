using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pim.Models
{
    [Table("itempedido")]
    public class ItemPedido
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_item_pedido")]
        public int Id { get; set; }

        // Ajuste aqui: Forçamos o nome da coluna e removemos propriedades duplicadas
        [Column("id_pedido")]
        public int IdPedido { get; set; }

        [Column("codprod")]
        public int CodProd { get; set; }

        [Column("quantidade")]
        public int Quantidade { get; set; }

        [Column("preco_unitario")]
        public decimal PrecoUnitario { get; set; }

        [Column("subtotal")]
        public decimal Subtotal { get; set; }

        // Adicione isso se quiser que o EF entenda o relacionamento, 
        // mas sem criar colunas extras:
        [ForeignKey("IdPedido")]
        public virtual Pedido? Pedido { get; set; }
    }
}