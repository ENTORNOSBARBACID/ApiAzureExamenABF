using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiAzureExamenABF.Models
{
    [Table("COMPRACUBOS")]
    public class CompraCubos
    {
        [Key]
        [Column("id_pedido")]
        public int Id_pedido { get; set; }
        [Column("id_cubo")]
        public int Id_cubo { get; set; }
        [Column("id_usuario")]
        public int Id_usuario{ get; set; }
        [Column("fechapedido")]
        public DateTime Fechapedido{ get; set; }
    }
}
