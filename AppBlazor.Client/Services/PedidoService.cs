

using AppBlazor.Entities;

namespace AppBlazor.Client.Services
{
    public class PedidoService
    {
        private List<PedidoListCLS> lista;
        public PedidoService() { 
        lista= new List<PedidoListCLS>();
            lista.Add(new PedidoListCLS {  idPedido = 1, estado = "Entregado", fechaPedido = new DateTime(2025, 8, 25) });
            lista.Add(new PedidoListCLS {idPedido = 2, estado = "Pendiente", fechaPedido = new DateTime(2025, 8, 31) });
            lista.Add(new PedidoListCLS { idPedido = 3, estado = "Cancelado", fechaPedido = new DateTime(2025, 6, 22) });

        }
        public List<PedidoListCLS> listarpedidos() {
            return lista;
        }
    }
}
