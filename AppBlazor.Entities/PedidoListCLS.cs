using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppBlazor.Entities
{
    public  class PedidoListCLS
    {
        public int idPedido { get; set; }
        public string estado { get; set; } = null;
        public  DateTime fechaPedido { get; set; }
    }
}
