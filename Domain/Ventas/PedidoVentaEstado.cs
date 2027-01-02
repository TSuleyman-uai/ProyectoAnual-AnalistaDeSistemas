using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    /// <summary>
    /// Clase que clasifica los estados que puede tener un pedido de venta, desde el inicio hasta el fin de su ciclo de vida.
    /// </summary>
    public class PedidoVentaEstado
    {
        /// <value>La propiedad <c>IdPedidoVentaEstado</c> representa el valor identificatorio único del estado.</value>
        public Guid IdPedidoVentaEstado { get; set; }

        /// <value>La propiedad <c>Descripcion</c> representa el nombre del estado (por ejemplo, "Pendiente").</value>
        public string Descripcion { get; set; }
    }
}
