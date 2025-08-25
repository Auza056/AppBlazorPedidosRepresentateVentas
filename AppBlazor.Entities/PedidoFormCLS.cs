using System.ComponentModel.DataAnnotations;

namespace AppBlazor.Entities
{
    public class PedidoFormCLS
    {
        [Required(ErrorMessage = "El ID del pedido es requerido")]
        [Range(1,int.MaxValue,ErrorMessage ="El id debe ser un numero positivo")]
        public int idPedido { get; set; }

        [Required (ErrorMessage ="El Estado es requerido")]
        [MaxLength (100,ErrorMessage ="El estado del Pedido")]
        public string estado { get; set; } = null;

        [Required (ErrorMessage ="La fecha del pedido es requerido")]
        [MinLength (20,ErrorMessage ="La fehca del pedido ")]

        public DateTime fechaPedido { get; set; }

    }
}
