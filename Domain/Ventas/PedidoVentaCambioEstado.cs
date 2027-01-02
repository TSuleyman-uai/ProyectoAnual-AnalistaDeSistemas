using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que representa un cambio de estado de un pedido de venta.
    /// </summary>
    public class PedidoVentaCambioEstado : CambioEstado<PedidoVentaEstado>
    {
        /// <value>La propiedad <c>IdPedidoVenta</c> representa el valor identificatorio del pedido de venta al que pertenece este cambio de estado.</value>
        public Guid IdPedidoVenta { get; set; }
    }
}
