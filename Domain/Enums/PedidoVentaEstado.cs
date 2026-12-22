using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    /// <summary>
    /// Clase que clasifica los tipos de estado que puede tener un Pedido de Venta, desde el inicio hasta el fin de su ciclo de vida.
    /// </summary>
    public class PedidoVentaEstado
    {
        /// <value>La propiedad <c>IdPedidoVentaEstado</c> representa el valor identificatorio único del estado del Pedido de Venta.</value>
        public Guid IdPedidoVentaEstado { get; set; }

        /// <value>La propiedad <c>Descripcion</c> representa la descripción de la calidad.</value>
        public string Descripcion { get; set; }
    }
}
